# Architecture

This file is about the parts of Siniskalc that know no game, and how a game plugs into them.
What the Heroes of Might and Magic II and III editors add (the shared Heroes libraries, the game definitions, their pages, navigation and hex cards) is in [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).
Death Rally's format and editor are in [Siniskalc.DeathRally/README.md](../Siniskalc.DeathRally/README.md).

## Projects

**`Siniskalc.Core`** (net8.0, no UI) is the editing engine, and it knows no game.
It turns a savefile into a list of byte chunks and keeps them in an immutable document with undo and redo.
An edit goes through an edit session that deserializes a chunk, applies the change and serializes it back, so only the bytes that changed are patched on save and the rest of the file is left as it was.
It also reads and writes the compressed savefile, makes the numbered backups, and stores the user's settings and recent files.
It defines what the application shell needs from a game:

- `IGameModule<out TEditor>`: how the game's savefiles are recognised and picked, and how to make its editor.
- `IGameEditor`: loading, saving, undo and redo, the pending changes, the bytes to save, and the `ISavegame` it has loaded, if any (which says the name, the file and the history).
  The editor lives as long as the application and holds at most one savegame. It has no change notification, which is a WPF concern: `Siniskalc.Wpf` adds `IObservableGameEditor : IGameEditor, INotifyPropertyChanged`, which the shell works with and `EditorViewModelBase` implements.
- `ISavegame` and `ISavegameService<TGame>`: what an editor needs of an open savefile and of the service that loads and saves it.
- `IGameEntity`: a name and the code the savefile holds for it.

**`Siniskalc.Wpf`** (net8.0-windows) is the reusable user interface, and it knows no game either.
It holds the base view models and commands that every page builds on, the dialogs and message boxes behind interfaces, and the controls any editor of this kind needs: steppers, a search box, the finder, the hex editor and viewer. The army, skill, spell and artifact editors are not here but in `Siniskalc.Heroes.Wpf`: they name no game, but they are the vocabulary of the series.
It also holds the colours and styles every page shares, and the shell of the application: `ShellWindow` (menus, toolbar, the panel of pending changes and the menu icons), `ShellViewModel` and `SavegameFileCommands`.
The shell picks the game of the file the user opens, and shows the game's editor through the data template of the editor's type.

The editors of the games share:

- `EditorViewModelBase<TGame>`: loading, saving, undo, pending changes, the page that is shown.
- The generic `NavigationTree` and `NavNodeViewModel`: a game adds badges and notes to a node and fills the tree through its `INavigationBuilder<TGame>`.
- `NavigationEditorView`: search box, tree and page frame; the game gives it a page factory.

