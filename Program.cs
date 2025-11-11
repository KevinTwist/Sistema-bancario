using System;
internal class Program
{
    static List<Cuenta> cuentas = new List<Cuenta>();
    static void Main()
    {
        int Opcion;
        do
        {
            Console.WriteLine("Sistema Cuentas Bancarias");
            Console.WriteLine("[1] Registrar nueva cuenta: ");
            Console.WriteLine("[2] Modificar cuenta existente: ");
            Console.WriteLine("[3] Eliminar cuenta: ");
            Console.WriteLine("[4] Realizar depósitos: ");
            Console.WriteLine("[5] Realizar extración: ");
            Console.WriteLine("[6] Aplicar actualización (interés o saldo): ");
            Console.WriteLine("[7] Listar todas las cuentas: ");
            Console.WriteLine("[8] Salir... ");
            Console.WriteLine("Seleccione una opción:");
            if (!int.TryParse(Console.ReadLine(), out Opcion))
            {
                Console.WriteLine("Opción invalida. Intente nuevamente");
                continue;
            }
            switch (Opcion)
            {
                case 1: RegistrarCuenta(cuentas); break;
                case 2: ModificarCuenta(cuentas); break;
                case 3: EliminarCuenta(cuentas); break;
                case 4: RealizarDepositos(cuentas); break;
                case 5: RealizarExtraccion(cuentas); break;
                case 6: AplicarActualizacion(cuentas); break;
                case 7: ListarCuentas(cuentas); break;
                case 8: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción no válida. Intente nuevamente."); break;
            }
        } while (Opcion != 8);
    }
    static void RegistrarCuenta(List<Cuenta> cuentas)
    {
        Console.WriteLine("Ingrese nueva cuenta");
        Console.WriteLine("Tipo cuenta: [1] Caja ahorro || [2] Cuenta corriente.");
        if (!int.TryParse(Console.ReadLine(), out int Tipo) || (Tipo < 1 || Tipo > 2))
        {
            Console.WriteLine("Opción inválida. Ingrese [1] o [2].");
            return;
        }
        Console.WriteLine("Ingrese número de cuenta: ");
        if (!int.TryParse(Console.ReadLine(), out int numeroCuenta))
        {
            Console.WriteLine("Número de cuenta no agregado. Intente nuevamente.");
            return;
        }
        if (cuentas.Exists(personas => personas.NumeroCuenta == numeroCuenta))
        {
            Console.WriteLine("Ya existe esa cuenta con ese número de cuenta. Intente con otro.");
            return;
        }
        
        Console.WriteLine("Ingrese nuevo titular: ");
        string titular = Console.ReadLine();
        Console.WriteLine("Ingrese nuevo saldo: ");
        if (!double.TryParse(Console.ReadLine(), out double saldo))
        {
            Console.WriteLine("No se realizó el nuevo saldo. Intente nuevamente.");
            return;
        }
        
        Cuenta nuevaCuenta = null;
        if (Tipo == 1)
        {
            Console.WriteLine("Tasa de intéres (%): ");
            if (!double.TryParse(Console.ReadLine(), out double interes))
            {
                Console.WriteLine("Valor de interés inválid+o.");
                return;
            }
            Console.WriteLine("Dato intéres, añadido exitosamente.");

            nuevaCuenta = new CajaAhorro(numeroCuenta, titular, saldo, interes);
        }
        else
        {
            Console.WriteLine("Limite descubierto: ");
            if (!double.TryParse(Console.ReadLine(), out double limiteDescubierto))
            {
                Console.WriteLine("Dato inválido.");
                return;
            }
            nuevaCuenta = new CuentaCorriente(numeroCuenta, titular, saldo, limiteDescubierto);
        }
        
        cuentas.Add(nuevaCuenta);
        Console.WriteLine("Nueva cuenta registrada correctamente.");
    }
    static void ModificarCuenta(List<Cuenta> cuentas)
    {
        Console.WriteLine("Ingrese número de cuenta por modificar: ");
        if (!int.TryParse(Console.ReadLine(), out int numeroCuenta))
        {
            Console.WriteLine("Dato inválido. Intente nuevamente.");
            return;
        }

        Cuenta encontrada = cuentas.Find(cuentas => cuentas.NumeroCuenta == numeroCuenta);

        if (encontrada != null)
        {
            Console.WriteLine("No existe ninguna cuenta con ese número");
            return;
        }
        encontrada.Modificar();
        Console.WriteLine("Cuenta modificada correctamente.");
    }
    static void EliminarCuenta(List<Cuenta> cuentas)
    {
        if (cuentas.Count == 0)
        {
            Console.WriteLine("No hay cuentas registradas.");
            return;
        }
        Console.WriteLine("Ingrese número de cuenta por eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int numeroCuenta))
        {
            Console.WriteLine("Dato inválido. Intente nuevamente.");
            return;
        }

        Cuenta encontrada = cuentas.Find(cuentas => cuentas.NumeroCuenta == numeroCuenta);

        if (encontrada != null)
        {
            Console.WriteLine("No existe ninguna cuenta con ese número.");
            return;
        }
        Console.WriteLine($"¿Seguro que desea eliminar la cuenta {numeroCuenta}? [si o no]");
        string confirmacion = Console.ReadLine().ToLower();
        if (confirmacion == "si")
        {
            cuentas.Remove(encontrada);
            Console.WriteLine("Cuenta eliminada correctamente.");
        }
        else
        {
            Console.WriteLine("Operación cancelada.");
        }
    }
    static void RealizarDepositos(List<Cuenta> cuentas)
    {
        Console.WriteLine("\nIngrese el número de cuenta: ");
        if (!int.TryParse(Console.ReadLine(), out int numeroCuenta))
        {
            Console.WriteLine("Dato inválido. Intente nuevamente.");
            return;
        }

        Cuenta encontrada = cuentas.Find(cuentas => cuentas.NumeroCuenta == numeroCuenta);

        if (encontrada == null)
        {
            Console.WriteLine("No existe ninguna cuenta con ese número.");
            return;
        }
            Console.WriteLine("Ingrese el monto a depositar: ");
            if (double.TryParse(Console.ReadLine(), out double monto))
            {
                encontrada.Depositar(monto);
                Console.WriteLine($"Deposito realizado correctamente. Nuevo saldo: {encontrada.Saldo}");
            }
            else
            {
                Console.WriteLine("Monto inválido.");
            }
    }
    static void RealizarExtraccion(List<Cuenta> cuentas)
    {
        Console.WriteLine("\nIngrese el número de cuentas: ");
        if (!int.TryParse(Console.ReadLine(), out int numeroCuenta))
        {
            Console.WriteLine("Número inválido. Intente nuevamente.");
            return;
        }Console.WriteLine("Número de cuenta encontrada.");

        Cuenta encontrada = cuentas.Find(cuentas => cuentas.NumeroCuenta == numeroCuenta);

        if (encontrada == null)
        {
            Console.WriteLine("No existe ninguna cuenta con ese número.");
        }
            Console.WriteLine("Monto a extraer: ");
        if (double.TryParse(Console.ReadLine(), out double monto))
        {
            encontrada.Extraer(monto);
        }
        else
        {
            Console.WriteLine("Monto inválido.");
        }
            
    }
    static void AplicarActualizacion(List<Cuenta> cuentas)
    {   
        int aplicadas = 0;
        foreach (Cuenta cuenta in cuentas)
        {
            if (cuenta is Actualizable actualizable)
            {
                actualizable.AplicarActualizacion();
                aplicadas++;
            }
            else
            {
                Console.WriteLine($"Cuenta {cuenta.NumeroCuenta} no aplica actualización.");
            }
        }Console.WriteLine($"\nActualización finalizada. Cuentas actualizadas: {aplicadas}/{cuentas.Count}");
    }
    static void ListarCuentas(List<Cuenta> cuentas)
    {
        if (cuentas.Count == 0)
        {
            Console.WriteLine("No hay cuentas registradas.");
            return;
        }
        Console.WriteLine("LISTADO DE CUENTAS.");
        foreach (Cuenta cuenta in cuentas)
        {
            Console.WriteLine(cuenta.MostrarInfromacion());
        }
    }
}
public interface Actualizable
{
    double AplicarActualizacion();
}

class Cuenta
{
    protected int numeroCuenta;
    protected string titular;
    protected double saldo;
    public int NumeroCuenta { get => numeroCuenta; set => numeroCuenta = value; }
    public string Titular { get => titular; set => titular = value; }
    public double Saldo { get => saldo; set => saldo = value; }
    public Cuenta() { }
    public Cuenta(int numeroCuenta, string titular, double saldo)
    {
        this.numeroCuenta = numeroCuenta;
        this.titular = titular;
        this.saldo = saldo;
    }
    public virtual string MostrarInfromacion()
    {
        return $"Numero de cuenta: {numeroCuenta}, Titular: {titular}, Saldo: {saldo}.";
    }
    public virtual void Modificar()
    {
        Console.WriteLine("\nModificar datos de la cuenta.");
        Console.WriteLine("Nuevo titular: ");
        string Titular = Console.ReadLine();

        Console.WriteLine("Ingrese su nuevo saldo: ");
        if (!double.TryParse(Console.ReadLine(), out double nuevoSaldo))
        {
            saldo = nuevoSaldo;
        }
        else
        {
            Console.WriteLine("Valor inválido, no se modificó el saldo.");
        }
    }

