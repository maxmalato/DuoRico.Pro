namespace DuoRico.Pro.Services;

/// <summary>
/// Estado do olho "master" (mostrar/ocultar todos os valores em R$).
/// Scoped: no Blazor Server vive no circuito, então se mantém ao trocar de período e de página
/// e volta a oculto a cada F5 ou login (circuito novo). A pré-renderização usa uma instância
/// própria, sempre oculta, então o HTML inicial já sai com os valores mascarados.
/// </summary>
public sealed class MoneyVisibilityService
{
    /// <summary>true = "mostrar todos"; as páginas iniciam as áreas com este valor.</summary>
    public bool ShowAll { get; set; }
}
