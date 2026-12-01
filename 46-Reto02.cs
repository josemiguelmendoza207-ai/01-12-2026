namespace Polimorfismo.Reto02;

class Producto(string nombre, decimal precio)
{
    public override string ToString()
    {
        return $"{nombre} - {precio}";
    }
}