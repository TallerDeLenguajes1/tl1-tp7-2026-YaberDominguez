using Empleados_;
Empleados[] arreglo_empleados = new Empleados[3];

arreglo_empleados[0] = new Empleados();
arreglo_empleados[0].Apellido = "Dominguez";
arreglo_empleados[0].Nombre = "Yaber";
arreglo_empleados[0].Fecha_nacimiento = DateTime.Parse("12/07/2003");
arreglo_empleados[0].Estado_civil = 's';
arreglo_empleados[0].Fecha_ingreso = DateTime.Parse("5/4/2014");
arreglo_empleados[0].Sueldo_basico = 500000;
arreglo_empleados[0].Cargos = Cargo.Ingeniero;

arreglo_empleados[1] = new Empleados();

arreglo_empleados[1].Apellido = "Sarmiento";
arreglo_empleados[1].Nombre = "Ana";
arreglo_empleados[1].Fecha_nacimiento = DateTime.Parse("12/07/2003");
arreglo_empleados[1].Estado_civil = 'c';
arreglo_empleados[1].Fecha_ingreso = DateTime.Parse("5/4/2014");
arreglo_empleados[1].Sueldo_basico = 4546458;
arreglo_empleados[1].Cargos = Cargo.Administrativo;
arreglo_empleados[2] = new Empleados();
arreglo_empleados[2].Apellido = "Colalillo";
arreglo_empleados[2].Nombre = "Lourdes";
arreglo_empleados[2].Fecha_nacimiento = DateTime.Parse("8/04/1990");
arreglo_empleados[2].Estado_civil = 'v';
arreglo_empleados[2].Fecha_ingreso = DateTime.Parse("9/4/2009");
arreglo_empleados[2].Sueldo_basico = 5484000;
arreglo_empleados[2].Cargos = Cargo.Auxiliar;


double total_de_sueldos = arreglo_empleados[0].Calcular_salario() + arreglo_empleados[1].Calcular_salario() + arreglo_empleados[2].Calcular_salario();

Console.WriteLine($"Gastos en sueldo: ${total_de_sueldos}");
int menor_tiempo;
int posicion = 0;
int contador = 0;
menor_tiempo = arreglo_empleados[0].jubilacion();
foreach (var i in arreglo_empleados)
{
    if (menor_tiempo > i.jubilacion())
    {
        menor_tiempo = i.jubilacion();
        posicion = contador;
    }
    contador++;
}
Console.WriteLine("Cual es el proximo a recibirse: ");
Console.WriteLine($"Nombre y apellido del empleado: {arreglo_empleados[posicion].Nombre} {arreglo_empleados[posicion].Apellido}");
Console.WriteLine($"Cargo del empleado: {arreglo_empleados[posicion].Cargos}");
Console.WriteLine($"Fecha de nacimiento: {arreglo_empleados[posicion].Fecha_nacimiento}");
Console.WriteLine($"Fecha de ingreso en la empresa: {arreglo_empleados[posicion].Fecha_ingreso}");
Console.WriteLine($"Sueldo basico: ${arreglo_empleados[posicion].Sueldo_basico}");
Console.WriteLine($"Sueldo total: ${arreglo_empleados[posicion].Calcular_salario()}");
Console.WriteLine($"Antiguedad en la empresa: {arreglo_empleados[posicion].Antiguedad()} años");
Console.WriteLine($"Cuantos años le falta para jubilarse: {arreglo_empleados[posicion].jubilacion()} años");