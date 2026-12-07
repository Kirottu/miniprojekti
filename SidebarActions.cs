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
}
