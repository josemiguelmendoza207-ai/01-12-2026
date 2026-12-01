namespace Polimorfismo.Ejemplo01;

class Figura
{
    public virtual double Area() => 0;
}

class Cuadrado(double lado) : Figura
{
    public override double Area() => lado * lado;
}