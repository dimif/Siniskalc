# Death Rally (1996) savegames

Savegames of Apogee's Death Rally, read by `Siniskalc.DeathRally.Tests` and, for one save that the whole application opens, by `Siniskalc.Tests` (the HoMM tests do not link this folder).
The game names its slots `DR.SG0` to `DR.SG7`; the slot number says nothing about the content (slot 7 is the quicksave), so **every test save here has the extension `.SG0`** and is named after what it holds.
Each save is 2179 bytes (the shareware release writes 2195, see `Siniskalc.DeathRally/README.md`; the tests make those from these saves), encrypted with the cipher of `DeathRallyCipher`; the tests read the files as the game wrote them.

| Folder | What it holds |
|---|---|
| `Careers` | Saves of one career each, as the game wrote them |
