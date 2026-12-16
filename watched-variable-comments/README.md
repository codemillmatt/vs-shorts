# Watched variable comments

Add a note to a **pinned data tip** in Visual Studio. Watch `stock` change from
`10` to `7` while the note `Expect 7 after order` stays beside it.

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
   **line 4**, `stock -= ordered;`, by clicking its left gutter or pressing **F9**.
   Do not put the breakpoint on either declaration.
4. Choose **Debug > Start Debugging** (**F5**). Wait until execution pauses on
   line 4. This line has **not** run yet: `stock` is `10`, and `ordered` is `3`.
5. Hide tool windows that crowd the editor. Frame the six source lines and leave
   room for the data tip inside the vertical crop. Enlarge the editor text and
   check the data-tip text separately; editor zoom may not enlarge debugger UI.
6. Rehearse the actions below once. Reset before the take so it starts paused at
   line 4 with no data tip or comment already open.

Shortcuts assume the standard Visual Studio mapping. Menu commands are included
where needed.

## Exact demonstration

1. Hover over `stock` on line 4. The data tip should show `10`.
2. Select the pushpin, **Pin to source**. Move the pinned tip only if needed to
   keep it inside the crop without covering the subtraction.
3. In the pinned tip, select the double down arrow, **Expand to see comment**.
4. Click in the **Comments** region and type exactly `Expect 7 after order`.
   This is your note, not a value generated or checked by Visual Studio.
5. Click a blank area in the editor to leave the comment field. Choose
   **Debug > Step Over** (**F10**) **once**.
6. Execution should now be paused on **line 6**, `Console.WriteLine(...)`.
   The pinned tip should show `stock = 7`, with the same comment still visible.
   Do not press F10 again during the take; the next step can end the program.
7. Select the double up arrow, **Collapse comments**, then the double down arrow,
   **Expand to see comment**. The same note should reappear. Hold this view for
   the closing.

Expected debugger states for the Windows rehearsal:

| Stop | Next statement | `stock` | `ordered` | Comment |
| --- | --- | --- | --- | --- |
| Initial breakpoint | Line 4: `stock -= ordered;` | `10` | `3` | Not added yet |
| After adding the note | Line 4: `stock -= ordered;` | `10` | `3` | `Expect 7 after order` |
| After one Step Over | Line 6: `Console.WriteLine(...)` | `7` | `3` | `Expect 7 after order` |

For another take, while paused, choose **Debug > Clear All DataTips**. Then
choose **Debug > Stop Debugging** (**Shift+F5**) and start again with **F5**.
The breakpoint stays on line 4. Breakpoints and data-tip notes are local debugger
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
Stock: 7
```

The console run checks the code, not data-tip comments. Windows Visual Studio
is required to rehearse the UI sequence. The finished video must be checked in
the editor before export; an outline alone does not verify a recorded duration.

## Validation performed

On December 1, 2026, the Debug solution built on macOS with .NET SDK **10.0.402**,
with warnings treated as errors: **0 warnings, 0 errors**. The console run
returned exactly `Stock: 7`. The outline's six contiguous beats total
**55 seconds**, and its local file links resolve.

The Visual Studio UI actions are based on the public documentation below.
They have **not been exercised on Windows here**. The debugger states above are
rehearsal expectations, not claimed UI observations.

## Public sources

Checked on December 1, 2026:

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
