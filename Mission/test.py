import json, urllib.request as http, urllib.error, os, time
def call(action=None,rev=0,item=-1,gift=False,status=200,key=None):
    data=json.dumps(dict(action=action,revision=rev,item=item,sponsored=gift)).encode() if action else None
    req=http.Request("http://localhost:8080/"+("event" if action else "state"),data,
                     {"Content-Type":"application/json","X-HQ":key or os.environ["HQ_KEY"]})
    try:
        with http.urlopen(req,timeout=3) as r:
            assert r.status==status
            return json.load(r)["state"]
    except urllib.error.HTTPError as e:
        assert e.code==status, e
for _ in range(45):
    try:
        s=call()
        break
    except OSError:
        time.sleep(1)
else:
    raise RuntimeError("Server unavailable")
if os.getenv("RESTART"):
    assert s["closed"] and s["balance"]==5
    assert call("reset",s["revision"])["stop"]==0
else:
    call("check",status=401,key="wrong")
    call("close",status=400)
    call("buy",item=0,status=400)
    for i in range(3):
        assert call("check",i)["balance"]==5*(i+1)
    call("check",2,status=409)
    assert call("buy",3,3)["balance"]==5
    call("buy",4,3,status=400)
    assert call("buy",4,3,True)["balance"]==5
    call("check",5)
    call("check",6)
    call("buy",7,3)
    assert call("close",8)["closed"]
    call("check",9,status=400)
