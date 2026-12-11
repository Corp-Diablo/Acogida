using Microsoft.AspNetCore.Components;

namespace Acogida.Services;

public abstract class PaginaTraducible : ComponentBase, IDisposable
{
    protected override void OnInitialized()
    {
        Traducciones.OnIdiomaCambiado += Refrescar;
    }

    private void Refrescar()
    {
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        Traducciones.OnIdiomaCambiado -= Refrescar;
    }
}