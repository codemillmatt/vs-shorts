# Watched variable comments

**Finished length: 55 seconds. Hard limit: 60 seconds.**

Show how to add a note to a pinned data tip in the Visual Studio IDE.
Complete the [setup and Windows rehearsal](README.md#setup-before-recording)
before recording. Start at the first breakpoint on the `availableStock`
assignment in `Program.cs`, with nine units left and no pinned tip.

## Timed recording

All cuts, pointer moves, text entry, reading holds, the hook, and the closing
are included in these slots. Use hard cuts; do not add time between rows.

| Time | Onscreen action | Suggested narration |
| --- | --- | --- |
| 00:00-00:05 | Show the first order paused at the stock assignment. | "Can this web order ship without using stock set aside for pickup?" |
| 00:05-00:13 | Hover over `availableStock`. Show `9`. Click the pushpin, **Pin to source**. | "We're starting with nine units. Hover over the stock and pin its data tip." |
| 00:13-00:25 | Click **Expand to see comment** (double down arrow). In **Comments**, type `Keep 5 units for pickup`. Cut most of the typing. Hold the complete note for at least three seconds. | "Open Comments and write down the rule: keep five units for pickup." |
| 00:25-00:36 | Click a blank area in the editor. Press **F10** once. Hold on `availableStock = 5` and the unchanged comment. | "This order needs four. Step over, and the stock drops to five. That's exactly what we need for pickup." |
| 00:36-00:46 | Press **F5** to reach the next order, then **F10** once. Briefly hover over `canShip` on the `status` line to show `false`. Keep the original note visible. | "The next order needs two. It can't ship, so stock stays at five." |
| 00:46-00:55 | Move off `canShip`. Hold on `availableStock = 5` beside `Keep 5 units for pickup`. Overlay: `Pinned data-tip comments` with a small `Visual Studio` label. | "The pinned comment tells you why five is the right number in both cases." |

**Timing check:** 5 + 8 + 12 + 11 + 10 + 9 = **55 seconds**.
This leaves five seconds below the hard cap, not an extra intro or outro slot.
Keep the export at 55 seconds; never exceed 60 seconds.

## Recording and edit notes

- Record in separate takes if useful. Cut setup, build time, hover delays, and
  most typing. Keep the real pin, comment, and Step Over actions visible.
- Use a 9:16 crop around the editor and the pinned tip, not the whole desktop.
  Keep the stock value, its comment, and the `canShip` hover legible.
- Check a phone-size preview. Enlarge debugger UI separately if needed.
  Keep captions clear of the tip and the execution arrow.
- Enter the pickup rule while the tip still shows `9`. Use the same tip and
  comment for both orders. Do not edit the value or fake the debugger state.
- Speak simply and leave the remaining time for reading. The comments are
  manual notes, not an automatic value history or an assertion.
- Keep the closing over the live demo. Do not append a title card, logo
  animation, separate call to action, or fade outside the 55-second timeline.

## Before export

On Windows, confirm the same comment stays with the pinned tip through both
orders and the second hover doesn't cover it. In the video editor, check that
the first frame through the last frame, including any transitions, totals no
more than 60 seconds. The target is 55 seconds. No rendered video is included
with this project.
