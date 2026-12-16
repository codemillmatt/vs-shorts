# Watched variable comments

**Finished length: 55 seconds. Hard limit: 60 seconds.**

Show how to add a note to a pinned data tip in the Visual Studio IDE.
Complete the [setup and Windows rehearsal](README.md#setup-before-recording)
before recording. Start paused on `string status` in `Program.cs` for the
first order, with no pinned tip.

## Timed recording

All cuts, pointer moves, text entry, reading holds, the hook, and the closing
are included in these slots. Use hard cuts; do not add time between rows.

| Time | Onscreen action | Suggested narration |
| --- | --- | --- |
| 00:00-00:10 | Show the first order paused on `string status`. Keep the `canShip` check in frame. | "When you're debugging, it's easy to lose track of the rules. Here, we can ship an order only if we leave five or more units for pickup." |
| 00:10-00:17 | Hover over `stockIfShipped` in the `canShip` check. Show `6`. Click the pushpin, **Pin to source**. | "This value shows what we'd have left if we shipped the order. Pin it." |
| 00:17-00:27 | Click **Expand to see comment** (double down arrow). In **Comments**, type `Keep at least 5 units for pickup`. Cut most of the typing. Hold the complete note for at least three seconds. | "Open Comments and add the rule: keep at least five units for pickup." |
| 00:27-00:37 | Click back in the editor. Press **F10** once. Hover over `status` on the output line to show `Can ship` beside the pinned `6`. | "The first order would leave six. We need five for pickup, so this one can ship." |
| 00:37-00:47 | Press **F5** for the next order. Watch the pinned value change to `2`. Press **F10** once and hover over `status` again to show `Can't ship`. | "Now look at the same note. We'd have just two left. That's not enough for pickup, so this one can't ship." |
| 00:47-00:55 | Move off `status`. Hold on `stockIfShipped = 2` beside `Keep at least 5 units for pickup`. Overlay: `Pinned data-tip comments` with a small `Visual Studio` label. | "The comment stays beside the value as you debug, without changing your code." |

**Timing check:** 10 + 7 + 10 + 10 + 10 + 8 = **55 seconds**.
This leaves five seconds below the hard cap, not an extra intro or outro slot.
Keep the export at 55 seconds; never exceed 60 seconds.

## Recording and edit notes

- Record in separate takes if useful. Cut setup, build time, hover delays, and
  most typing. Keep the real pin, comment, and Step Over actions visible.
- Use a 9:16 crop around the editor and the pinned tip, not the whole desktop.
  Keep the stock value, its comment, and the `status` hover legible.
- Check a phone-size preview. Enlarge debugger UI separately if needed.
  Keep captions clear of the tip and the execution arrow.
- Enter the pickup rule while the tip shows `6`. Use the same tip and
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
