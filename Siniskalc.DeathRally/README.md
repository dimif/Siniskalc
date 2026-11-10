# Siniskalc.DeathRally

Support for the savegames of **Death Rally** (1996, developed by Remedy Entertainment, published by Apogee Software) in the Siniskalc editor.
The project holds the savegame format of the game (the cipher, the layout of the records, the load and save path), the editor (`DeathRallyEditorViewModel`, an overview with the standings and a page per driver) and the module that registers the game in the application (`DeathRallyModule`, built by `DeathRallyModuleFactory`).

## What the editor changes

- Of the player: the name, the car, its colour (picked on the paint strip of the game) and damage, the engine, tire and armor upgrades (up to what the car takes), the cash, the points, the wins and races (never more wins than races), the last prize and the total income, the mines (up to 32) and the other black-market items.
- Of a rival: the name, the car, the upgrades, the colour (one of the colours of the twenty characters) and the points.
- Of the savegame: the name of its slot, and, with the button "Drive the Adversary's car next race" on the overview, the order of the drivers and the points of the player and of the driver before them, so that the next race gives the player the Adversary's car (see the table below, "The Adversary car in a race"). One step of the history: Undo puts everything back.

The game lists only the files `DR.SG0` to `DR.SG7` (the shareware release `DR.SW0` to `DR.SW7`), so Save As refuses any other name. A savegame is recognised by its length and content, not by its name, so a copy under another name still opens (File > Open, "All files").

Death Rally is not an open-source game and has no published description of its savegames that this project used.
**Everything below was found by looking at the game and its saves, not copied from another project.**
This file says where each piece of knowledge comes from, so that a reader can tell what was measured, what was read from the program and what is still a guess.

## The format in short

A savegame is 2179 bytes (`DR.SG0` to `DR.SG7`; slot 7 is the quicksave).

- **The shareware release** writes `DR.SW0` to `DR.SW7` of 2195 bytes: the same header and 20 records, then 16 bytes of unknown use (in the one save checked, twelve `0xFF` and the number 1; the editor keeps them as they are). Its cipher has the same form with a rotation that repeats every 5 bytes and a step of `0xF3`; `DeathRallyCipher` picks it by the length of the savegame. The editor shows "Shareware" beside the game name for such a save.
- Byte 0 is a plain seed. Every other byte is rotated, offset by its position and by the seed (`DeathRallyCipher`). There is no checksum.
- The plain bytes are a 19-byte header (the seed, the position of the player's record, a constant 1, the difficulty of the career as 0 easy, 1 medium or 2 hard, a 15-byte slot name) and 20 records of 108 bytes, one per driver, in rank order. The player is one of the records (`DriverLayout`).
- A record holds the name, the damage, the engine, tire and armor upgrades, the car, the colour, the cash, the character, the points, the wins and races, the last prize, the total income, and the black-market items.

## Where the knowledge comes from

| What | Source |
|---|---|
| The cipher (the rotation by position, the step of `0xEF`, the seed) | Reading the machine code of the load routine in `dr.exe` of the Steam release (around `0x41C910`) with a disassembler, then checking that decrypting and encrypting gives every test save back byte for byte. No code of another project was used. |
| The shareware savegame (name, size, cipher, trailing 16 bytes) | `RALLY.EXE` of the shareware release holds the name `DR.SW`. The cipher constants were found by trying parameters of the same form on the `DR.SW1` that comes with the shareware release until the plain bytes held the header, 20 names and the 20 characters once each; they were **not** read from the machine code of `RALLY.EXE`. The tests use synthetic shareware saves (a full save plus the 16 bytes, re-encrypted), and the editor reads and writes that `DR.SW1` back byte for byte. |
| The size of the savegame, the header and the record size | The same routine, and the sizes of the saves. |
| The meaning of each field of a record | Test saves made for this project: one field was changed in a copy of a real save at a time, the copy was loaded in the game by the project's owner, and what the game showed was reported back (cash, points, damage, wins and races, total income, the car and its colour, the upgrades, the black-market items). Fields that showed nothing (`+52`, `+56`, `+60`) are kept as they are and listed as unknown. |
| The difficulty (header byte 3) | Three careers started by the project's owner on the three difficulties and saved at once (`new_career_easy`, `new_career_medium`, `new_career_hard`): the byte is 0, 1 and 2, and the player starts the same in all three. The words of each difficulty ("Speed makes me dizzy", "I live to ride", "Petrol in my veins") are text of `dr.exe`. |
| The colours of the cars | The disassembly: the colour of a driver (`+44`) is a place in one of two tables of 256 colours of three bytes (red, green, blue, 0 to 63 each) that the game loads from `MENU.BPA`: `copper.pal` for the player (a wheel of hues; the paint slider of the game moves along it) and `carcol.pal` for the rivals, whose number is the number of their character. `CarPaint` holds the player's table and the twenty colours of the rivals. They agree with what the game showed: 128 is the sky blue of a new game, 192 purple, 255 red. The archive is a count, 255 entries of a 13-byte name (each byte shifted by `3 * (39 - position)`) and a size, then the files one after the other. |
| The cars and the upgrade limits per car | The screens of the game, and the limits stored with each car in `dr.exe`. A value above the limit of a car loads, but the car is very slow (found by playing it). |
| The 20 characters and which one the player plays | The saves: the characters are the numbers 0 to 19, each once, so the player's character is the one missing from the rivals' names. The names are those the game shows. |
| The black market | The disassembly of the shop (it compares the mines with exactly 8 and the other items with 1) and test saves. In a race the mines, spikes and rockets are counts copied from the record: up to 32 mines seemed to work in a race, which is why `Constants.Driver.MaxMines` is 32. |
| The end-game boss "ADVERSARY" | The disassembly: the boss is built in the program, with a car the shop does not sell, and is not stored in a savegame, so the editor does not show it. |
| The Adversary car in a race | The disassembly of the race setup in `dr.exe` (around `0x433264`): when the player's points are higher than those of every other driver among the first N records of the savegame (file order, which is rank order in a normal save; N is the number of racers of the race, which is 4 in the shareware: with rivals of 100, 200, 300... points in record order, a player of 350 points got no Adversary and one of 450 did; the standings screen's own sorting plays no part), the player's race slot is overwritten with the name "ADVERSARY", car 6 and weapon values, so the player drives the boss's car. In the modded save that was found, the player is second on points (a driver in record 19 has more) and still gets the Adversary, because that record is outside the first N. Tried in the shareware with two copies of a modded save that differed only in the player's points: 50 gave a normal (very slow, over-upgraded) Vagabond named after the player, 108 (one above the best rival) gave the Adversary car and name. The car is not stored in the save. The Adversary car is painted in the player's own colour. The final face-off did not start in either, which may be a limit of the shareware. Not tried in the full game. In the full game the Adversary takes the first slot of a 1 v 1 and the player keeps their own car; in the shareware the player is in that first slot, which is why the swap lands on the player. **In the full game it works for one race** (tried): in a save of the Deliverator career with the player in record 19 with 8000 points, the driver in record 18 with 9000 points (so the menus do not see the player as first and run a normal race instead of the 1 v 1) and the other records unchanged, the first normal race gave the player the Adversary car, and the next race the Deliverator again. With the player in record 3 and the same points, the driver who starts first (the racer with the highest record number, as the grid is the standings reversed) became the Adversary instead and the player kept their car. After a race the records are sorted by points again, which ends the effect. **Writing car 6 into the car field does not work:** the shareware hangs after "game loaded", so the editor keeps cars 0 to 5. The button of the overview does what worked: the player's record moves to the end of the list (whole records move, so the bytes the editor does not know go with their driver), the player gets more points than the drivers before the last two (or keeps the points they have when those do the job), and the driver before the player gets more than the player, so the menus do not start the 1 v 1. Tried in the full game with the same arrangement made by hand; the button itself has not been tried in the game. |

