namespace Empleados_;

public enum Cargo
{
    Auxiliar,
    Administrativo,
    Ingeniero,
    Especialista,
    Investigador
}
public class Empleados
{
    private string nombre;
    private string apellido;
    private DateTime fecha_nacimiento;
    private char estado_civil;
    private DateTime fecha_ingreso;
    private double sueldo_basico;
    private Cargo cargos;

    public string Nombre { get => nombre; set => nombre = value; }
    public string Apellido { get => apellido; set => apellido = value; }
    public DateTime Fecha_nacimiento { get => fecha_nacimiento; set => fecha_nacimiento = value; }
    public char Estado_civil { get => estado_civil; set => estado_civil = value; }
    public DateTime Fecha_ingreso { get => fecha_ingreso; set => fecha_ingreso = value; }
    public double Sueldo_basico { get => sueldo_basico; set => sueldo_basico = value; }
    public Cargo Cargos { get => cargos; set => cargos = value; }

    public int Antiguedad()
    {
        int antiguedad = DateTime.Today.Year - Fecha_ingreso.Year;
        if (DateTime.Today.Month < Fecha_ingreso.Month || (DateTime.Today.Month < Fecha_ingreso.Month && DateTime.Today.Day < Fecha_ingreso.Day))
        {
            antiguedad--;
        }
        return antiguedad;
    }
    public int Edad()
    {
        int edad = DateTime.Today.Year - Fecha_nacimiento.Year;
        if (DateTime.Today.Month < Fecha_nacimiento.Month || (DateTime.Today.Month < Fecha_nacimiento.Month && DateTime.Today.Day < Fecha_nacimiento.Day))
        {
            edad--;
        }
        return edad;
    }
    public int jubilacion()
    {
        int años_restantes = 65 - Edad();
        return años_restantes;
    }

    public double Calcular_salario()
    {
        double adicional_antiguedad;
        if (Antiguedad() < 20)
        {
            adicional_antiguedad = (sueldo_basico / 100) * Antiguedad();
        }
        else
        {
            adicional_antiguedad = (sueldo_basico/100) * 25;
        }
        double adicional_cargo;
        if (Cargos == Cargo.Especialista || Cargos == Cargo.Ingeniero)
        {
            adicional_cargo = sueldo_basico/2;
        }
        else
        {
            adicional_cargo = 0;
        }
        double adicional_estado_civil;
        if(estado_civil == 'c')
        {
            adicional_estado_civil = 150000;
        }
        else
        {
            adicional_estado_civil = 0;
        }
        double adicionales = adicional_antiguedad + adicional_cargo + adicional_estado_civil;
        double salario = sueldo_basico + adicionales;

        return salario;
    }
}