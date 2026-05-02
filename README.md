# Bug Report: RuntimeBinderException in GridRowBase.BuildAggregateContext (v33.2.4)

**Component:** `Syncfusion.Blazor.Grid`  
**Broken in:** 33.2.4  
**Last working:** 32.2.8  
**Severity:** Blocker — Blazor circuit terminates; page becomes unusable  
**Submitted:** 2026-05-02  

---

## Description

In Syncfusion.Blazor.Grid **33.2.4**, any `SfGrid<T>` that combines all three of the following
crashes the Blazor Server circuit on render:

1. `AllowGrouping="true"`
2. A pre-grouped column in `<GridGroupSettings Columns="...">`
3. A `<GroupFooterTemplate>` inside `<GridAggregates>`

The internal method `GridRowBase<T>.BuildAggregateContext` throws a
`Microsoft.CSharp.RuntimeBinder.RuntimeBinderException` while processing a group footer cell.
Because this happens inside Blazor's render pipeline the circuit terminates and the browser
shows **"An unhandled error has occurred. Reload."**

The same grid works correctly in **32.2.8**. Removing any one of the three conditions (no
grouping, no pre-grouped column, or no `GroupFooterTemplate`) avoids the crash in 33.2.4.

---

## Environment

| Item | Value |
|------|-------|
| Syncfusion.Blazor.Grid | **33.2.4** (broken) / 32.2.8 (working) |
| Blazor hosting | Interactive Server (`AddInteractiveServerComponents`) |
| .NET | 8.0 |
| OS | Windows 11 |

---

---

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022, VS Code, or another text editor
- A Syncfusion license key (community/trial keys work fine; the crash occurs before license validation)

### Build & Run

```bash
cd GroupFooterRepro
dotnet build        # Confirms the project compiles
dotnet run          # Starts the Blazor Server on http://localhost:5000
```

Then navigate to **http://localhost:5000** in your browser. The grid will attempt to render, and the Blazor circuit will crash with the error below.

### Expected Output
- **Browser:** "An unhandled error has occurred. Reload."
- **Server console:** `RuntimeBinderException: 'object' does not contain a definition for 'Key'`

---

## Reproduction Steps

### Option A — Run the attached sample project (Recommended)

```
GroupFooterRepro/
  GroupFooterRepro.csproj   ← targets net8.0, references Syncfusion.Blazor.Grid 33.2.4
  Program.cs
  Components/
    App.razor
    Routes.razor
    _Imports.razor
    Layout/MainLayout.razor
    Pages/Home.razor          ← the repro grid is here
```

**The project is ready to build and run.** No additional setup is required beyond:

1. Ensure you have .NET 8.0 SDK installed
2. Run `dotnet build` in the `GroupFooterRepro/` folder
3. Run `dotnet run`
4. Navigate to `http://localhost:5000` in a browser

> **Note:** The project was updated to use proper .NET 8 Blazor syntax (`@rendermode @(new InteractiveServerRenderMode())`)
> and required using statements. These fixes allow the project to **build successfully**.
> The bug itself (RuntimeBinderException) occurs at **runtime** during rendering.

**What you will see:**
- The page loads with the grid title and description
- The grid begins to render but then crashes
- Browser shows: "An unhandled error has occurred. Reload."
- Server log shows the exception below

### Option B — Inline minimum repro (copy into any existing Blazor Server page)

```razor
@using Syncfusion.Blazor.Grids

<SfGrid DataSource="@_items" AllowGrouping="true">
    <GridGroupSettings Columns="@(new[] { "Category" })"></GridGroupSettings>
    <GridColumns>
        <GridColumn Field="Category"  HeaderText="Category" Width="150"></GridColumn>
        <GridColumn Field="Amount"    HeaderText="Amount"   Format="C2" Width="150"
                    TextAlign="TextAlign.Right"></GridColumn>
    </GridColumns>
    <GridAggregates>
        <GridAggregate>
            <GridAggregateColumns>
                <GridAggregateColumn Field="Amount" Type="AggregateType.Sum" Format="C2">
                    <GroupFooterTemplate>
                        @{ var agg = context as AggregateTemplateContext; }
                        <b>Subtotal: @agg?.Sum</b>
                    </GroupFooterTemplate>
                </GridAggregateColumn>
            </GridAggregateColumns>
        </GridAggregate>
    </GridAggregates>
</SfGrid>

@code {
    private record Item(string Category, decimal Amount);
    private List<Item> _items =
    [
        new("A", 100m), new("A", 200m),
        new("B", 300m), new("B", 400m),
    ];
}
```

