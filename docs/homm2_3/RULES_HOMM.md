# Rules of the Heroes of Might and Magic projects

These rules add to `CLAUDE.md` in the root of the repo; they are for `Siniskalc.Heroes`, `Siniskalc.Heroes.Wpf`, `Siniskalc.Homm2` and `Siniskalc.Homm3` and their test projects.
See [SINISKALC_HOMM2_3_ARCHITECTURE.md](SINISKALC_HOMM2_3_ARCHITECTURE.md) for how these projects fit together, [KNOWLEDGE_BASE.md](KNOWLEDGE_BASE.md) and [LOCATING_ENTITIES.md](LOCATING_ENTITIES.md) for what is known of the savefiles, [GAME_DEFINITIONS.md](GAME_DEFINITIONS.md) for the JSON definitions and [FUTURE_WORK_HOMM.md](FUTURE_WORK_HOMM.md) for planned work.

## Scope

- **Every instruction here applies to both games (HoMM3 and HoMM2) unless it names one game or clearly cannot apply to the other.** If you are in doubt whether a rule, a task or a change applies to both, ask before assuming.

## Code layout

- The root namespaces are `Siniskalc.Homm3`, `Siniskalc.Homm2`, `Siniskalc.Heroes` and `Siniskalc.Heroes.Wpf`.
- **What the games of the series share, and no single game, lives in `Siniskalc.Heroes` (no UI) or `Siniskalc.Heroes.Wpf` (WPF).** Neither references a game's project (`HeroesLayeringTests` checks it).
  A value goes there only when it means the same in every game (`Resource`, `GameDate`); a thing each game has its own set of (a colour, a faction, a skill) is an interface there (`IPlayerColor`, `IFaction`, ...) that each game implements with its own types (a colour or faction is an `AbstractEnumeration` class of the game; the owner of what no player has is the colour `Neutral` and a castle of no known faction has the faction `Neutral`, never `null`), and a page is made of the blocks of `Siniskalc.Heroes.Wpf` and binds to what `IPlayerPage` / `ICastlePage` say it has.
  Do not merge two games' tables (creatures, spells, artifacts) or enums (colours, skill levels) that differ in codes, sets or meaning.
  Add a type to the game's project (`Siniskalc.Homm3` or `Siniskalc.Homm2`) when it needs a layout, rule or entity of that game.
- The wrappers of generic Core types that keep the game in their name are `Homm3Enumeration`, `Homm2EditSessions`, `Homm2PendingChangesFactory`, `Homm2SaveDocuments`, `Homm2ChunkKinds` and their HoMM3 counterparts; the entry points are `Homm2Module`/`Homm3Module`, `Homm2EditorViewModel`/`Homm3EditorViewModel` and `Homm2EditorView`/`Homm3EditorView`.
- The test projects are `Siniskalc.Heroes.Tests`, `Siniskalc.Heroes.Wpf.Tests`, `Siniskalc.Homm3.Tests` and `Siniskalc.Homm2.Tests`.
  A game's test project references only that game's project and the test libraries `Siniskalc.Tests.Common` and `Siniskalc.Tests.Homm.Common` (never the other game or the exe `Siniskalc`; `Homm3LayeringTests` and `Homm2LayeringTests` check it). `Siniskalc.Tests.Homm.Common` holds what needs `Siniskalc.Heroes` (the fake of the pending changes); the libraries build what they need from the game's module factory (`Homm3ModuleFactory`, `Homm2ModuleFactory`).

## Layers

- When a change in one part of a hero must change another (equipped artifacts change the spells a hero can cast and its skills), a reducer on `HeroModel` does it, so the model is never left half updated.
- **View models and views never use byte chunks** (`HeroChunk`, `CastleChunk`, `PlayerChunk`, `BytesChunk`, `byte[]` of a savefile).
  They ask the collection classes (heroes by hero ID or name, castles, players by colour) for models.
- The byte layouts are `HeroOffsets`, `CastleLayout`, `PlayerLayout` and the other `...Layout` classes of each game's `Data` folder.
- When a field's byte can mean more than the model says (an unknown creature, an owner byte that is no colour, a flag that is any non-zero value), the serializer looks at the byte in the chunk and leaves it alone while the model does not disagree with what that byte reads as.
- **A value the editor does not know never stops a load.** A deserializer reads a byte that is no known entity as the first known one (a hero class that is unknown reads as `Knight`, a facing that is no direction as `North`; for a colour or a faction that is none or unknown, as its `Neutral` member; `null` only for a value that really can be absent) and does not throw.

## Dependencies

- What depends on the game version of a savefile (`VersionSpecificEntitiesProvider`, the hero reader and writer and the hero chunk collection) is made per savefile: the provider by `IVersionSpecificEntitiesProviderFactory`, the rest by `SaveDocumentFactory`, which is the one place besides `AppCompositionRoot` that builds such objects.
- `CastleBuilder` and `LevelCalculator` are static because they are reducers and tables.

## Values and limits

- The older HoMM3 limits are flat constants of `Constants.cs`; the rest are in a nested class per domain (`Constants.Hero`, `Constants.Map`, `Constants.Army`, ...).

## Tests

- The savefiles are named `<series>_<NN>_<what changed>.GM1` (see `TestData/README.md`), and `TestDataNamesTests` enforces it.
- The classes named after a scenario are those of a game version or a faction (`RoeCastleTests`, `HotaSaveTests`, `SodSaveTests`).
