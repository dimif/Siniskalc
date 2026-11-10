# Siniskalc user guide: Death Rally

Siniskalc edits savegames of Death Rally (1996, Remedy Entertainment): the full game, as sold on Steam, and the shareware release.
Opening, saving, undo, settings, backups, the log and the hex tools are the same for every game; see the [Siniskalc user guide](USER_GUIDE.md).
This page is about what the Death Rally pages hold. How the format was found, and what is verified and what is not, is in the [README of the project](../Siniskalc.DeathRally/README.md).

## Savegames

- The game keeps its savegames beside `dr.exe` as `DR.SG0` to `DR.SG7`; the last is the quicksave. The shareware release keeps `DR.SW0` to `DR.SW7` beside `RALLY.EXE`.
- **Save As** accepts only those names, because the game lists no other. A savegame is recognised by its size and content, not by its name, so a copy under another name still opens (**File > Open**, "All files").
- The window title reads "Death Rally (Shareware)" for a shareware savegame.
- The game is a DOS program under the shareware release: run it in an emulator such as DOSBox. The editor only reads and writes the savegames.
- Copy a savegame before you edit it; the editor also keeps numbered copies on save (see [Backups](USER_GUIDE.md#backups)).

## The tree and the overview

The tree lists the player first and then the 19 rivals in the order of the standings. Each driver has its rank in front of its name, a dot in the colour of its car and its car beside it. The search box finds a driver by name or by car. The Catalogs menu is hidden: the game has no artifacts or creatures.

The **overview** has:

- the **difficulty** of the career, as the game words it (Speed makes me dizzy, I live to ride, Petrol in my veins), and the **name of the slot** the game lists, up to 14 characters;
- the **standings**: each driver with its rank, car and points, and "you" beside the player; a name opens the page of the driver;
- the **Adversary's car** card (below).

## A driver's page

- **Car**: the six cars of the shop (Vagabond, Dervish, Sentinel, Shrieker, Wraith, Deliverator), with **Dwn** and **Upg** for the next cheaper and dearer one. A cheaper car lowers the upgrades it does not take: a car with more upgrades than it takes loads but is very slow in the game.
- **Colour**: click the strip, or type the number. The player has the paint strip of the game; a rival has the colour of its character.
- **Upgrades**: engine, tires and armor, as many marks as the car takes, with **Max** and **None**.
- **Damage** (the player): in percent.
- **Career**: the points of any driver; for the player also the cash, the wins (never more than the races), the races, the last prize and the total income.
- **Black market** (the player): the mines, spikes, rocket fuel and sabotage, a tile each, with **All** for everything the shop sells and a count for the mines with **Max** (up to 32 seemed to work in a race).
- The name of a driver is edited in the header, up to 11 characters.
- In advanced mode a driver's page has a **Hex** tab with the 108 bytes of its record.

A rival's page shows only its car, upgrades, colour and points.

## The Adversary's car

The end-game boss, the Adversary, has a car the shop does not sell, and it cannot be written into a savegame as a car (the game hangs after loading). The overview has a button, **Drive the Adversary's car next race**, that makes the next race give it to you:

1. It moves your record to the end of the list and gives you more points than the drivers before the last two (or keeps the points you have when those already do the job).
2. It gives the driver just before you more points than you, so the game does not see you as the champion and does not start the one-on-one against the Adversary.
3. In the next race you drive the Adversary's car, painted in your colour and with its weapons, and the game calls you ADVERSARY.

It lasts one race: afterwards the game sorts the drivers by their points again, so press the button again, with a saved copy, for another race. The order of the drivers and your points change; **Undo** puts them back. In the full game the effect was tried by hand with the same arrangement; in the shareware the Adversary's final face-off never starts. See the README of the project for how this was found.

## Troubleshooting

- The editor says the file is not a Death Rally savegame: the savegame has to be exactly 2179 bytes (the full game) or 2195 bytes (the shareware release). A savegame that someone edited with a hex editor and broke (for example a character number that is not one of the twenty, each once) is not recognised either.
- The car is very slow after you changed the car or the upgrades: the upgrades are over what the car takes; use **Max** to see its limits, or **None**.
- For anything else see the [Siniskalc user guide](USER_GUIDE.md#troubleshooting-and-reporting-a-problem).
