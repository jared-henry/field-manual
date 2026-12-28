# ABP-35 module standard

Revision 0.2 · Adopted for prototyping · Physical fit pending

## What qualifies as a module

A **module** is a complete, independently replaceable assembly. Both requirements apply.

1. **Click to fit.** Push the assembly into its carrier until it positively locks. A front button releases it without tools.
2. **Plug to connect.** Every external wired connection, including power, data and signals, must use a standardized, detachable connector for that interface. Document the connector family, mating orientation, pinout and applicable electrical ratings so replacements fit the same harness.

A board may use bare leads and screw terminals inside the assembly. Terminate those leads once during assembly. Bring them out to a panel connector or a strain-relieved pigtail with a standard plug. A pluggable terminal block qualifies if the wired plug comes off intact. A fixed terminal strip that requires loosening individual wires during replacement does not qualify.

The mounting click and electrical connection may be separate actions. Blind mating is optional.

## What stays on the rail

Use [Henner Zeller's DIN rail clip](https://github.com/hzeller/din-rail-clip-mount/tree/4f770256adf3e02752f5c03bcad4c8a302796189) for the stationary carrier. Start from the [pinned OpenSCAD source](https://github.com/hzeller/din-rail-clip-mount/blob/4f770256adf3e02752f5c03bcad4c8a302796189/din-rail-clip-mount.scad). Record any parameter overrides alongside each module.

- Target a 35 × 7.5 mm metal top-hat rail. Reference [McMaster-Carr 8961K15](https://www.mcmaster.com/8961K15/). Check the actual flange against the model's 1 mm sheet assumption.
- Reserve carrier width in multiples of 18 mm along the rail. The stock clip body spans 27 mm before the optional frame. Allow at least two pitches and check the complete assembly including the frame, connectors and cables.
- The fixed upper hook and print-in-place lower slider hold the carrier. Keep the pull lug accessible for adult service. The old solid T-profile test rail is a separate experiment.
- Start with the upstream 0.25 mm slide gap. Check for first-layer interference and free travel after printing. Record material, printer, fit and retention results.

## What comes off by hand

The front quick release is a design requirement. It remains to be prototyped separately. The upstream pull lug releases the rail carrier only.

1. Push an unpowered module straight into the guides until it clicks and shows locked.
2. Press one large front button. Target about 5 mm of travel, with the module still supported.
3. Withdraw it straight forward with one hand. No tools, tilting or sideways clearance.

## Acceptance test

Use a dummy module between two neighbors. Check positive retention, accessible release, controlled travel and independent replacement in under 60 seconds. Repeat with the intended harness and power isolated. Unplug the connectors, swap the module and reconnect the same harness without opening the enclosure, loosening a terminal, handling a bare conductor or disturbing either neighbor. After one demonstration, a child should be able to operate the unpowered mockup under supervision.

Keep power hardware on its rated mounts. Isolate electrical connections before service. Mechanical release does not authorize hot swapping.

## Attribution

Upstream design by Henner Zeller, [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0/). Preserve attribution, document changes and distribute adaptations under the same license.
