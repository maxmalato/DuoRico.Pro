using System.Globalization;

namespace DuoRico.Pro.Helpers;

public static class MoneyFormat
{
    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");

    // Tamanho fixo: não revela a ordem de grandeza nem o sinal do valor oculto
    public const string Mask = "R$ ••••••";

    // Oculto, o valor nem chega ao HTML: a troca pela máscara é feita no servidor
    public static string Format(decimal value, bool visible) =>
        visible ? value.ToString("C", Culture) : Mask;
}
