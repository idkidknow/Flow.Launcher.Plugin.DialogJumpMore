#pragma warning disable 1591
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Flow.Launcher.Plugin.DialogJumpMore.FileManager;
using JetBrains.Annotations;

namespace Flow.Launcher.Plugin.DialogJumpMore;

[UsedImplicitly]
public class DialogJumpMore : IPlugin, IDialogJump
{
    private PluginInitContext? _context;

    public List<Result> Query(Query query)
    {
        return [];
    }

    public void Init(PluginInitContext context)
    {
        _context = context;
    }

    public List<DialogJumpResult> QueryDialogJump(Query query)
    {
        if (_context is null) throw new UnreachableException(); // Guaranteed by the caller

        List<IFileManager> fileManagers = [
            new Explorer(),
            new DirectoryOpus(),
            new XYplorer(),
            new OneCommander(),
        ];

        var entries = fileManagers
            .SelectMany(manager => manager.GetEntries())
            .Where(e =>
                query.Search.Trim() == "" ||
                _context.API.FuzzySearch(query.Search, e.Name).Success ||
                _context.API.FuzzySearch(query.Search, e.Path).Success
            );

        if (query.Search.Trim() != "")
        {
            string literalPath = query.Search;
            entries = entries.Append(new Entry(literalPath, literalPath));
        }

        return entries.Select((entry, i) =>
        {
            (string name, string path) = entry;
            return new DialogJumpResult
            {
                Title = name,
                SubTitle = path,
                DialogJumpPath = path,
                IcoPath = "icon.png",
                ContextData = path,
                Score = int.MaxValue - i,
                AddSelectedCount = false,
            };
        }).ToList();
    }
}
