using EspacioCalculadora;
int opcion = 0;
string aux;
double numero;
Calculadora calculadora = new Calculadora();
do
{
    Console.WriteLine("Ingrese la operacion que quiera realizar:");
    Console.WriteLine("1)Sumar");
    Console.WriteLine("2)Restar");
    Console.WriteLine("3)Multiplicar");
    Console.WriteLine("4)Dividir");
    Console.WriteLine("5)Resetear");
    Console.WriteLine("6)Salir");
    aux = Console.ReadLine();
    if (int.TryParse(aux, out opcion))
    {
        if (opcion != 5 && opcion != 6)
        {

            Console.WriteLine($"Valor actuaL: {calculadora.Resultado}");
        }
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Ingrese un numero para sumar al valor actual:");
                aux = Console.ReadLine();
                if (double.TryParse(aux, out numero))
                {
                    calculadora.Sumar(numero);
                }
                else
                {
                    Console.WriteLine("Error!!Ingrese un valor valido.");
                }
                break;
            case 2:
                Console.WriteLine("Ingrese un numero para restar al valor actual:");
                aux = Console.ReadLine();
                if (double.TryParse(aux, out numero))
                {
                    calculadora.Restar(numero);
                }
                else
                {
                    Console.WriteLine("Error!!Ingrese un valor valido.");
                }
                break;
            case 3:
                Console.WriteLine("Ingrese un numero para multiplicar al valor actual:");
                aux = Console.ReadLine();
                if (double.TryParse(aux, out numero))
                {
                    calculadora.Multiplicar(numero);
                }
                else
                {
                    Console.WriteLine("Error!!Ingrese un valor valido.");
                }
                break;
            case 4:
                Console.WriteLine("Ingrese un numero para dividir al valor actual:");
                aux = Console.ReadLine();
                if (double.TryParse(aux, out numero))
                {
                    calculadora.Dividir(numero);
                }
                else
                {
                    Console.WriteLine("Error!!Ingrese un valor valido.");
                }
                break;
            case 5:
                calculadora.Limpiar();
                break;
            case 6:
                Console.WriteLine("Tareas finalizadas!! :)");
                break;
            default:
                Console.WriteLine("Error!!Ingrese un valor valido.");
                break;
        }
        if (opcion != 6)
        {
            Console.WriteLine($"Resultado de la operacion realizada: {calculadora.Resultado}");
        }
    }
    else
    {
        Console.WriteLine("Error!!Ingrese un valor valido.");
    }
} while (opcion != 6);