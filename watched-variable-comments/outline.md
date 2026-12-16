# Watched variable comments

**Finished length: 55 seconds. Hard limit: 60 seconds.**

Show how to add a note to a pinned data tip in the Visual Studio IDE.
Complete the [setup and Windows rehearsal](README.md#setup-before-recording)
before recording. Start paused on `Program.cs` line 4, `stock -= ordered;`,
with `stock = 10` and no pinned tip.

## Timed recording

All cuts, pointer moves, text entry, reading holds, the hook, and the closing
are included in these slots. Use hard cuts; do not add time between rows.

| Time | Onscreen action | Suggested narration |
| --- | --- | --- |
| 00:00-00:05 | Show the paused code. Brief overlay: `Keep a note beside a value`. Move toward `stock` on line 4. | "Watching a value? Keep a note right beside it." |
| 00:05-00:13 | Hover over `stock`. Show `10`. Click the pushpin, **Pin to source**. Keep the tip beside the code. | "Pause at a breakpoint. Hover over stock, then pin the data tip." |
| 00:13-00:25 | Click the double down arrow, **Expand to see comment**. Click **Comments** and type `Expect 7 after order`. Cut past most of the typing, then hold the completed note for at least three seconds within this slot. | "Open Comments. Type what you expect: seven left after this order." |
| 00:25-00:36 | Click a blank area in the editor. Press **F10 once**. Show the execution arrow on line 6 and `stock = 7` in the same pinned tip. Keep the unchanged note visible. | "Step over the order. Stock drops from ten to seven. Your note stays with it." |
| 00:36-00:46 | Click **Collapse comments** (double up arrow). Pause briefly, then click **Expand to see comment** (double down arrow). Hold the restored note. | "Collapse the comment, then open it again. The note is still there." |
| 00:46-00:55 | Hold `stock = 7` and `Expect 7 after order`. Overlay: `Pinned data-tip comments`. Keep a small `Visual Studio` label visible. End on this frame. | "That's a pinned data-tip comment in Visual Studio. Keep the value and your reasoning together." |

**Timing check:** 5 + 8 + 12 + 11 + 10 + 9 = **55 seconds**.
This leaves five seconds below the hard cap, not an extra intro or outro slot.
Keep the export at 55 seconds; never exceed 60 seconds.

## Recording and edit notes

- Record in separate takes if useful. Cut setup, build time, hover delays, and
  most typing. Keep the real pin, comment, and Step Over actions visible.
- Use a 9:16 crop around the editor and the pinned tip, not the whole desktop.
  Keep `stock`, its value, the comment, and the current statement legible.
- Check a phone-size preview. Enlarge debugger UI separately if needed.
  Keep captions clear of the tip and the execution arrow.
- Keep the expectation `7` in the comment before stepping. Do not edit the
  variable's value or replace the debugger state with a graphic.
- Speak simply and leave the remaining time for reading. The comments are
  manual notes, not an automatic value history or an assertion.
- Keep the closing over the live demo. Do not append a title card, logo
  animation, separate call to action, or fade outside the 55-second timeline.

## Before export

On Windows, confirm the comment survives the single step and the collapse/
expand action. In the video editor, check that the first frame through the last
frame, including any transitions, totals no more than 60 seconds. The target is
55 seconds. No rendered video is included with this project.
