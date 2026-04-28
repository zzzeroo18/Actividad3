/*
EJERCICIOS
1. Declarar variables para nombre, edad, altura y ciudad.
2. Usar var para declarar 3 variables y verificar el tipo con GetType().
3. Declarar una variable bool esMayorDeEdad y asignarla.
4. Declarar una variable char con tu inicial.
5. Imprimir todas las variables con Console.WriteLine.
6. Usar interpolacion de cadena $"" para armar una frase.
7. Intentar asignar un string a un int y ver el error del compilador.
8. Declarar una variable sin asignar e intentar usarla (ver error).
*/

using System;
using System.Reflection;
class Program{
    static void Main(string[]args){
string nombre="Ciro";
int edad= 18;
double altura= 1.78;
string ciudad= "Buenos Aires";


var Minombre="Ciro";
var Edad=18;
var Hijos=2;

Minombre.GetType();
Edad.GetType();
Hijos.GetType();


bool esMayorDeEdad=true;


char Inicial='C';


Console.WriteLine(nombre);
Console.WriteLine(edad);
Console.WriteLine(altura);
Console.WriteLine(ciudad);
Console.WriteLine(Minombre);
Console.WriteLine(Edad);
Console.WriteLine(Hijos);
Console.WriteLine(esMayorDeEdad);
Console.WriteLine(Inicial);


Console.WriteLine("Me llamo: " + nombre + " tengo " + edad + " años.");


Console.ReadKey();
/*
int enterito= "toda";
*/

/*
var variable= ;
Console.WriteLine(variable);
*/

}
}