    public virtual void Depositar(double monto)
    {
        saldo += monto;  
    }
    public virtual void Extraer(double monto)
    {
        if (saldo >= monto)
        {
            saldo -= monto;
            Console.WriteLine("Extración realizada. Nuevo saldo: " + saldo);
            return;
        }
        else
        {
            Console.WriteLine("Fondos insuficientes.");
        }
    }
}
class CajaAhorro : Cuenta, Actualizable
{
    protected double interes;
    public double Interes { get => interes; set => interes = value; }
    public CajaAhorro() { }
    public CajaAhorro(int numeroCuenta, string titular, double saldo, double interes) : base(numeroCuenta, titular, saldo)
    {
        this.interes = interes;
    }
    public override string MostrarInfromacion()
    {
        return $"Caja de ahorro: {base.MostrarInfromacion()} | Interés: {interes}";
    }
    public double AplicarActualizacion()
    {
        double interes_real = saldo * (interes / 100);
        saldo = saldo + interes_real;
        Console.WriteLine($"Actualización aplicada. Saldo: {saldo}");
        return saldo;
    }
}
class CuentaCorriente : Cuenta, Actualizable
{
    protected double limiteDescubierto;
    public double LimiteDescubierto { get => limiteDescubierto; set => limiteDescubierto = value; }
    public CuentaCorriente() { }
    public CuentaCorriente(int numeroCuenta, string titular, double saldo, double limiteDescubierto) : base(numeroCuenta, titular, saldo)
    {
        this.limiteDescubierto = limiteDescubierto;
    }
    public override string MostrarInfromacion()
    {
        return $"Cuenta corriente: {base.MostrarInfromacion()} Limite descubierto: {limiteDescubierto}";
    }
    public override void Extraer(double monto)
    {
        if (saldo + limiteDescubierto >= monto)
        {
            saldo -= monto;
            Console.WriteLine($"Extracción realizada. Nuevo saldo: {saldo}.");
        }
        else
        {
            Console.WriteLine("No se pudo realizar la extracción");
        }
    }
    public double AplicarActualizacion()
    {
        Console.WriteLine($"Cuenta {NumeroCuenta}: No aplica interés, saldo actual disponible {saldo}");
        return saldo;
    }
}