# Future work

Open items that might or might not be worked on, for the editor and for Death Rally.
The open work on the Heroes of Might and Magic games is in [homm2_3/FUTURE_WORK_HOMM.md](homm2_3/FUTURE_WORK_HOMM.md).

## Editor features

Large pieces of work that would benefit every supported game, current and future.

1. **Cross platform support.** The core logic is platform-agnostic; the WPF UI could be replaced with Avalonia or MAUI. The view models in `Siniskalc.Wpf` and `Siniskalc.Heroes.Wpf` use little of WPF (`ICommand`, `INotifyPropertyChanged`); moving them to `net8.0` projects would leave only the views to rewrite.
2. **Validation of pending changes.** Add a list of game rules that checks the pending changes and flags problematic ones, such as a resource set at its limit in Heroes of Might and Magic.
3. **Warning before saving a risky edit.** Building on item 2: when a save contains potentially game-breaking data, ask the user to confirm before saving.
4. **Accessibility.** Make the whole app usable with the keyboard and a screen reader.
5. **Localization.** Extract all text into resources that can be replaced, to support other languages.

## Architecture and code

- **Use async I/O.** Most of the I/O is synchronous. Test with large files and slow read speeds. If blocking is significant, move the operation off the UI thread with a busy state and overlapping-command protection, and apply UI changes on the UI thread.

## Death Rally

What is known and what is not is in [Siniskalc.DeathRally/README.md](../Siniskalc.DeathRally/README.md).

- **Unknown bytes of a driver's record** (`+52`, `+56`, `+60`): changing them showed nothing in the game. The editor keeps them as they are.
- **The 16 trailing bytes of a shareware savegame:** their use is unknown, and only one save was checked.
- **The Adversary button:** the arrangement it makes was tried by hand in the full game and the shareware, but the button itself has not been tried in the game.
- **The final face-off against the Adversary** did not start in the shareware; whether that is a limit of the shareware is not known.
