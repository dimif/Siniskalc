# Siniskalc user guide: Heroes of Might and Magic III and II

Siniskalc edits savegames of Heroes of Might and Magic III (Restoration of Erathia, Armageddon's Blade, Shadow of Death and Horn of the Abyss) and Heroes of Might and Magic II (The Succession Wars and The Price of Loyalty).
Heroes Chronicles support is speculative and limited to heroes and towns.

Opening, saving, undo, settings, backups, the log and the hex tools are the same for every game; see the [Siniskalc user guide](../USER_GUIDE.md).
This page is about what the Heroes pages hold. Savegames are `.GM1`, `.CGM` and similar; a map is not a savegame.

## Standard game definitions

The editor loads entity definitions from `GameData\Homm2` and `GameData\Homm3` once at startup.
Editing these files requires restarting the editor; **File > Reload** reloads only the savegame.
Missing or invalid definitions stop startup with the file and cause; correct or restore the named file rather than expecting built-in fallback data.
There are no custom profiles or live reload.
See [Editing game definitions](GAME_DEFINITIONS.md) for the formats, supported effects and limits of JSON-only changes.

## The tree

The tree shows the game, then one node per player, each with its heroes, towns, mines and dwellings, then **Neutral** and the **Map**.
Below **Mines** the mines are grouped by the resource they give (Gold, Wood, ...), and below **Dwellings** (HoMM3) the dwellings are grouped by the faction of their creature, so `Red > Mines > Gold` holds the gold mines Red owns.
A player with no mine or dwelling has no such node.

## Pages

- **Game overview**: map and game setup read from the save (difficulty, date, who controls each player).
- **Player**: the seven resources (tab **General**), the heroes in the tavern, and the obelisks the player has visited (on maps that have obelisks).
  A player who owns no town has a "No towns: n days left" pill beside the name, in the overview and in the navigation tree, and a Banishing card on the General tab with the buttons 7 to 1 to change the days left. A player who has been banished stays in the game as they are and cannot be edited.
  Its **Mines** tab lists the mines the player owns (pick one to see and edit its guard, and change its owner) and its **Dwellings** tab (HoMM3) the dwellings it owns, with the creatures that can be hired there. A mine or dwelling given to another player moves to that player's tabs.
- **Neutral**: the heroes and towns nobody owns, and the mines and dwellings nobody has flagged (tabs **Heroes**, **Towns**, **Mines**, **Dwellings** and, in HoMM3, **Disabled heroes**; a tab with nothing in it is not shown). In HoMM3 the heroes the game keeps out of play (disabled in the map editor, or campaign heroes) are in the **Disabled heroes** tab and the **Disabled heroes** group of the tree rather than among the heroes you can hire; they cannot be given to a player. It has no resources and no Hex tab: the bytes of a neutral hero or town are on its own page, and those of a mine or dwelling below its list.
- **Map**: what the map keeps that no player owns: the adventure-map Black Markets and supported creature banks (HoMM3), the shrines and sphinxes (HoMM2). HoMM3's town Artifact Merchants share separate stock that is not shown or edited here.
- **Map navigation (HoMM3)**: **Map → Merchants** lists all located adventure-map Black Markets. **Map → Creature banks** groups **Dragon Utopias, Cyclops Stockpiles, Dwarven Treasuries, Imp Caches, Medusa Stores and Naga Banks**. Select a type for its summary and list, or a location below it to highlight that bank and scroll it into view. Types not yet supported are not listed.
- **Creature banks (HotA)**: shared overviews and cards show guards, rewards and defeated state, with guard presets and a Reset for another battle.
- **Hero**: primary and secondary skills, level, experience, class, spell points, movement, position, army, war machines, spell book, artifacts, backpack and biography.
- **Town**: owner, faction, mage guild level, garrison, built and buildable structures, creatures in the dwellings. In HoMM3 a town with an Artifact Merchant built also has an **Artifact merchant** tab. Its seven slots are shared by every town and owner, separate from the Map page's Black Markets. Clear a slot to mark it sold. The card's **Reset** (shown with an **edited** mark while the stock has unsaved changes) restores that stock only; the town's own **Reset** does not change it. Unsupported save layouts show an unavailable notice.

Also on the pages:

- **Overview, Order of play** (both games): lists the players in the order they play and highlights the one whose turn it is. Press another human player's button to give them the turn (a computer player cannot be given it); it is a pending change you can undo.
- **Hero, destination and facing** (both games): the tile the hero is heading to and the direction it faces can be edited.
- **Hero, places visited**: the places with a lasting bonus that the hero visited (HoMM3: learning stones, gardens of revelation and so on; HoMM2: forts, gazebos, witch doctor's huts and so on) can be forgotten or remembered one at a time, so the hero visits them again.
- **Hero, next battle**: the morale and luck for the next battle, and the buildings visited today (HoMM3 watering hole, swan pond, crypt and stables; ticking the Stables adds their movement points).
- **Hero, owner** (both games): giving a hero to a player keeps the players' lists in step. In HoMM3 a hero that is given to a player and has no tile on the map shows a warning in its header: set a position on the General tab before saving, or the game crashes.
- **Castle, owner** (both games): the drop-down lists only Neutral and the players of the game. In HoMM2, changing the owner does not update the shroud: a castle given to a human player in a part of the map they have not explored stays hidden until the map is uncovered.
- **Castle, Can build this turn** (HoMM2): the game's one-building-a-day flag.

## Advanced mode

Besides the **Hex** tab on every player, hero and town:

- a **Hex** card below the mine (and, in HoMM3, the dwelling) that is picked on the Mines and Dwellings tabs, which edits the bytes of that one record;
- a **Hex** card for the selected supported HoMM3 creature bank below its overview list.

## Things you may notice

- Heroes, creatures or towns the editor does not know (from a mod or a newer version of the game) should still load.
  They show up as the first entity in the game list (a hero class the editor does not know shows as Knight, the first hero class) and the file keeps its original byte until you change that field yourself.

## Troubleshooting

- The save does not load: the editor says when the file is not compressed like a savegame (or is damaged), or is not a savegame of a version it knows.
  Check it is a real savegame (`.GM1`, `.CGM`, ...) and not a map.
- For anything else (the game rejects or crashes on an edited save, reporting a problem) see the [Siniskalc user guide](../USER_GUIDE.md#troubleshooting-and-reporting-a-problem).
