namespace Polimorfismo.Ejemplo03;

static class Descripcion
{
    public static string Describir(object? o) => o switch
    {
        int n    => $"entero {n}",
        string s => $"texto {s}",
        null     => "nada",
        _        => "otro"
    };
}