# Library Management System — UI/UX design system

This is the authoritative visual specification for existing and future native WinForms/Guna UI2 screens. Preserve the HTML-inspired layouts, the existing control names/events, and the single student navigation shell. Visual standards do not authorize changes to authentication, SQL, inventory, loans, archive rules, likes, views, printing operations or refresh infrastructure.

## Palette

| Token | Hex | Usage |
|---|---|---|
| Primary / Burgundy | #800020 | Page headings, primary actions, selection, key values |
| Secondary / Cream | #F3E6D5 | Supporting surfaces, table headers, disabled fills |
| Background / Ivory | #FFF9F2 | Application workspaces |
| Accent / Dusty Rose | #D45060 | Archive outlines, minor accents, focus indication |
| Primary hover | #A01438 | Hover on enabled primary actions |
| Deep burgundy | #4A0016 | Existing sidebar gradient and decorative spines |
| Ink | #2B0B14 | Body text |
| Muted | #7D5560 | Supporting/disabled text |
| Border | #E3CBB8 | One-pixel card and input outlines |
| Border hover | #D3B29C | Hover on inputs |
| Placeholder | #7D5560 | Input cues; labels remain visible |
| Card | #FFFFFF | Data cards and input fills |
| Selected row | #F9E3E8 | Selected records |
| Row hover | #FFF3EA | Hovered records |
| Divider | #F0E2D5 | Subtle row separators |
| Success / Available | #2E7D4F | Positive inventory/loan feedback |
| Success fill | #E3F2E8 | Supporting status badge |
| Warning / Due soon | #8A5A00 | Last copy or due soon |
| Warning fill | #FFF0D6 | Supporting warning badge |
| Error / Overdue | #B3261E | Errors, unavailable and overdue text |
| Error fill | #FBE3E1 | Supporting error badge |

All statuses include text. Never communicate availability, selection or errors through color alone. Preserve category-specific book-cover colors and existing decorative art; they are illustrations, not alternate button themes. Black/white barcode and paper marks remain intentional.

Catalog, Liked Books and Book Details use the same BookCoverPalette category mapping and spine shading. Book Details binds its existing cover's Designer-compatible CoverColor property from the loaded book category on every refresh; do not leave the detail cover at its default Burgundy for other categories.

## Typography

Use **Georgia** for display headings and **Segoe UI** for controls and body text everywhere, including custom drawing. These installed offline fallbacks keep Designer and runtime consistent. Do not independently switch a single screen to Fraunces/Figtree based on machine availability. A future embedded-font migration must update the whole system and be tested in Designer.

| Role | Points | Style |
|---|---:|---|
| Main page heading | 26 | Georgia Bold |
| Section heading | 17 | Georgia Bold |
| Card/book title | 13 | Segoe UI Bold |
| Body/input | 10 | Segoe UI Regular |
| Input label/button | 10 | Segoe UI Bold |
| Table header | 9.5 | Segoe UI Bold |
| Table cell | 9.5 | Segoe UI Regular |
| Secondary metadata | 9 | Segoe UI Regular |
| Caption | 8.5–9 | Segoe UI Regular |
| Dashboard KPI | 24 | Georgia Bold; bounded fitting for unusually large numbers |

Semibold maps to Bold where the installed font and WinForms FontStyle expose Regular/Bold. A caption containing the word “heading” in its control name is still a caption; classify by purpose. Brand typography (17/25 pt), the existing hero illustration title (21 pt), large book-cover text (23 pt), compact navigation rows (10 pt), and detailed-book titles (23 pt) are documented display/component exceptions. These are not equivalent page headings.

Long titles wrap or ellipsize in their existing bounded areas and retain tooltips. Read-only summaries remain multiline and vertically scrollable. Do not enlarge fonts without checking their parent rows at 100%, 125% and 150% where available.

## Spacing and surfaces

Use 4, 8, 12, 16, 24 and 32 logical pixels for new spacing. Existing 24–30 px outer content padding and 16–20 px card padding are approved. Compact record/navigation rows use 4–12 px internal gaps. Keep established sidebar width, cover proportions, grid column proportions and data-row insets. Column alignment and header/body text insets must agree.

Actual cards use radius 12, a one-pixel Border outline, and White or Secondary fill. Structural layout containers are borderless. Search surfaces use the input radius 9; decorative book covers/spines use their existing corner treatments; circular avatars and pill badges remain circular/pill-shaped. Avoid thick outlines and gratuitous shadows.

## Actions

Regular actions target **42 logical px** height, radius **10**, Segoe UI 10 Bold. Primary actions use Primary/White with Primary-hover/White. Secondary Close/Cancel/Clear/Preview actions use White or Ivory, Primary text and a one-pixel Primary outline, with Secondary hover. Archive actions use a Dusty Rose outline and readable Primary text; they remain archive operations.

