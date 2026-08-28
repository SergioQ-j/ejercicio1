Console.WriteLine("EJERCICIO_1");                                    //Numero de la practica
Console.WriteLine("CÁLCULO DEL PROMEDIO DE TRES CALIFICACIONES");    //Nombre del ejercicio
Console.WriteLine();                                                 //Instruccion para dejar un espacio en blanco en la consola

Console.Write("Ingrese la primera calificación: ");                //aqui es para  ingresar la primera calificacion
double calificacion1 = Convert.ToDouble(Console.ReadLine());       // Aui para escribir el promedio de las calificaciones

Console.Write("Ingrese la segunda calificación: ");
double calificacion2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese la tercera calificación: ");
double calificacion3 = Convert.ToDouble(Console.ReadLine());
// sw ponw wnrew parentesis que se va mostrar en la consola
double promedio = (calificacion1 + calificacion2 + calificacion3) / 3.0; // formula para calcular el promedio de las calificaciones

Console.WriteLine();
Console.WriteLine($"El promedio de las tres calificaciones es: {promedio:F2}"); //concatenacion de la variable promedio con el texto que se mostrara en la consola, y el :F2 es para que solo muestre 2 decimales