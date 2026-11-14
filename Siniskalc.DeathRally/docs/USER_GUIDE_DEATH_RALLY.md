# Siniskalc user guide: Death Rally

Siniskalc edits savegames of Death Rally (1996, Remedy Entertainment): the full game and the shareware release.
Opening, saving, undo, settings, backups, the log and the hex tools are the same for every game; see the [Siniskalc user guide](../../docs/USER_GUIDE.md).
This page is about what the Death Rally pages hold. How the format was found, and what is verified and what is not, is in the [README of the project](../README.md).

## Savegames

- The game keeps its savegames beside `dr.exe` as `DR.SG0` to `DR.SG7`; the last is the quicksave. The shareware release keeps `DR.SW0` to `DR.SW7` beside `RALLY.EXE`.
- The window title reads "Death Rally (Shareware)" for a shareware savegame.
- Copy a savegame before you edit it; the editor also keeps numbered copies on save (see [Backups](../../docs/USER_GUIDE.md#backups)).

## Navigation tree

The tree lists the player first and then the 19 rivals in the order of the standings as per save file. The search box finds a driver by name or by car.

The **overview** has:

- the **difficulty** of the career, and the **name of the slot** the game lists, up to 14 characters;
- the **standings**: each driver with its rank, car and points, and "you" beside the player. Clicking a name opens the page of the driver.
- the **Adversary's car** card (below).

## Driver page
Allows editing of the following:

- **Car**: Beware that the game needs enough cars of the appropriate type to fill all the races or it might crash. Upgrading all Wraiths to Deliverators  (or viceversa), is typically fine, but giving everyone vagabonds isn't.
- **Colour**: Palette for rivals is limited to the in-game rival colours.
- **Upgrades**: Note that the editor respects the upgrade limits of the in-game cars; tests have shown that going over the limits result in a practically undriveable car.
- **Damage** only for the player, as rivals ignore it.
- **Career** the points of any driver; for the player also cash, wins, races and total income.
- **Black market** (player only player): mines (up to 32, instead of the standard 8), spikes, rocket fuel and sabotage. Note that when you have more than 8 mines, the black market will show the mines as unpurchased. They will show and work correctly in the race. Max capped to 32, which repeatedly tested OK. Higher counts caused the game to crash regularly.

- In advanced mode a driver's page has a **Hex** tab with the 108 bytes of its record.

## The Adversary's car

The end-game boss, the Adversary, has a unique car. The editor can't write it into the savegame as a car as it will cause the game to hang after loading. The overview has a button, **Drive the Adversary's car next race**, that modifies a number of parameters so that the game will allocate it to the player *for the next race only*. It will likely screw up your progression in the process, so there's that. 
What happens:

1. The editor moves your record to the end of the list and gives you more points than the drivers before the last two (or keeps the points you have when those already do the job).
2. The editor gives the driver just before you more points than you, so the game does not see you as the champion and does not start the one-on-one against the Adversary.
3. In the next race you drive the Adversary's car, painted in your colour and with its weapons, and the game calls you ADVERSARY.
4. Why only one race? afterwards the game sorts the drivers by their points again. If you want the car again for another race, you need to repeat the process.

## Troubleshooting

- The editor says the file is not a Death Rally savegame: the savegame has to be exactly 2179 bytes (the full game) or 2195 bytes (the shareware release). A savegame that someone edited with a hex editor and broke (for example a character number that is not one of the twenty, each once) is not recognised either.
- The car is very slow after you changed the car or the upgrades: the upgrades are over what the car takes; use **Max** to see its limits, or **None**.
- For anything else see the [Siniskalc user guide](../../docs/USER_GUIDE.md#troubleshooting-and-reporting-a-problem).
