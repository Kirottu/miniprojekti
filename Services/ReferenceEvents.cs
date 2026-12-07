public class ReferenceEvents
{
    public event Func<Task>? OnReferencesChanged;

    public async Task NotifyChangedAsync()
    {
        if (OnReferencesChanged is not null)
        {
            await OnReferencesChanged.Invoke();
        }
    }
}
