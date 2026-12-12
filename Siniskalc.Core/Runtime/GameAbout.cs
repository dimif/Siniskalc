namespace Siniskalc.Core.Runtime
{
    using System.Collections.Generic;

    /// <summary>
    /// What a game says about itself in the About window of the application: the legal notices that belong to the game (whose
    /// trademark it is, that the project is not affiliated with its owner).
    /// </summary>
    /// <param name="Notices">The notices of the game, one paragraph per entry.</param>
    public sealed record GameAbout(IReadOnlyList<string> Notices);
}
