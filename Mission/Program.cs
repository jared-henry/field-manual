using Microsoft.Data.Sqlite;
using System.Text.Json;

var app = WebApplication.CreateBuilder(args).Build();
var key = Environment.GetEnvironmentVariable("HQ_KEY");
if (string.IsNullOrWhiteSpace(key) || key.Length < 12)
    throw new Exception("Set HQ_KEY to at least 12 characters.");
var mission = JsonSerializer.Deserialize<Mission>(File.ReadAllText("mission.yaml"), JsonSerializerOptions.Web)!;
if (mission.stops.Length != mission.letters.Length || mission.reward <= 0 || mission.menu.Any(x => x.cost <= 0))
    throw new Exception("Invalid mission");
using var db = new SqliteConnection("Data Source=" + (Environment.GetEnvironmentVariable("DB_PATH") ?? "mission.db"));
db.Open();
using var sql = db.CreateCommand();
sql.CommandText = """
CREATE TABLE IF NOT EXISTS game(id INTEGER PRIMARY KEY, data TEXT);
INSERT OR IGNORE INTO game VALUES(1,'{"revision":0,"stop":0,"balance":0,"closed":false,"log":[]}');
""";
sql.ExecuteNonQuery();
sql.CommandText = "SELECT data FROM game WHERE id=1";
var state = JsonSerializer.Deserialize<Game>((string)sql.ExecuteScalar()!)!;
var gate = new object();
object Snapshot() => new { mission.title, mission.reward, mission.stops, mission.menu,
    letters = mission.letters[..state.stop], state };
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/state", () => { lock(gate) return Snapshot(); });
app.MapPost("/event", (HttpContext ctx, Move move) =>
{
    if (ctx.Request.Headers["X-HQ"].ToString() != key) return Results.Unauthorized();
    lock(gate)
    {
        if (move.revision != state.revision) return Results.Conflict();
        var next = state with { revision = state.revision + 1 };
        string entry;
        if (move.action == "reset")
        {
            next = new Game(next.revision,0,0,false,[]);
            entry = "New rehearsal";
        }
        else if (state.closed) return Results.BadRequest();
        else if (move.action == "check" && state.stop < mission.stops.Length)
        {
            entry = mission.stops[state.stop] + "  +" + mission.reward;
            next = next with { stop = state.stop + 1, balance = state.balance + mission.reward };
        }
        else if (move.action == "close" && state.stop == mission.stops.Length)
        {
            entry = "[MCGUFFIN] recovered at HQ";
            next = next with { closed = true };
        }
        else if (move.action == "buy" && state.stop >= 3 && move.item >= 0 && move.item < mission.menu.Length)
        {
            var item = mission.menu[move.item];
            var price = move.sponsored ? 0 : item.cost;
            if (price > state.balance) return Results.BadRequest();
            next = next with { balance = state.balance - price };
            entry = item.name + (move.sponsored ? " · sponsored" : "  -" + price);
        }
        else return Results.BadRequest();
        next = next with { log = [DateTime.UtcNow.ToString("HH:mm:ss") + " UTC · " + entry, ..next.log] };
        using var save = db.CreateCommand();
        save.CommandText = "UPDATE game SET data=$data WHERE id=1";
        save.Parameters.AddWithValue("$data", JsonSerializer.Serialize(next));
        save.ExecuteNonQuery();
        state = next;
        return Results.Ok(Snapshot());
    }
});
app.Run();

record Mission(string title,int reward,string[] stops,string letters,Offer[] menu);
record Offer(string name,int cost);
record Game(int revision,int stop,int balance,bool closed,string[] log);
record Move(string action,int revision,int item=-1,bool sponsored=false);
