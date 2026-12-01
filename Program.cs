// ============================================
// MODULO 04 - POLIMORFISMO
// ============================================


// ============================================
// 41 - EJEMPLO 01
// Sobrescribir un metodo
// ============================================

{
    Polimorfismo.Ejemplo01.Figura f =
        new Polimorfismo.Ejemplo01.Cuadrado(3);

    Console.WriteLine(f.Area());
}


// ============================================
// 42 - EJEMPLO 02
// Ocultar frente a sobrescribir
// ============================================

// {
//     Polimorfismo.Ejemplo02.A x =
//         new Polimorfismo.Ejemplo02.B();

//     Polimorfismo.Ejemplo02.A y =
//         new Polimorfismo.Ejemplo02.C();

//     Console.WriteLine(x.Quien());
//     Console.WriteLine(y.Quien());
// }


// ============================================
// 43 - EJEMPLO 03
// Decidir por el tipo real
// ============================================

// {
//     Console.WriteLine(
//         Polimorfismo.Ejemplo03.Descripcion.Describir(42));

//     Console.WriteLine(
//         Polimorfismo.Ejemplo03.Descripcion.Describir("hola"));

//     Console.WriteLine(
//         Polimorfismo.Ejemplo03.Descripcion.Describir(null));

//     Console.WriteLine(
//         Polimorfismo.Ejemplo03.Descripcion.Describir(3.5));
// }


// ============================================
// 44 - PRACTICA GUIADA
// Figuras que se calculan solas
// ============================================

// {
//     List<Polimorfismo.Practica.Figura> figuras =
//     [
//         new Polimorfismo.Practica.Figura(),
//         new Polimorfismo.Practica.Rectangulo(2, 3),
//         new Polimorfismo.Practica.Triangulo(4, 5)
//     ];

//     foreach (var f in figuras)
//     {
//         Console.WriteLine($"{f.Nombre()}: {f.Area()}");
//     }
// }


// ============================================
// 45 - RETO 01
// Switch por patrones
// ============================================

// {
//     Console.WriteLine(
//         Polimorfismo.Reto01.Clasificador.Describir(42));

//     Console.WriteLine(
//         Polimorfismo.Reto01.Clasificador.Describir("hola"));

//     Console.WriteLine(
//         Polimorfismo.Reto01.Clasificador.Describir(null));

//     Console.WriteLine(
//         Polimorfismo.Reto01.Clasificador.Describir(3.5));
// }


// ============================================
// 46 - RETO 02
// Sobrescribir ToString
// ============================================

// {
//     Console.WriteLine(
//         new Polimorfismo.Reto02.Producto("Café", 4500));
// }