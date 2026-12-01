namespace Polimorfismo.Reto01;

static class Clasificador
{
    public static string Describir(object? o) => o switch
    {
        int n    => $"entero {n}",
        string s => $"texto {s}",
        null     => "nada",
        _        => "otro"
    };
}