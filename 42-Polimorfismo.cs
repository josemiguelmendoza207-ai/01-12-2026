namespace Polimorfismo.Ejemplo02;

class A
{
    public virtual string Quien() => "A";
}

class B : A
{
    public override string Quien() => "B";
}

class C : A
{
    public new string Quien() => "C";
}