namespace DotNet10Presentation.Services;

public class PlaygroundModalService
{
    public event Action<string>? OnOpenModal;
    public event Action? OnCloseModal;

    public void OpenModal(string code)
    {
        OnOpenModal?.Invoke(code);
    }

    public void CloseModal()
    {
        OnCloseModal?.Invoke();
    }
}
