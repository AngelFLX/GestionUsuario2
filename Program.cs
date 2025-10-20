using System.Runtime.CompilerServices;
using GestionUsuario.Controllers;

class Program()
{
    static void Main(string[] args)
    {
        bool salir = false;
        UserController acciones = new UserController();

        while (!salir)
        {
            Console.WriteLine("Menu de Gestión de Usuarios  ");
            Console.WriteLine("1. Crear usuario");
            Console.WriteLine("2. Editar usuario");
            Console.WriteLine("3. Eliminar usuario");
            Console.WriteLine("4. Listar usuario");
            Console.WriteLine("5. Salir");
            Console.WriteLine("Selecciona una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    //ejecutar una x acción
                    Console.Clear();
                    User datos_teclado = new User();
                    Console.WriteLine("Ingrese los datos del usuario (nombre): ");
                    datos_teclado.name = Console.ReadLine();
                    Console.WriteLine("Ingrese los datos del usuario (clave): ");
                    datos_teclado.password = Console.ReadLine();
                    Console.WriteLine("Ingrese los datos del usuario (correo): "); 
                    datos_teclado.email = Console.ReadLine();

                    acciones.CrearUsuarios(datos_teclado);
                    break;
                case "2":
                    break;
                case "3":
                    break;
                case "4":
                    break;
                case "5":
                    break;
                default:
                    Console.WriteLine("Opción no válida, por favor intenta de nuevo.");
                    break;
            }

        }




        
    }   
    
}
