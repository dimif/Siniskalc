# Future Work

A list of open items that might or might not be worked on. This is for the generic editor.

# Improvements

## Editor features
Large pieces of work that would benefit all supported games, current and future.

1. **Cross platform support.** The core logic is platform-agnostic; the WPF UI could be replaced with Avalonia or MAUI. The view models in `Siniskalc.Wpf` and `Siniskalc.Heroes.Wpf` use little of WPF (`ICommand`, `INotifyPropertyChanged`); moving them to `net8.0` projects would leave only the views to rewrite.
2. **Validation of pending changes.** Add a list of game rules that checks the pending changes and flags problematic ones, such as resources set at the limit in homm.
3. **Warning before saving a risky edit.** Building on item 2: when a save contains potentially game-breaking data, ask the user to confirm before saving.
4. **Accessibility** Ensure the app can be entirely navigated via keyboard and read by readers.
5. **Localization.** Extract all text into resources that can be replaced, to support other languages.

## Architecture and code

- **Use Async I/O** Currently most of the I/O is synchronous. Test with large files and slow read speeds. If blocking is significant, move the operation off the UI thread with a busy state and overlapping-command protection; apply UI changes on the UI thread. Consider using async in I/O operations.
