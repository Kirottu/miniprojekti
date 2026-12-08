using System.Text;
using BibSharp;
using BibSharp.Utilities;

public class SidebarActions
{
    public event Func<Task>? ExportRequested;

    public async Task RequestExport()
    {
        if (ExportRequested != null)
        {
            await ExportRequested.Invoke();
        }
    }

    public async Task<BibEntry?> RequestDOIImport(string doiLink)
    {
        if (String.IsNullOrWhiteSpace(doiLink))
        {
            return null;
        }
        BibEntry? entry = await BibEntry.FromDoiAsync(doiLink);
        if (entry == null)
        {
            return null;
        }
        Console.WriteLine("Volume: " + entry.Volume);
        Console.WriteLine(entry.ToBibTeX());

        return entry;
    }
}
