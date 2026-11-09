# Siniskalc.DeathRally

Support for the savegames of **Death Rally** (1996, developed by Remedy Entertainment, published by Apogee Software) in the Siniskalc editor.
The project holds the savegame format of the game: the cipher, the layout of the records, and the load and save path.
The editor pages and the registration of the game in the application are not written yet.

Death Rally is not an open-source game and has no published description of its savegames that this project used.
**Everything below was found by looking at the game and its saves, not copied from another project.**
This file says where each piece of knowledge comes from, so that a reader can tell what was measured, what was read from the program and what is still a guess.

## The format in short

A savegame is 2179 bytes (`DR.SG0` to `DR.SG7`; slot 7 is the quicksave).

- Byte 0 is a plain seed. Every other byte is rotated, offset by its position and by the seed (`DeathRallyCipher`). There is no checksum.
- The plain bytes are a 19-byte header (the seed, the position of the player's record, a constant 1, one byte of unknown use, a 15-byte slot name) and 20 records of 108 bytes, one per driver, in rank order. The player is one of the records (`DriverLayout`).
- A record holds the name, the damage, the engine, tire and armor upgrades, the car, the colour, the cash, the character, the points, the wins and races, the last prize, the total income, and the black-market items.

## Where the knowledge comes from

| What | Source |
|---|---|
| The cipher (the rotation by position, the step of `0xEF`, the seed) | Reading the machine code of the load routine in `dr.exe` of the Steam release (around `0x41C910`) with a disassembler, then checking that decrypting and encrypting gives every test save back byte for byte. No code of another project was used. |
| The size of the savegame, the header and the record size | The same routine, and the sizes of the saves. |
| The meaning of each field of a record | Test saves made for this project: one field was changed in a copy of a real save at a time, the copy was loaded in the game by the project's owner, and what the game showed was reported back (cash, points, damage, wins and races, total income, the car and its colour, the upgrades, the black-market items). Fields that showed nothing (`+52`, `+56`, `+60`, header byte 3) are kept as they are and listed as unknown. |
| The cars and the upgrade limits per car | The screens of the game, and the limits stored with each car in `dr.exe`. A value above the limit of a car loads, but the car is very slow (found by playing it). |
| The 20 characters and which one the player plays | The saves: the characters are the numbers 0 to 19, each once, so the player's character is the one missing from the rivals' names. The names are those the game shows. |
| The black market | The disassembly of the shop (it compares the mines with exactly 8 and the other items with 1) and test saves. In a race the mines, spikes and rockets are counts copied from the record: 32 mines work, 99 crash the game when a mine is dropped, and the values between have not been tried (`Constants.Driver.MaxMines` is 32 for that reason). |
| The end-game boss "ADVERSARY" | The disassembly: the boss is built in the program, with a car the shop does not sell, and is not stored in a savegame, so the editor does not show it. |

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

- Verified by the tests: the cipher round trip, reading and writing every field of the four saves in `TestData/DeathRally`, that an unedited save is written back byte for byte, and that editing one field changes only that field's bytes in the file.
- Verified in the game (by the owner, with test saves): the fields listed in the table above as found by test saves.
- **Not tried in the game:** editing the rivals' records (their car, upgrades, colour and points), the spikes, rocket and sabotage counts other than the values the game writes, and the mine counts from 33 to 98.