A game declares the kinds of node of its tree: `NavNodeKind` is an open record, and only `Group`, `Overview` and `Record` are generic (a game's own, such as `HeroesNavNodeKinds`, sit beside its navigation builder).
`NavigationTree` finds a node by its kind, its number and its tab, and the lookups of one game (`HeroNode`, `CastleNode`, ...) are extension methods in that game's library.
An editor also lists the catalogs of its game (`IObservableGameEditor.Catalogs`, each an `EditorCatalog`: a name and a way to make its finder); the shell builds the View menu from what the open game lists.
A page with tabs derives from `TabbedPageViewModelBase`: its tab strip is a `ListBox` bound to `SelectedTab`, and the panels of the tabs sit in one grid, each with the style of its number.
`PageHeader` (the marker, the name, what the page adds, the "edited" mark and Reset), `TabStripStyle` and the tab panels (`TabPanel0` to `TabPanel7`, shown while the page's `SelectedTab` is their number) are here too, since they know no game.
So are the bases of the page view models: `ResettablePageViewModelBase` (tab, pending changes, Reset, dispose), `IResettablePage` and `SessionPageViewModelBase<TModel>` (the page reads and writes one record through an `IEditSession<TModel>`; the edit a page refuses is a `GameRuleException` of `Siniskalc.Core`).

**`Siniskalc.Heroes`** and **`Siniskalc.Heroes.Wpf`** hold what the Heroes of Might and Magic games share, and **`Siniskalc.Homm3`** and **`Siniskalc.Homm2`** are the editors of those games: see [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).

**`Siniskalc.DeathRally`** (net8.0-windows) is the editor for Death Rally (1996). It references `Siniskalc.Wpf` and `Siniskalc.Core` only: see its [README](../Siniskalc.DeathRally/README.md).

**`Siniskalc`** is the exe, the host that starts the window.
It holds `App`, `AppCompositionRoot` (the composition root: it builds all the components once from what it is given, with no optional parameter) and `AppServices` (the holder of the finished components; it builds none), and lists the games (`Homm3Module`, `Homm2Module` and `DeathRallyModule`), from the module factory that each game provides (`Homm3ModuleFactory`, `Homm2ModuleFactory`, `DeathRallyModuleFactory`: the wiring of that game, built from what the games share), and `AppInfo` (the name and the web addresses).
A game's data templates are merged in `App.xaml`.

```
Siniskalc.Core         No game, no UI: chunks, history, raw codec, settings, IGameModule / IGameEditor
Siniskalc.Wpf          No game: shell, base view models, controls, EditorViewModelBase, the navigation tree
Siniskalc.Heroes       The series, no UI: shared values and the interfaces of the entities, links and owner
Siniskalc.Heroes.Wpf   The series: the styles and blocks the pages are made of, the interfaces of the pages
Siniskalc.Homm3/
  Data/           Reading and writing savefile bytes: loaders, chunks, (de)serializers, edit sessions
  Entities/       Game vocabulary: artifacts, creatures, spells, skills, factions, buildings, ...
  Models/         Immutable views of what is in a save: heroes, players, castles, game setup
  Runtime/        Loading and holding the open game
  ViewModels/     MVVM view models and the navigation builder
  Views/          XAML pages (one page per kind of edit)
  Resources/      Files of the HoMM3 editor (the styles that only heroes need are in Views/Generic.xaml, with the template of the editor)
Siniskalc.Homm2/  The same folders for HoMM2
Siniskalc.DeathRally/  The same folders for Death Rally (1996); it references Siniskalc.Wpf and Siniskalc.Core only, not the Heroes libraries (its README says where the format comes from)
Siniskalc/        The exe: App, AppCompositionRoot (the composition root) and AppServices (what it builds); each game has its module factory in its own Runtime folder
SharpZipLib.GZip  Trimmed copy of SharpZipLib's GZip code, used by Siniskalc.Homm3 only (see "Savegame format" in `docs/homm2_3/KNOWLEDGE_BASE.md`).
Tests/            Unit tests (NUnit), one project per project (see below).
TestData/         Sample savegames (Roe, Sod, Hota, Homm2, DeathRally) and hero dumps used by the tests.
docs/             Architecture, errors, logging, user guide and future work of the editor; docs/homm2_3/ holds what is specific to the Heroes games (rules, architecture, what is known of the savefiles, game definitions).
```

Dependencies point one way: `Siniskalc` references the games and the libraries; `Siniskalc.Homm3` and `Siniskalc.Homm2` each reference `Siniskalc.Heroes.Wpf`, `Siniskalc.Heroes`, `Siniskalc.Wpf` and `Siniskalc.Core`; `Siniskalc.Heroes.Wpf` references `Siniskalc.Heroes` and `Siniskalc.Wpf`; `Siniskalc.Wpf` and `Siniskalc.Heroes` reference `Siniskalc.Core`.
Nothing in Core, WPF or Heroes should refer to the types of a game: a game gives them its values (`ChunkKind`, `ChangeArea`, `ByteRegion`s, `GameVersion` as an availability tier) and its collaborators, and each game wraps the generic types (`Homm3SaveDocuments`, `Homm3EditSessions`, `Homm3PendingChangesFactory` (an `IPendingChangesFactory` of `Siniskalc.Heroes`), `Homm3Enumeration`, and the same for HoMM2).
A game gets a project of its own that references the same libraries; HoMM2 is the second.
Death Rally is the third and the first that is no Heroes game: it uses only Core and Wpf, lists no catalogs (so the View menu has none), and uses the generic node kind `NavNodeKind.Record` for its drivers.
Its tests are in `Siniskalc.DeathRally.Tests` (`DeathRallyLayeringTests`).
A module tells the shell which files it reads (`IGameModule.OpenPattern`, `SavePattern`) and whether a file is its own (`IsOwnSavefile`, from the first `HeadLength` bytes).
The shell builds the Open dialog's filter from the modules and adds "All files".
A module also says what the About window shows for its game (`IGameModule.About`, a `GameAbout`; `AboutViewModel` lists the games as links).
The editor of a game says what its tree is searched for (`INavigationEditor.NavigationSearchPlaceholder` and `NavigationSearchHint`); a node is found by its title and by its `Keywords` (the car of a Death Rally driver).
A type carries no game prefix (`Siniskalc.Homm2.Models.HeroModel`): the namespace says the game, and the exe uses namespace aliases where it names both.

Each project has a test project with the same shape: `Siniskalc.Core.Tests` (fakes, no savefiles), `Siniskalc.Wpf.Tests`, `Siniskalc.Heroes.Tests`, `Siniskalc.Heroes.Wpf.Tests` (the blocks, rendered), and `Siniskalc.Homm3.Tests` and `Siniskalc.Homm2.Tests` (the real savegames, and the pages of each game opened in a window: `PageRenderingTests`).
`Siniskalc.Tests.Common` and `Siniskalc.Tests.Homm.Common` are test libraries, not test projects: they hold what the games' test projects would otherwise copy, and name no game and no test.
- `Siniskalc.Tests.Common` references only Core and Wpf and is for every game (`TestKinds`, `ByteDiff`, `WpfTestApplication`, `NoUserInteraction`, `VisualTree`, `SaveCache<TGame>`, `ViewModelLayering`, `TestFixtureConventions`).
- `Siniskalc.Tests.Homm.Common` adds what needs `Siniskalc.Heroes` (`PendingChangesFake`) and is for the Heroes games only.
  The tests of a game that is no Heroes game reference `Siniskalc.Tests.Common` alone, and `DeathRallyLayeringTests` checks that no Heroes assembly sits next to them.
A game's tests reference only that game's project, so they build the game from its module factory and never see the other game or the exe (`Homm3LayeringTests`, `Homm2LayeringTests`).
`Siniskalc.Tests` mirrors the exe: it references every game and tests the application as a whole (`AppCompositionRoot`, `AppServices`, the shell with all the games), with a few savegames of each game.

## Adding a game

A new game is a project that references `Siniskalc.Core` and `Siniskalc.Wpf` and supplies:

1. Its savefile: locator, chunks and collections, deserializers and `Safe...` serializers, differs, edit sessions, an `ISavegameService<Game>` (the shared `SavegameService<Game>`, whose parser is an `ISavegameParser<Game>` of the game) and a `Game : OpenGame`; collections derive from `ModelChunkCollection` (Core), and a list of records of one kind (mines, dwellings, shrines) is a `RecordChunkCollection<TChunk, TModel>` (Core) of `RecordChunk`s (or a chunk derived from it) built from a `RecordKit` (its deserializer, serializer and differ) and edited with `new EditSession<TChunk, TModel>(history, kind, index)`; the module (`IGameModule`) that recognises the file.
2. Its editor view model, an `EditorViewModelBase<Game>` that builds the pages and says which node each belongs to, and a `NavigationBuilder : INavigationBuilder<Game>` that fills the tree.
3. Its pages, built on the page bases, the header, the tabs and the controls of `Siniskalc.Wpf`; its `Generic.xaml`, which gives the data template of its editor; and its line in `AppCompositionRoot`.

A Heroes game supplies more (its catalogs, and pages made of the blocks of `Siniskalc.Heroes.Wpf`): see "Adding a Heroes game" in [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).
The order in which the second game was added, and what it taught, is there too ("How HoMM2 was added (lessons for the next game)"); most of it holds for any game.

## Layers

```
SaveDocumentHistory (Data)      immutable SaveDocument snapshots: Current, Original, Undo/Redo, Changed event; Apply runs the document's IDocumentReconciler, ApplyAsIs does not (hex edits, Revert all)
  SaveDocument                  one chunk collection per ChunkKind
    EditSession<TChunk,TModel>  one chunk + its model; Update(edit) deserializes, applies edit, serializes, pushes to history (given its IDeserializer and ISerializer)
      a game adds a session class only where it adds a member; a list of records of one kind has none: EditSession<TChunk,TModel>(history, kind, index) takes the (de)serializer of its RecordChunkCollection
Models / Entities               immutable models and game vocabulary
ViewModels                      hold immutable models, apply edits through reducers, never touch chunks
Views                           XAML
```

Reading and writing a chunk are separate (`IDeserializer<TChunk, TEntity>`, and `ISerializer<TChunk, TModel>` implemented by the `Safe...Serializer` classes), and a value the editor does not know never stops a load or gets overwritten: see `CLAUDE.md`. Constructors, factories and tests take these generics (and `IDiffer<TModel>`) as they are; a game declares its own interface only when it adds members.

Data flow of an edit: view -> view model property -> `TryUpdate(h => h.Reducer(...))` (`SessionPageViewModelBase`) -> `EditSession.Update` -> serializer -> `SaveDocumentHistory.Apply` -> `Changed` -> `ResettablePageViewModelBase.OnHistoryChangedCore` -> the page refreshes its child view models. A `GameRuleException` from the edit leaves the savegame as it was and shows its message as the page's notice.

The sessions, reconcilers and record collections of the Heroes games are in "Layers" of [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).

## How view models reach the models

View models never use chunks directly (a test, `ViewModelLayeringTests`, scans `ViewModels/*.cs` for them).
They ask the collections of the current `SaveDocument` (`History.Current`, or `History.Original` for the savefile as loaded) for models, and the edit session of a record for two things about it:

```
EditSession.IsDirty                differs from the savefile as loaded or saved
EditSession.Revision               an opaque token that changes when this struct is edited, so a view model can tell its own edits from others'
```

The hex editor is the one place that works on raw bytes, through the byte edit targets of a session.
The collections of the Heroes games (heroes, castles, players, obelisks) are in [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).

## Errors

What is thrown, who catches it and what the user is told: see [ERROR_MODEL.md](ERROR_MODEL.md).

## Logging

A class gets its logger from the static `LogFactory` in `Siniskalc.Core` (`private static readonly ILogger<T> Logger = LogFactory.For<T>();`); the loggers write nowhere until `AppCompositionRoot` calls `LogFactory.Install`, and
the forwarding logger looks the installed factory up on each use, so a logger created early is never stuck on the silent one.
Only the exe names Serilog: `LoggingSetup` reads `serilog.json` (sinks, template, path, rolling interval, days kept), replaces `{LogFolder}` in the path and the minimum level with what the user set in `settings.json`
(`LogFolder`, `LogLevel`, both optional), and returns the `ILoggerFactory`; `App.OnExit` disposes it to flush the file.
A settings file or a Serilog configuration that cannot be read stops the start with a Reset/Exit dialog (`App.StartServices`).
Where to log, the levels, how to write a message and what never to log are in [LOGGING.md](LOGGING.md).

## Hex views

`SelectedRecordHexPresenter<TContext>` in `Siniskalc.Wpf.Views` manages selected-record hex cards in every game that has them. Each card supplies its selection notifications, stable record key and byte-target factory; the presenter binds lazily while visible, preserves the grid for same-record edits, and releases targets and subscriptions on context replacement or unload. Layouts and target construction stay in the games.

```
IByteEditTarget (editable)   the byte edit targets a game makes for its records  ->  HexEditor (the Hex tab of a page, the hex card of a picked record)
  Regions                    the known fields of one chunk, from the game's layout classes
SaveHexDump (read only)      SaveRegionProvider  ->  HexViewer in SaveHexWindow                    Advanced > View save hex
```

What a region is painted as, and what the legend says for it, comes from its `ByteRegionKind`: a record with a label, a place in the legend and a colour.
Core has the kinds any savegame has (`Identity`, `Position`, `Stats`, `Resources`, `Header`, `Game`, `Other`, `Custom`); a game or a family declares the others beside its region tables (`HeroesByteRegionKinds`, the black market of Death Rally).

The viewer makes its lines when the grid asks for them (`HexRowList`), because a savefile is about a million bytes; the editor builds a `DataTable` and is for single chunks.
Making the viewer editable would need a byte edit target for the bytes that no chunk covers, and undo for them.

The hex tabs and the Advanced menu are only shown in advanced mode (`ShellViewModel.IsAdvancedMode`).
The Hex `NavButton` of each page binds its `Visibility` to it, and a `NavButton` that gets hidden while it is the selected tab selects the first tab.
The targets, region providers and hex cards of the Heroes games are in "Hex views" of [homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md](homm2_3/SINISKALC_HOMM2_3_ARCHITECTURE.md).

## Settings and backups

`SettingsStore` loads `UserSettings` (`%APPDATA%\Siniskalc\settings.json`) once and is the only thing that writes the file, so the recent files, `BackupOnSave` (default on), `AdvancedMode` (default off) and the two logging choices never overwrite each other.
`EnsureCreated` writes the file the first time, from `Siniskalc.Core/Resources/settings.default.json`.
A setting missing from the file keeps its default.
`AppCompositionRoot` builds one store and hands it to `RecentFilesStore`, `FileBackupServiceProvider` and `ShellViewModel`; tests build the store on a settings file of their own and pass it in.

`SavegameService.SaveGame` asks `IFileBackupServiceProvider` for the backup service and calls `Backup(path)` on it before it writes, when the file exists; a backup that fails stops the save and the exception reaches `SavegameFileCommands.Run`, which shows it.
`NumberedSavefileBackupService` copies the file to `name.bak`, or `name.bak<N>` with N one above the highest copy in the folder, never overwrites a copy, has no settings and throws when the file is missing. The provider serves it while `BackupOnSave` is on and `DisabledFileBackupService` (does nothing) while it is off.
