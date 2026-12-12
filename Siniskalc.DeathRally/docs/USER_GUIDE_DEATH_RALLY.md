# Siniskalc user guide: Death Rally

Siniskalc edits savegames of Death Rally (1996, Remedy Entertainment): the full game and the shareware release.
Opening, saving, undo, settings, backups, the log and the hex tools are the same for every game; see the [Siniskalc user guide](../../docs/USER_GUIDE.md).
This page is about what the Death Rally pages hold. How the format was found, and what is verified and what is not, is in the [README of the project](../README.md).

## Savegames

- The game keeps its savegames beside `dr.exe` as `DR.SG0` to `DR.SG7`; the last is the quicksave. The shareware release keeps `DR.SW0` to `DR.SW7` beside `RALLY.EXE`.
- The window title reads "Death Rally (Shareware)" for a shareware savegame.
- Copy a savegame before you edit it; the editor also keeps numbered copies on save (see [Backups](../../docs/USER_GUIDE.md#backups)).

## Navigation tree

The tree lists the player first and then the 19 rivals, in the order of the standings in the savegame.
The search box finds a driver by name or by car.

The **overview** has:

- the **difficulty** of the career and the **name of the slot** the game lists, up to 14 characters;
- the **standings**: each driver with its rank, car and points, with "you" beside the player. Click a name to open the page of that driver;
- the **Adversary's car** card (see below).

## Driver page

- **Car**: the game needs enough cars of each type to fill all its races, or it may crash. Changing every Wraith to a Deliverator (or the other way round) is usually fine; giving everyone a Vagabond is not.
- **Colour**: a rival can only have the colours the game gives its rivals.
- **Upgrades**: the editor keeps to the upgrade limits of each car. A car over its limits loads, but it is very slow and hard to drive.
- **Damage**: the player only; the game ignores it for rivals.
- **Career**: the points of any driver; for the player also cash, wins, races and total income.
- **Black market** (the player only): mines, spikes, rocket fuel and sabotage. The editor allows up to 32 mines instead of the usual 8, which worked in races; higher counts crashed the game. With more than 8 mines the shop shows them as not bought, but they are there and work in a race.
- **Hex** (advanced mode): the 108 bytes of the driver's record.

## The Adversary's car

The end-game boss, the Adversary, drives a car of its own. The editor cannot write that car into a savegame: the game hangs after loading it.
Instead, the button **Drive the Adversary's car next race** on the overview rearranges the standings so that the game gives you the Adversary's car for the next race only:

1. Your record moves to the end of the list, and you get more points than the drivers before the last two (or keep your points if they already do).
2. The driver just before you gets more points than you, so the game does not see you as the champion and does not start the one-on-one against the Adversary.
3. In the next race you drive the Adversary's car, in your colour and with its weapons, and the game calls you ADVERSARY.

The effect lasts one race, because the game sorts the drivers by points again afterwards. To get the car again, press the button again.
The rearranged standings can disturb your progress in the career, so work on a copy of the savegame. The whole change is one step of the history; **Undo** puts everything back.

## Troubleshooting

- The editor says the file is not a Death Rally savegame: a savegame is exactly 2179 bytes (the full game) or 2195 bytes (the shareware release), and most of its records must hold a character and a car the game has. A savegame broken in a hex editor may fail this.
- The car is very slow after you changed the car or the upgrades: the upgrades are over what the car takes. Use **Max** to see its limits, or **None**.
- For anything else see the [Siniskalc user guide](../../docs/USER_GUIDE.md#troubleshooting-and-reporting-a-problem).
