# Architecture: Heroes of Might and Magic II and III

What the editors of Heroes of Might and Magic II and III add to Siniskalc.
The parts that know no game (the editing engine, the shell, the page bases, settings, backups, logging) and how a game plugs into them are in [../SINISKALC_ARCHITECTURE.md](../SINISKALC_ARCHITECTURE.md); read that first.

## Projects

**`Siniskalc.Heroes`** (net8.0, no UI) is what the games of the series have in common and that knows no single game.
It holds the values that mean the same in every game (`Resource`, `GameDate`, `TavernHeroes`, `ChangeAreas`), and small interfaces for the things each game has its own set of: `IPlayerColor`, `IFaction` and `ISecondarySkill` (all `IGameEntity`), `ILink` (a hero or town shown as a name that opens it) and `IOwnerChoice`.
A game implements them with its own types, and is free to repeat itself: factions and secondary skills come from the game's immutable JSON catalog, while HoMM2's `Color` and HoMM3's `PlayerColor` remain fixed `AbstractEnumeration`s. Models, readers and view models use those typed entities, not JSON records. `SkillLevel` is not per game: it is one shared `AbstractEnumeration` (None, Beginner, Intermediate, Expert; `SkillLevel.Of(code)`), because every savegame holds it as 0 to 3.
A colour has a `Neutral` member (code 255, which is the byte of a savefile for what no player owns), and each game's catalog defines a neutral faction (normally code 99). Neutral choices are excluded where a picker requires a playable faction. An unknown colour or faction reads as neutral, so owners and creature factions are never `null`. `OwnerNames<TColor>` names the owners and `ByteEnumerations` handles fixed colour bytes; faction readers and safe serializers use the catalog, preserving unrecognised bytes while the model still holds the stand-in.
A level a hero has not learned is `SkillLevel.None`, whatever the game stores.
The colours the editor draws a player with are in `PlayerPalette`, by the name of the colour; they are the editor's colours and not what a savefile holds.
`Siniskalc.Heroes` references nothing of a game and no UI (`HeroesLayeringTests`).
The creature, spell and artifact tables remain game-specific: they differ in codes, sets or meaning. `MapPosition`, `HeroPosition` and `MapHeader` are shared values.
`MapPlaces<TKind>` holds the places a hero can visit, by kind, each with its number (the bit of the hero's set of the kind); the game's loader numbers them as its savegame does (HoMM2's `MapPlacesReader` from 1 in the order of the map, keeping the first `Constants.Hero.MaxVisitedPlacesPerKind`; HoMM3's `MapPlacesLoader` from the numbers of the cells), and HoMM3's `MapPlaces` derives from it to add the merchants and the places heroes stand on.

**`Siniskalc.Heroes.Wpf`** (net8.0-windows) is the look of the pages of a Heroes game, and knows no single game either.
`Styles/PageStyles.xaml` has the empty note, the templates of a fact row and a link, and the styles of the blocks every page is made of:
 `ResourcesPanel` (a card for each resource, the quick add buttons, a game's own cards in between), `ItemsCard` (a heading and a list, with a note for an empty one), `OwnerPicker` and `HeadedCard` (a card with a heading, a summary and content).
The header and the tabs of a page are not among them: `PageHeader` (the marker, the name, what the page adds, the "edited" mark and Reset), `TabStripStyle` and the tab panels (`TabPanel0` to `TabPanel7`, shown while the page's `SelectedTab` is their number) are in `Siniskalc.Wpf`, since they know no game, and Death Rally's driver page uses them too.
A game's page puts its own content in the blocks; both player pages add the Banishing card (`DaysLeftCard` over `DaysLeftCardViewModel`, the days left of a player who owns no town) to the `ResourcesPanel`.
A game's `Generic.xaml` merges `PageStyles.xaml`. Inside it a `StaticResource` finds only what is defined above it, so the styles of the controls come last.
The blocks bind to what `IResettablePage`, `IResourcesPage`, `IPlayerPage`, `ICastlePage` and `IHeroPage` say a page has (`PageContractTests` puts them on pages that have nothing else).
The page view models share `ResettablePageViewModelBase` (tab, pending changes, Reset, dispose), which with `IResettablePage` and `SessionPageViewModelBase<TModel>` is in `Siniskalc.Wpf` (the edit a page refuses is a `GameRuleException` of `Siniskalc.Core`): HoMM3's hero, castle and player pages and Death Rally's driver page derive from `SessionPageViewModelBase<TModel>` (the page reads and writes one record through an `IEditSession<TModel>`), both Map pages from `RecordsPageViewModelBase`, and so do HoMM2's (an owner change is a plain edit there; the records that follow it are put in step by the document's reconciler, below).

**`Siniskalc.Homm3`** (net8.0-windows) is the editor for Heroes of Might and Magic III.
It supplies what is specific to the game: where things sit in a savefile, how they are found and converted to models, what the entities are called, the pages that edit them, and the editor that shows them (`Homm3EditorViewModel`, `Homm3EditorView`, `Homm3Module`).

**`Siniskalc.Homm2`** (net8.0-windows) is the editor for Heroes of Might and Magic II, built the same way: `Data` (the layouts of the header, players, heroes and castles, the locator that finds them in the base game's and in the Price of Loyalty's savegames, the chunks and their collections, the deserializers, serializers and differs), `Entities`, `Models`, `Runtime` (`Game`, the parser and `Homm2Module`), and `ViewModels` and `Views` (the overview, the player, hero and castle pages and the navigation builder). Its format is in the HoMM2 part of [KNOWLEDGE_BASE.md](KNOWLEDGE_BASE.md) and the `Siniskalc.Homm2/Data/*Layout.cs` classes.

## Standard game definitions

The standard entity data belongs to each game, not to Core or the shared Heroes projects.
`GameData\Homm2` and `GameData\Homm3` beside the application contain the shipped JSON for the supported versions.
Files are resolved relative to the application, never the current working directory.
The game's project copies its definitions to build and publish output; the files must be distributed with the executable.

`App` gives `AppCompositionRoot` one `IGameDefinitionReader` (`JsonGameDefinitionReader`), which it supplies to the game module factories; the factories have no default.
At startup they read and validate their standard definitions and build typed, immutable catalogs.
Opening a savefile selects its version's already loaded data; it does not read the definitions again.
Every document and its collaborators retain that catalog snapshot throughout loading, editing, pending changes, undo/redo and saving.
There is no mutable global current catalog and neither game can change the other's definitions.

JSON holds creature and ability data, artifacts and their supported effects, factions, castle buildings, supported map-object definitions, spells, hero/faction mappings, secondary skills, spell groupings and war machines where applicable.
Both games organize adventure-map metadata as `standard\mines.json`, `visitablePlaces.json`, `visitEffects.json` and `mapObjects.json`, with the same responsibilities but game-specific records and storage policies.
HoMM2's spell categories live in `spellTypes.json`; they remain distinct from the combat/adventure spell kind.
References use stable entity IDs rather than localized names or positions in a list.
Common flags and ordinary roles can be omitted. Artifact modifiers are sparse attribute/amount lists, not separate effect identities or objects full of zeroes.
Array position supplies the catalog's default order, not a forced order for every finder or page.
The `Neutral` faction, HoMM3's `all` spell school and the `Ranged` ability are recognized by stable IDs rather than authored classification flags.
Unknown required entities use code 0 as editor business logic; no JSON record chooses a fallback.
HoMM3 ships one standard directory for every version, using short version identifiers and per-creature `versionInfo` statistics where the versions differ.
Save codes remain format-specific; in particular a castle building's bit is interpreted in the context of its faction, not as a globally unique entity code.
Readers, independent safe serializers, reducers, finders and pages use the same typed catalog, not JSON documents.

Definitions supply data and parameters for implemented behaviours, not executable scripts.
New faction content can use existing dwelling, building and effect policies without adding faction-specific branches.
Binary offsets, record sizes, scanning algorithms and encoding stay in the game's Data layer.
The format's fixed capacities still apply: adding data does not enlarge a hero table, spell bitset or building mask, and does not add support to the game executable itself.
Genuinely new binary layouts or behaviour implementations still require C#.

Definitions are read once per application run.
After editing JSON, restart the editor; reopening a savefile is not enough.
There are no custom profiles, user overrides, live reload or in-app entity editor.
Invalid or missing standard definitions prevent startup with `GameDefinitionException`; correct or restore the named file and restart.
This does not change the separate rule that an unknown value inside a savefile loads safely and its original bytes are preserved.
See [GAME_DEFINITIONS.md](GAME_DEFINITIONS.md) for the actual per-game file formats, inheritance, extension examples and contributor checks.

## Adding a Heroes game

A new game (HoMM1, fheroes2, VCMI, HoMM4 and later) is a project that references the libraries above and supplies:

1. Its savefile: locator, chunks and collections, deserializers and `Safe...` serializers, differs, edit sessions, an `ISavegameService<Game>` (the shared `SavegameService<Game>`, whose parser is an `ISavegameParser<Game>` of the game) and a `Game : OpenGame`; collections derive from `ModelChunkCollection` (Core), and a list of records of one kind (mines, dwellings, shrines) is a `RecordChunkCollection<TChunk, TModel>` (Core) of `RecordChunk`s (or a chunk derived from it) built from a `RecordKit` (its deserializer, serializer and differ) and edited with `new EditSession<TChunk, TModel>(history, kind, index)`; the module (`IGameModule`) that recognises the file.
2. Its entities and models, with the catalogs that give `IPlayerColor`, `IFaction` and `ISecondarySkill` to the view models (`SkillLevel` is shared).
3. Its editor view model, an `EditorViewModelBase<Game>` that builds the pages and says which node each belongs to, and a `NavigationBuilder : INavigationBuilder<Game>` that fills the tree.
4. Its pages: view models that implement `IPlayerPage` and `ICastlePage` (and `IResettablePage`, `IOwnerChoice` where they apply), built from the blocks of `Siniskalc.Heroes.Wpf`, with the content only that game has put into them.
5. Its `Generic.xaml`, which merges `PageStyles.xaml` and gives the data template of its editor, and its line in `AppCompositionRoot`.

What a second savefile format of the same game (fheroes2 for HoMM2, VCMI for HoMM3) would share is the entities, models and pages; splitting the game's project into the rules and the format is left until the first of them is started.

### How HoMM2 was added (lessons for the next game)

The order that worked, each step with the whole suite green and the same test numbers as before:

1. **Housekeeping.** Rename the saves to `TestData/README.md` rules with a README per folder. Keep the other game's saves out of the first game's test project (`Siniskalc.Tests` once parsed every `*.GM?` under `TestData` as HoMM3); the new game's test project copies its own and has its own naming test (`.GX1` is not added to the HoMM3 one).
2. **Split the first game out** of the exe into its own library (mechanical, `git mv` so `git log --follow` works, namespaces follow the folders), then make the exe a thin host: `IGameEditor` / `IGameModule` in Core (`IsOwnSavefile(path, head bytes)` picks the game from the first 16 bytes), `ShellViewModel` and `ShellWindow` in Wpf.
3. **Data layer first**: locator (checks that every table entry holds its own number and refuses anything else with `UnsupportedSavefileException`, never misreads), layouts, chunks and collections, separate deserializers and `Safe...` serializers, models with value types that compare by content, entity tables, tests that load and write back every save byte for byte.
4. **Write test with the game before building editing.** `EditedSaves` (in the tests) builds one save per kind of edit plus an unchanged control, and an `[Explicit]` test writes them to `TestData/<Game>/out` (git-ignored) with a README of what to look at; the user loads them in the real game. A control that fails means the game checks a name, date or checksum; an edit that fails means that record is checked; an edit that loads but shows something else means the layout is wrong. In HoMM2 this found that the savegame keeps the primary skills with the artifacts' bonus already in them (the game moves them with the artifact; the same was then found for HoMM3 by comparing the Arts saves), and that dwellings have levels.
5. **Viewer, then editing**: pages with tabs, reducers on immutable models, shared view models; an edit is marked "not tried in the game" in the docs until the user has loaded it.
6. **Share what means the same** (the `game-reconciler` agent keeps that list), with the game-specific wrappers kept.

Facts about the game files that shaped the design: HoMM2 only accepts savegame names of at most 8 characters before the extension. The module supplies the rule (`IGameModule.ValidateSavegameName`, default "any name"), which "Save as" asks before writing; the backup keeps the game's extension plus `.bak`, which the game does not list. The saves the tool writes for the game to load get 8-character upper-case names (`E01GOLD.GM1`), and the writer keeps the file name the game stores inside the save (the buffer at `0x29E`). Entity tables of HoMM2 were made from the open-source engine fheroes2 (read only, no code copied) and checked against the saves.

## Layers

```
SaveDocumentHistory (Data)      immutable SaveDocument snapshots: Current, Original, Undo/Redo, Changed event; Apply runs the document's IDocumentReconciler
                                (PlayerListsReconciler of each game keeps the players' lists of heroes and castles, the HoMM3 table of hero owners and the days left in step with the owners), ApplyAsIs does not (hex edits, Revert all)
  SaveDocument                  one chunk collection per ChunkKind (heroes, castles, players, obelisks, and the records of the map: mines, dwellings, merchants, the turn, hero owners, ...)
    EditSession<TChunk,TModel>  one chunk + its model; Update(edit) deserializes, applies edit, serializes, pushes to history (given its IDeserializer and ISerializer)
      a session class only where it adds a member: HoMM3 HeroEditSession / CastleEditSession (IHeroSession, ICastleSession: what the pages ask of the savefile), PlayerEditSession of both games (IsDirty counts the model only),
      EditSession<ObeliskChunk, ObeliskVisits<TColor>> (shared Core type); HoMM2's heroes and castles use EditSession<TChunk,TModel> itself (Homm2EditSessions.CreateHeroSession / CreateCastleSession)
      the records of the map (mines, dwellings, merchants, shrines, sphinxes) have no session class: EditSession<TChunk,TModel>(history, kind, index) takes the (de)serializer of their RecordChunkCollection
Models / Entities               immutable models and game vocabulary (HeroModel, SpellBook, Artifact, ...)
ViewModels                      hold immutable models, apply edits through reducers, never touch chunks
Views                           XAML
```

Reading and writing a chunk are separate (`IDeserializer<TChunk, TEntity>`, and `ISerializer<TChunk, TModel>` implemented by the `Safe...Serializer` classes), and a value the editor does not know never stops a load or gets overwritten: see `CLAUDE.md`. Constructors, factories and tests take these generics (and `IDiffer<TModel>`) as they are; a game declares its own interface only when it adds members (HoMM3's `ICastleDeserializer`, `IHeroDeserializer`, `IPlayerDeserializer` and `ICastleDiffer`, HoMM2's `ICastleDeserializer` and `IHeroDeserializer` with `DeserializeOwner`, and both games' `IPlayerDiffer`, which is no `IDiffer`).

HoMM3's town Artifact Merchants use one `TownMerchant` record collection, separate from the adventure-map `Merchants` collection. `ICastleSession.CreateTownMerchantSession` gives every town a session for that same stock; the town page only shows its tab while the building is built. Both stock collections reuse the merchant model, reader, writer and view model, with the differ given the correct chunk kind. Shared stock has its own dirty indication and reset, independent of the town's reset.

HotA Dragon Utopias, Cyclops Stockpiles, Dwarven Treasuries, Imp Caches, Medusa Stores and Naga Banks share `CreatureBankChunk`, immutable `CreatureBankModel`, `CreatureBankViewModel` and `CreatureBankCard`. `CreatureBankKind` identifies the game's six supported kinds; pure `CreatureBankPresets` supplies their observed guard/resource tables. The Map page filters one shared model-session collection by kind, using the same overview, card template and selected-record hex presenter for every group. Artifact slots exist only for Utopias. A defeated non-Utopia record cannot recover its random centre upgrade: its VM keeps an explicit prospective reset choice, without writing a cleared record merely to store a UI preference.

Each bank chunk retains its separate entrance location and occupying-hero identity. `CreatureBankReconciler` wraps `PlayerListsReconciler`: restoring or reverting the guards also updates the entrance state in the grid or the occupying hero's true header. Grid entrances are extra bank patch parts; occupied entrances remain owned by the hero, preventing overlapping patches. Reverts restore original state bits and guard upgrade, while undo/redo retain complete document snapshots. The independent serializer writes changed guard settings, resource presets and artifacts without calling the deserializer or rerolling rewards. Raw non-preset guard/resource bytes survive unrelated model edits while their interpreted settings are unchanged. `CreatureBankRegionProvider` describes the selected bank record only, not its separate entrance.

Obelisk byte conversion is shared in `Siniskalc.Heroes.Data`: `ObeliskDeserializer<TColor>` and `SafeObeliskSerializer<TColor>` take `ObeliskFlagsLayout(FlagsOffset, CountOffset)`. Without a stored count, positions give the count; with one, the byte bounds reading and writing even when positions differ. Writing also stops at the model's flag count and preserves the remaining bytes.

## Artifacts, spells and skills

```
Artifact                 EffectInfo.SpellGrants (SpellGrantProvider: named spells, a school, or a level; resolved per game version) + GrantsSpellBook
EquippedArtifacts        GrantsSpellBook; GetTotalEffects() unions. IGrantedSpellsResolver (GrantedSpellsResolver, one per game version) turns them into spell -> names of the artifacts that give it
SpellBook                HasSpellBook, Learned, Granted (from artifacts), OtherAvailable. Available = all three. Immutable.
HeroModel                keeps what depends on the equipped artifacts up to date whenever the artifacts, game version, spell book or skills
                         are set (Reconcile): spell grants, ArtifactEffects, and PrimarySkills (the bonus, and the saved skills move by what the artifacts add or no longer add).
                         WithEquippedArtifacts(...) is the reducer: it also gives the spell book Titan's Thunder brings (and never takes it back)
HeroPrimarySkills        Atk/Def/Pow/Kno = the saved values, which have the artifacts' bonus in them (as in HoMM2); Bonus = what the artifacts add; Base... = saved minus bonus. Equality compares the saved values.
HeroViewModel(session, ..., EffectLineProvider)
  SpellsViewModel(gameVersion, Func<SpellBook>, Action<Func<SpellBook, SpellBook>>)    no HeroModel
  EquippedArtifactsViewModel -> one ArtifactSlotViewModel(label, createFinder, onPicked) per slot
  BackpackViewModel          -> one BackpackSlotViewModel per slot -> ArtifactSlotViewModel(label, createFinder, onPicked)
  ArtifactSlotViewModel asks the factory it was given for its finder when the popup is first shown; the owner decides what the finder offers.
EffectLineProvider       built once by the Homm3 module factory, passed down by constructor (labels in one place for localization)
```

Facts the savefiles settled (TestData/Hota/Arts): every tome also gives Visions and Magic Arrow (spells of no school); Angelic Alliance gives no spell; Titan's Thunder gives Titan's Lightning Bolt and a spell book.
The file only has one "available" flag per spell, so a spell that is both granted by an artifact and available for another reason is indistinguishable from one that is only granted once it has been saved.

## How view models reach heroes, castles and players

View models never use chunks directly (a test, `ViewModelLayeringTests`, scans `ViewModels/*.cs` for them).
They ask the collections of the current `SaveDocument` (`History.Current`, or `History.Original` for the savefile as loaded):

```
Heroes   (HeroChunkCollection)     IndexOfId(heroId), FindById(heroId), FindByName(name), GetSummaries(), GetSummary(index)     HeroSummary carries Index, HeroId, Name, Owner, ...
Castles  (CastleChunkCollection)   GetModels() (read once per version of the collection), GetModel(i), GetName(i), FindByGarrisonedHero(heroId)
Players  (PlayerChunkCollection)   GetModel(i), GetColor(i), GetColors(), FindByColor(color)
Obelisks (ObeliskChunkCollection<TColor>, in Siniskalc.Heroes, with ObeliskVisits<TColor>, ObeliskChunk and ObeliskDiffer<TColor>)  Any, GetModel() (the visited obelisks, or null when the savefile has none to show); edited with CreateObeliskSession()
SaveDocument.GameVersion
EditSession.IsDirty                differs from the savefile as loaded or saved
EditSession.Revision               an opaque token that changes when this struct is edited, so a view model can tell its own edits from others'
```

A hero's reference id is translated to its page index by `IHeroSummaries.IndexOfId`. HoMM3 resolves `HeroModel.HeroId` in its records; HoMM2 references table indexes. HoMM2's scenario portrait byte (exposed as `HeroModel.PortraitId`, and not part of `IHeroModel`) can differ from the reference id, so its collection supplies `HeroSummary.HeroId` and `Index` from the table index. A castle is identified by its index, a player by its colour.
The hex editor is the one place that works on raw bytes, through the byte edit targets of a session.

Both games derive `Game` from `HeroesSavegameBase<PlayerColor>` and use `SaveMetadata<PlayerColor>` for read-only header facts; their current-player overrides read the editable turn records. Both overviews use `OverviewViewModelBase` for player-card construction and `PlayersInGame.Of` for the same inclusion rule as navigation. Refresh is owned by `EditorViewModelBase` through `IRefreshableViewModel`, on a history change while the overview is shown and before returning to it. Player resource rows are built through `ResourcesEditorViewModel.ForPlayer`, with each game's limits and optional income notes.

## Locating

How heroes, castles, players, the date and the map header are found in a savefile: see [LOCATING_ENTITIES.md](LOCATING_ENTITIES.md).

## Navigation tree

`OwnerNavigationBuilderBase` (Heroes.Wpf) fills the tree: the game, then one node per owner made by `OwnerNavGroup`, then what a game adds (the Map node). An owner's node holds sections in the order of the tabs of its page (`OwnerTabs`: General 0, Heroes 1, Towns 2, Mines 3, Dwellings 4, Obelisks 5, Hex 6): `Heroes` and `Towns` list their entries directly, `Mines` and `Dwellings` hold a group for each resource or faction (`NavGroup`, node kind `OwnerSubGroup`) whose children are the mines or dwellings (`HeroesNavNodeKinds.Mine`, `Dwelling`). A section is only made when it has entries. The groups are a kind of their own (`HeroesNavNodeKinds.OwnerSubGroup`), not tab nodes: `NavigationTree` keeps one node for each kind, number and tab, and `PlayerTabNode` looks for `PlayerTab` nodes only. The kinds of node of the Heroes games are `HeroesNavNodeKinds` and their lookups (`HeroNode`, `CastleNode`, `PlayerTabNode`, ...) are the extension methods of `NavigationTreeExtensions`, both in `Siniskalc.Heroes.Wpf`; the generic tree only has `Node(kind)`, `Node(kind, index)`, `Node(kind, index, tab)` and `NodesOf(kind)`. The kinds of region of the hex views that only these games have (`Creatures`, `Spells`, `Artifacts`, ...) are `HeroesByteRegionKinds` in `Siniskalc.Heroes`.

What nobody owns is the node `Neutral` (kind `Neutral`, its sections `NeutralTab`), with a page of its own (`NeutralPageViewModelBase` in Heroes.Wpf, `NeutralViewModel` and `NeutralPage` in each game) whose tabs are numbered from the heroes (`NeutralTabs`). Mines and dwellings of one owner are `MinesListViewModel` and, in HoMM3, `OwnedMapObjectsViewModel`, which show the rows whose owner is that owner: the list is filtered again on every history change, so a record given to another owner leaves one page and joins the other. `StructureKey` includes the owners of the mines and dwellings, so the editor rebuilds the tree when one of them changes hands.

Player countdowns are navigation notes, refreshed from the current document after edits, undo and redo in both games; they are not part of the fixed subtitle.

The Map page keeps the records no player owns: merchants and supported creature banks (HoMM3), shrines and sphinxes (HoMM2). HoMM3's Map navigation has separate Merchants and Creature banks sections; a bank type opens its summary/list, and location children select, highlight and reveal individual cards without replacing the list. Map remains available when banks exist but merchants do not. HoMM2 always includes its Map node, even without shrines or sphinxes, so the Bytes tab can still reach mines, the current turn, castles built this turn and obelisks.

## Hex views

`SelectedRecordHexPresenter<TContext>` in `Siniskalc.Wpf.Views` manages selected-record hex cards in both games. Each card supplies its selection notifications, stable record key and byte-target factory; the presenter binds lazily while visible, preserves the grid for same-record edits, and releases targets and subscriptions on context replacement or unload. Layouts and target construction stay in the games.

```
IByteEditTarget (editable)   HeroByteEditTarget / PlayerByteEditTarget / CastleByteEditTarget  ->  HexEditor (hero, player and castle pages)
                             MineByteEditTarget / DwellingByteEditTarget (HoMM3)                 ->  HexEditor (card below the picked mine or dwelling)
  Regions                    HeroRegionProvider / PlayerRegionProvider / CastleRegionProvider     known fields of one chunk, from the layout classes
                             MineRegionProvider / DwellingRegionProvider (HoMM3)                  the fields of a record, from MineLayout / DwellingLayout
SaveHexDump (read only)      SaveRegionProvider  ->  HexViewer in SaveHexWindow                    Advanced > View save hex
```

`SaveRegionProvider` places the regions of every chunk at its position in the savefile (`ByteRegion.Shifted`), and adds the savefile header, the map header, the setup of the players and the date, using the `Locate`/`FindOffset` methods of their locators.
A hero with a biography has its header and biography in front of the chunk, so the fields of the chunk that fall in the header are left out and the header's own regions are used.
The View menu's **View Artifacts** / **View Creatures** are the two entries of `IObservableGameEditor.Catalogs` of each game's editor (an `EditorCatalog` is a name and a way to make its finder; the shell lists whatever the editor offers, and each game's editor builds a code-showing, action-less finder: `ArtifactFinderViewModel.ForCatalog`, the catalog constructor of `CreatureFinderViewModel`) and `CatalogWindow` shows it; `ByteCodeText` (Core) formats a code and decides which search words match it.

The viewer makes its lines when the grid asks for them (`HexRowList`), because a savefile is about a million bytes; the editor builds a `DataTable` and is for single chunks.
Making the viewer editable would need a byte edit target for the bytes that no chunk covers, and undo for them.

The hex tabs and the Advanced menu are only shown in advanced mode (`ShellViewModel.IsAdvancedMode`).
The Hex `NavButton` of each page binds its `Visibility` to it, and a `NavButton` that gets hidden while it is the selected tab selects the first tab.
The Hex cards below a mine or a dwelling (the shared `OwnedMinesCard` of `Siniskalc.Heroes.Wpf`, whose data context is an `IOwnedMines` and which HoMM3 fills with the guard editor through `Detail`, and HoMM3's `OwnedDwellingsCard`) do the same through `AdvancedModeVisibility.Apply`, which makes the binding once the card is loaded in a window (a binding to an ancestor made earlier reports an error).