## Credits

- **Dimitri Fadda**, the owner of the repository, played the game and made and loaded every test save. The findings above that say "the game showed" are his observations. His career saves are in `TestData/DeathRally`; they hold only player names he chose.
- Remedy Entertainment and Apogee Software made the game. This project contains none of its files: the editor reads and writes the savegames of a copy the user owns.
- The disassembly was done with the Python libraries **Capstone** and **pefile**, which are not part of this repository.

## Searched, not used

A web search for Death Rally savegame documentation returned the pages below. They were **not opened or read**, and nothing in this project is based on them; they are listed so nobody has to find them again, and so nobody takes them for sources.

- Shikadi Modding Wiki: [Death Rally](https://moddingwiki.shikadi.net/wiki/Death_Rally) and [Death Rally CMF Format](https://moddingwiki.shikadi.net/wiki/Death_Rally_CMF_Format) (the second is about the music files)
- Classic DOS Games forum: [Death Rally modding](https://www.classicdosgames.com/forum/viewtopic.php?p=8744)
- [thandor.net, article 8](https://thandor.net/article/8) and [article 12](https://thandor.net/article/12)
- [dosdays.co.uk, Death Rally](https://dosdays.co.uk/topics/Games/game_drally.php)

If one of them turns out to describe the savegame, compare it with this project's findings and add it to the table above, saying what it confirmed or corrected.

## What is verified and what is not

- Verified by the tests: the cipher round trip, reading and writing every field of the saves in `TestData/DeathRally`, that an unedited save is written back byte for byte, and that editing one field changes only that field's bytes in the file.
- Verified in the game (by the owner, with test saves): the fields listed in the table above as found by test saves.
- Not verified: what the game does with a difficulty the editor changed in a running career. The byte is what a new career writes; a save with an edited difficulty has not been loaded in the game.
- Verified by the tests: the pages show the values of the saves (`PageRenderingTests`), and an edit on a page changes only its field in the bytes to save.
- Read from the game's files and compared with three colours the owner saw in the game, not checked colour by colour: the two colour tables. A rival's colour above 19 is in no table the editor holds and shows grey.
- **Not tried in the game:** a savegame of the shareware release written by the editor (only read and written back byte for byte against the file the shareware release came with), a save written by the editor's pages (the test saves were made by patching bytes), editing the rivals' records (their car, upgrades, colour and points), the spikes, rocket and sabotage counts other than the values the game writes.