**To verify the fix works in 32.2.8:** Edit `GroupFooterRepro/GroupFooterRepro.csproj` and change:
```xml
<PackageReference Include="Syncfusion.Blazor.Grid"   Version="33.2.4" />
```
to:
```xml
<PackageReference Include="Syncfusion.Blazor.Grid"   Version="32.2.8" />
```
Then rebuild and run — the grid will render correctly without any changes to the page code.

---

## Stack Trace

**This is what you will see in the server console when running the repro project:**

```
warn: Microsoft.AspNetCore.Components.Server.Circuits.RemoteRenderer[100]
      Unhandled exception rendering component: 'object' does not contain a definition for 'Key'
      Microsoft.CSharp.RuntimeBinder.RuntimeBinderException: 'object' does not contain a definition for 'Key'
         at CallSite.Target(Closure, CallSite, Object)
         at System.Dynamic.UpdateDelegates.UpdateAndExecute1[T0,TRet](CallSite site, T0 arg0)
         at Syncfusion.Blazor.Grids.Internal.GridRowBase`1.BuildAggregateContext(Row`1 row, Cell`1 cell)
         at Syncfusion.Blazor.Grids.Internal.GridRowBase`1.<>c__DisplayClass0_0.<RenderCaptionSummaryCell>b__0(RenderTreeBuilder builder)
         at Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder.AddContent(Int32 sequence, RenderFragment fragment)
         at Syncfusion.Blazor.Grids.Internal.GridRow`1.BuildRenderTree(RenderTreeBuilder __builder)
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.RenderIntoBatch(RenderBatchBuilder batchBuilder, RenderFragment renderFragment, Exception& renderFragmentException)

fail: Microsoft.AspNetCore.Components.Server.Circuits.CircuitHost[111]
      Unhandled exception in circuit 'r5Ii1JYFbOr1jHmPr0Zip7KLclMwB2wzIeQLhiSI_fU'.
      Microsoft.CSharp.RuntimeBinder.RuntimeBinderException: 'object' does not contain a definition for 'Key'
         at CallSite.Target(Closure, CallSite, Object)
         at System.Dynamic.UpdateDelegates.UpdateAndExecute1[T0,TRet](CallSite site, T0 arg0)
         at Syncfusion.Blazor.Grids.Internal.GridRowBase`1.BuildAggregateContext(Row`1 row, Cell`1 cell)
```

---

## Analysis

`BuildAggregateContext` accesses a `Key` property via `dynamic` binding on an object whose
runtime type changed between v32 and v33.  The property either was renamed, removed, or
the object passed in is no longer the expected type.  The `FooterTemplate` (non-grouped footer)
works fine — only `GroupFooterTemplate` triggers the crash, which suggests the difference
lies in which object is passed to `BuildAggregateContext` for group-footer rows specifically.

Note: the Syncfusion 33.2.4 release notes mention a separate GroupFooterTemplate fix
(`#I824065`) for virtualized grids.  The crash reported here occurs on a **non-virtualized**
grid and is a distinct, unreported regression.

---

## Workarounds

Until a patch is available:

1. **Downgrade** to `Syncfusion.Blazor.Grid` 32.2.8 — confirmed working.
2. **Remove `GroupFooterTemplate` blocks** — the grid renders but loses per-group subtotals.
3. **Do not pre-group** (omit `GridGroupSettings Columns`) — the crash only fires when a
   grouped column is present on initial render; dynamically grouped grids may also be affected
   but were not tested.

---

## Notes

- `FooterTemplate` on the same `GridAggregateColumn` works correctly even in 33.2.4.
  Only `GroupFooterTemplate` triggers the crash.
- Removing `GridGroupSettings Columns` (no pre-grouped column) but keeping
  `AllowGrouping="true"` and `GroupFooterTemplate` may defer the crash until the user
  manually groups a column — this was not fully tested.
- The crash was reproduced on every page that used the pattern.  In our application,
  the affected pages were Account Detail (Lots tab), Payouts, and Reconcile Dividends.
