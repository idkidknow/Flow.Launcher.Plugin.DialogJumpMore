using System.Collections.Generic;

namespace Flow.Launcher.Plugin.DialogJumpMore.FileManager;

internal interface IFileManager
{
    IEnumerable<Entry> GetEntries();
}