When constraining height with MaximumSize, supply a generous positive width (32767), not zero: the latter can collapse actions during layout/Designer serialization. Keep an explicit usable Size. Input background colors defined in Designer must survive reparenting; do not replace them with an unfinished parent's system gray.

Disabled actions use Secondary fill, Muted text and Border outline. They must not look enabled. Existing custom buttons paint a focus ring; Guna actions use a contrast-preserving focus color. Preserve keyboard tab order, Enter/Space handling, password masking and all Click connections.

Compact exceptions: card actions sharing a fixed 42 px row with margins may render at 38 px; filter pills, date shortcuts, icon-only Grid/List, links and password-eye controls retain their existing compact dimensions. Navigation uses 44 px rows and 20 px vector icons. Do not force a regular 42 px button into a smaller caption row.

## Inputs

Regular fields target **44 logical px**, radius **9**, one-pixel Border outline, White fill, Ink text, Segoe UI 10. Focus uses Primary; hover uses Border-hover. Placeholders use the Placeholder token and never replace labels. Disabled fills use Secondary with Muted text; read-only summaries remain legible and selectable.

Grow a field's existing fixed parent row when it needs the 44 px minimum. Multiline fields keep their larger heights. Textboxes inside a combined search surface keep the inset height supplied by that 44 px group. Native dropdown/date editors keep OS-managed disabled/focus details where those are not exposed safely by the component. Do not change date limits, validation, password behavior or data bindings while styling.

## Tables and repeated records

Headers: Secondary fill, Primary text, Segoe UI 9.5 Bold, about 40 logical px. Cells: White/Ink, Segoe UI 9.5; selected rows use Selected-row with readable Ink. Keep existing cell padding and separators.

Simple rows target 40–44 logical px. Avatar student rows retain 54 px; two-line return/date rows retain their taller established height; cover-based archived, inventory and loan record UserControls retain their existing cover-height geometry. Preserve hidden IDs, column names, DataPropertyName, selection mode, binding, sorting and event handlers.

Guna grids require matching DefaultCellStyle, ColumnHeadersDefaultCellStyle and ThemeStyle properties. Do not accept default blue selection. The librarian transaction table intentionally uses its existing Designer-visible native header strip over a protected-column Guna grid: its inner grid header is hidden because the visible strip is the real header. Do not remove that compatibility repair.

## Navigation and icons

`StudentDashboard.cs` remains the only student sidebar owner; Catalog and Liked Books are content-only. Preserve the Phase 20 host/cache/navigation lifecycle. `LibrarianDashboard.cs` also owns a single persistent sidebar and a Designer-defined `mainContentHost`. Its management pages and rankings reuse the existing forms/presenters as cached, borderless child forms inside this host. Sidebar navigation must not open these pages with `ShowDialog`. Use the sidebar to return to the overview or switch pages. My borrowed books, Leaderboards, Manage books, Borrow books, Returns, Students, Receipts and Archived books have no page Close button or Escape-to-close binding. Remove Close-only footer rows so their content uses the freed space. Closing the shell disposes its child pages. Preserve editor state when switching pages, original actor IDs and factories, minimum sizes/scrolling, and the guard against navigating or closing during a pending write. One sidebar item is active at a time: Ivory fill, Primary text; inactive text remains light on burgundy, with the existing Primary-hover treatment. Both dashboards start maximized after login, retain their normal window controls and Log out action, and can be restored/resized by the user.

Use the existing vector icon renderer, 20 px navigation icons, about 18 px button icons and 16 px small status icons, with consistent strokes. Existing embedded native input icons remain valid. Unliked hearts use a readable outline; liked hearts use Dusty Rose #D45060 fill with a contrasting outline. Cover heart backgrounds paint their actual cover color to avoid nested transparency artifacts. No Unicode or emoji substitution. Use text/accessible names for icon-only actions.

## UI states and accessibility

Preserve existing loading, success, failure, empty and validation messages. Keep permanent empty-state containers in Designer; toggle visibility when real data arrives. Feedback must not erase previously loaded records on a failed refresh. Preserve write guards and existing refresh behavior. Do not reintroduce manual Refresh buttons or their click handlers. Data screens load on opening/returning, cached student and librarian pages load on navigation, and committed book/student/loan/activity notifications update interested views automatically. The librarian shell forwards activation to its visible child loader, including lookup invalidation. Hidden pages defer notification-driven reloads until visible. Dashboard navigation loads its overview.

