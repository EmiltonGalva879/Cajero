using System;

class CajeroAutomatico
{
    static void Main(string[] args)
    {
        string UsuarioCorrecto = "Admin";
        string ContrasenaCorrecta = "1532";

        int intentos = 3;

        while (intentos > 0)
        {
            Console.WriteLine("Usuario:");
            string Usuario = Console.ReadLine();

            Console.WriteLine("Contraseña:");
            string Contrasena = Console.ReadLine();

            if (Usuario == UsuarioCorrecto && Contrasena == ContrasenaCorrecta)
            {
                Console.WriteLine("\nInicio de sesión exitoso.\n");
                break;
            }
            else
            {
                intentos--;
                Console.WriteLine("Usuario o contraseña incorrectos. Intentos restantes: " + intentos);

                if (intentos == 0)
                {
                    Console.WriteLine("Ha excedido el número de intentos. Su cuenta ha sido bloqueada.");
                    return;
                }
            }
        }

        // Datos de cuentas
        string[] cuenta = { "Cuenta Ahorro", "Cuenta Crédito", "Cuenta Débito" };
        string[] numeroCuenta = { "1234567890", "0987654321", "1122334455" };
        double[] Monto = { 5000, 2000, 3000 };

        Console.WriteLine("Cuentas Disponibles:\n");

        for (int i = 0; i < cuenta.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {cuenta[i]} - Número: {numeroCuenta[i]} - Monto Disponible: RD$ {Monto[i]}");
        }

        Console.WriteLine("\nSeleccione una Cuenta (1-3):");
        int opcion = int.Parse(Console.ReadLine()) - 1;

        if (opcion < 0 || opcion >= cuenta.Length)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }

        Console.WriteLine("\nIngrese el monto que desea retirar:");
        double montoRetirar = double.Parse(Console.ReadLine());

        if (montoRetirar <= Monto[opcion])
        {
            Monto[opcion] -= montoRetirar;

            Console.WriteLine("\n===== TRANSACCIÓN COMPLETADA =====");
            Console.WriteLine($"Cuenta Usada: {cuenta[opcion]}");
            Console.WriteLine($"Monto Retirado: RD$ {montoRetirar}");
            Console.WriteLine($"Saldo Restante: RD$ {Monto[opcion]}\n");
        }
        else
        {
            Console.WriteLine("\nFondos insuficientes para completar la transacción.");
        }
    }
}
