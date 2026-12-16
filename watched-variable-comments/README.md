# Watched variable comments

Debug two web orders that draw from the same stock as in-store pickup. Start
with nine units and keep at least five for pickup. The first order needs
three units and would leave six, so it can ship. The next needs four and
would leave two, so it can't ship. Add `Keep at least 5 units for pickup`
to a **pinned data tip** on `stockIfShipped`. That value shows what each order
would leave, not the actual stock after the decision.

The [recording outline](outline.md) runs for **55 seconds**, including the hook,
cuts, reading time, and closing. Everything in the setup section happens before
recording.

## The supported feature

The assigned topic, "Watched variable comments," is demonstrated with Visual
Studio's **Comments** region on a pinned data tip. It is a debugger note, not a
C# source comment or a comment column in the Watch window.

Microsoft documents **Pin to source**, **Expand to see comment**, and
**Collapse comments**. Comments can contain multiple lines, but this demo uses
one short line. This feature is also documented for Visual Studio 2022; it is
not presented as new in Visual Studio 2026.

## Prerequisites

- **Windows and Visual Studio 2026 (18.0 or later)**, with the **.NET desktop
  development** workload and a stable **.NET 10 SDK**. Use an updated Visual Studio
  installation and a compatible SDK. This project's `net10.0` target requires
  Visual Studio 18.0 or later even though data-tip comments are an older feature.
- Use **Visual Studio**, not Visual Studio Code or Visual Studio for Mac.
- No external packages, services, accounts, or Copilot are needed for the demo.

`global.json` selects an installed stable .NET 10 SDK, allowing later .NET 10
feature bands. It does not select .NET 11 or a preview SDK. If no .NET 10 SDK is
installed, install it before opening the solution.

## Setup before recording

1. Open `WatchedVariableComments.sln` with **File > Open > Project/Solution**.
2. Select the **Debug** build configuration. If needed, right-click the
   `WatchedVariableComments` project and select **Set as Startup Project**.
3. Open [Program.cs](WatchedVariableComments/Program.cs). Set one breakpoint on
   **line 9**, `string status = canShip ? "Can ship" : "Can't ship";`,
   by clicking its left gutter or pressing **F9**.
4. Choose **Debug > Start Debugging** (**F5**). Wait until execution pauses on
   line 9 for `WEB-1042`. The app has calculated `stockIfShipped` but hasn't
   set `status` yet.
5. Hide tool windows that crowd the editor. Frame the stock calculation, the
   breakpoint, and the output line. Leave room for the pinned tip and a hover
   over `status` without either covering the other. Check the data-tip text
   separately; editor zoom may not enlarge debugger UI.
6. Rehearse the actions below once. Reset before the take so it starts paused at
   the first hit on line 9 with no data tip or comment already open.

Shortcuts assume the standard Visual Studio mapping. Menu commands are included
where needed.

## Exact demonstration

1. Hover over `stockIfShipped` in the `canShip` check on line 8. The data tip
   should show `6`.
2. Select the pushpin, **Pin to source**. Move the pinned tip only if needed to
   keep it inside the crop without covering `status` or the output line.
3. In the pinned tip, select the double down arrow, **Expand to see comment**.
4. Click in **Comments** and type exactly `Keep at least 5 units for pickup`.
   This is the business rule you're checking, not a value or assertion generated
   by Visual Studio.
5. Click a blank area in the editor to leave the comment field. Choose
   **Debug > Step Over** (**F10**) once. Hover over `status` on the
   `Console.WriteLine` line to show `Can ship` beside the pinned `6`.
6. Press **F5** to continue to the same breakpoint for `WEB-1043`. The
   pinned value changes to `2`. Press **F10** once and hover over `status`
   again to show `Can't ship`. Move the pointer away so viewers can compare
   the `2` with the minimum of five in the original note.

Expected debugger states for the Windows rehearsal:

| Order | Pinned `stockIfShipped` | `status` after F10 |
| --- | --- | --- |
| `WEB-1042` (3 units) | `6` | `Can ship` |
| `WEB-1043` (4 units) | `2` | `Can't ship` |

For another take, while paused, choose **Debug > Clear All DataTips**. Then
choose **Debug > Stop Debugging** (**Shift+F5**) and start again with **F5**.
The breakpoint stays on line 9. Breakpoints and data-tip notes are local debugger
setup; the repository does not ship a saved IDE session or claim to share notes
through source code.

If the comment control is missing, check that the debugger is paused and the tip
is pinned. Do not substitute **Add Watch** or **Pin Member as Favorite**; those
are different actions.

## Run without Visual Studio

From this directory:

```sh
dotnet build WatchedVariableComments.sln --configuration Debug
dotnet run --project WatchedVariableComments --configuration Debug --no-build
```

Expected console output:

```text
WEB-1042: Can ship | 6 left if shipped
WEB-1043: Can't ship | 2 left if shipped
```

The console run checks the code, not data-tip comments. Windows Visual Studio
is required to rehearse the UI sequence. The finished video must be checked in
the editor before export; an outline alone does not verify a recorded duration.

## Public sources

- [Microsoft Learn: Pin data tips](https://learn.microsoft.com/en-us/visualstudio/debugger/view-data-values-in-data-tips-in-the-code-editor?view=visualstudio#pin-data-tips)
  documents hovering over a variable, **Pin to source**, and moving the tip.
- [Microsoft Learn: Use comments in data tips](https://learn.microsoft.com/en-us/visualstudio/debugger/view-data-values-in-data-tips-in-the-code-editor?view=visualstudio#use-comments-in-data-tips)
  documents the **Comments** region and the expand/collapse controls.
- [Microsoft Learn: Data tips in Visual Studio 2022](https://learn.microsoft.com/en-us/visualstudio/debugger/view-data-values-in-data-tips-in-the-code-editor?view=vs-2022#use-comments-in-data-tips)
  documents comments for that version too.
- [Microsoft Learn: Set a watch on variables and expressions](https://learn.microsoft.com/en-us/visualstudio/debugger/watch-and-quickwatch-windows?view=visualstudio)
  describes the separate Watch-window feature.
- [Microsoft Learn: .NET SDK, MSBuild, and Visual Studio versioning](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs#targeting-and-support-rules)
  states that targeting `net10.0` is supported in Visual Studio 18.0 and later.