Primary body text and semantic badge text must remain readable against their fills. Do not place small White text directly on Dusty Rose. Do not disable the entire student shell for a catalog search or like action. Preserve keyboard navigation, focus cues, masked passwords, tooltips and record identity mappings.

Catalog search runs after a short typing delay, with Enter executing immediately and canceling the pending delay. It has no duplicate Search button. Staff search buttons remain where search is explicitly submitted. Clicking a catalog cover, title or list record opens full Book Details; heart controls only like/unlike. Catalog and Liked Books have no duplicate View Book buttons. Titles are keyboard-accessible LinkLabels: Enter or Space opens details, with normal focus cues and theme-colored links. Grid/shelf cards reclaim the removed button row, and list records reclaim its column. Do not reintroduce the old catalog selection-only highlight or inline preview components.

Dashboard return shortcuts carry context: All active loans and the Returns sidebar show all active loans; Review returns shows overdue loans; See due dates shows loans due today through seven days ahead. The Designer-defined Returns filter selector can switch among these views and is preserved when data reloads. The student archive action is labeled Archive. A successful librarian borrow relies on its committed-change notification for one coordinated reload; an availability rejection queues a reload without inventing a committed change.

## DPI, responsiveness and Designer rules

Use the project's existing Dpi-aware Forms and Inherit mode for embedded controls as already configured. Two existing Forms were serialized at 120 DPI; their stored dimensions are physical Designer values at that baseline. Do not replace their AutoScaleDimensions with 96 without converting all geometry. Sizes in this document are logical 96-DPI targets; points are font units, not pixel heights.

Preserve Dock/Anchor/TableLayoutPanel/FlowLayoutPanel/AutoScroll structures and their responsive behaviors. Catalog and Liked Books use the full content width without an inline preview. Cover/title clicks and the keyboard-accessible title links open the full details form. Scroll the existing records/summary containers when content exceeds space. Physical monitor/DPI tests and simulated scaling must be reported separately.

The two dashboard mainContentHost controls enable CompositeChildren for their native page subtrees; avoid enabling it on every nested panel. Book Details composes its own native children. These native styles are disabled in the Visual Studio Designer. PageTransitions prepares the existing hidden page's handles, DPI and bounds before showing it, and batches the synchronous swap with ControlRedrawScope. That scope must be disposed before any await or modal message loop and must not hide its owner. Never use a drawing lock across database reads.

Batch synchronous catalog/category/dashboard/detail binding so their controls repaint as a complete update. Book Details first binds the selected, already-loaded catalog record before ShowDialog, then retains the existing active-only database revalidation and one view-count operation after Shown. Read-only detail loading keeps its controls enabled. Identical summaries retain their current selection and scroll position across refreshes; disposed dialogs cannot accept late read results. Do not add fade timers, delay navigation, recreate cached pages, or generate replacement layouts to mask repaint problems.

All permanent visual properties belong in `.Designer.cs` or designer-compatible controls. Designer code may repeat canonical literals; do not force custom static expressions that cannot round-trip through Visual Studio. `Theme/Theme.cs` provides canonical values for dynamic states and custom drawing. Do not add service calls, SQL, runtime-only screen builders or unsupported collection expressions to InitializeComponent.

## Change checklist

1. Audit the real component and classify its semantic role.
2. Change only visual properties and necessary layout rows; preserve events, hierarchy and data rules.
3. Check the documented compact/illustration/table exceptions.
4. Build after each group of changes.
5. Render/check headers, controls, disabled states, long text and narrow/large windows.
6. Open affected screens in native Visual Studio Designer separately from build tests.
7. Verify navigation, selection, refresh and existing workflows without inventing production data.
8. Report exact files, executed checks, exceptions and unverified environments.

## Phase 21 verification — 2026-11-08

The established visual specification above remains unchanged. Phase 21 retained static Designer layouts and existing controls/events, and corrected only nullable resource/grid/combo-box behavior and safe error feedback. The candidate targets .NET 10 with the same Guna.UI2.WinForms 2.0.4.8.

Seven UI/printing regression suites passed 693 assertions at actual DeviceDpi=120 (125%); a separate design-context inventory constructed/rendered 37 Form/UserControl types and passed 119 checks at three window sizes. These are rendering/geometry and behavior checks, not proof of native Designer serialization for every form. The StudentCollectionForm logic base is intentionally empty; its concrete Catalog and Liked Books designs are not.

Native Visual Studio 18.11.0 opened the archived-books design and displayed its static controls, then Guna's activation dialog limited further inspection. Full native Designer round-trip, physical 150% DPI/multi-monitor use and human visual acceptance remain unverified. No vendor activation or Windows security mechanism was bypassed. See TEST_REPORT.md for the release checklist.
