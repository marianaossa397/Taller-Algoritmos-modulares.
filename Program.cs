using System;

class Program
{
    // =========================
    // DATOS DEL GRUPO
    // =========================
    static string[] integrantes = {
        "Mariana Ossa",
        "Michael García"
    };

    // =========================
    // CASO 1: IPS
    // =========================
    const int MAX_PACIENTES = 30;
    static long[] ipsDocumento = new long[MAX_PACIENTES];
    static string[] ipsNombre = new string[MAX_PACIENTES];
    static int[] ipsEdad = new int[MAX_PACIENTES];
    static string[] ipsTipoAtencion = new string[MAX_PACIENTES];
    static int[] ipsPrioridad = new int[MAX_PACIENTES];
    static int cantPacientes = 0;

    // =========================
    // CASO 2: CAFETERÍA
    // =========================
    const int MAX_PRODUCTOS = 20;
    static int[] cafCodigo = new int[MAX_PRODUCTOS];
    static string[] cafNombre = new string[MAX_PRODUCTOS];
    static double[] cafPrecio = new double[MAX_PRODUCTOS];
    static int[] cafStock = new int[MAX_PRODUCTOS];
    static string[] cafCategoria = new string[MAX_PRODUCTOS];
    static int cantProductos = 0;
    static double totalVentasDia = 0;

    // =========================
    // CASO 5: FÁBRICA
    // =========================
    const int MAX_OPERARIOS = 10;
    const int DIAS = 5;
    static int[] fabCodigo = new int[MAX_OPERARIOS];
    static string[] fabNombre = new string[MAX_OPERARIOS];
    static int[,] fabProduccion = new int[MAX_OPERARIOS, DIAS];
    static bool[] fabOperarioRegistrado = new bool[MAX_OPERARIOS];
    static int cantOperarios = 0;

    // =========================
    // MAIN: SOLO ORQUESTADOR
    // =========================
    static void Main()
    {
        MostrarMenuPrincipal();
    }

    static void MostrarMenuPrincipal()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("        TALLER ALGORITMOS MODULARES     ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Sistema de control de turnos IPS");
            Console.WriteLine("2. Sistema de inventario cafetería");
            Console.WriteLine("3. Sistema de producción fábrica");
            Console.WriteLine("4. Ver integrantes del grupo");
            Console.WriteLine("0. Salir");
            Console.WriteLine("========================================");

            opcion = LeerEntero("Seleccione una opción: ", 0, 4);

            switch (opcion)
            {
                case 1:
                    MenuIPS();
                    break;
                case 2:
                    MenuCafeteria();
                    break;
                case 3:
                    MenuFabrica();
                    break;
                case 4:
                    MostrarIntegrantes();
                    break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
            }

            if (opcion != 0)
            {
                Pausar();
            }

        } while (opcion != 0);
    }

    // =========================
    // FUNCIONES GENERALES
    // =========================
    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        bool valido;

        do
        {
            Console.Write(mensaje);
            valido = int.TryParse(Console.ReadLine(), out valor);

            if (!valido || valor < minimo || valor > maximo)
            {
                Console.WriteLine($"Dato inválido. Ingrese un número entre {minimo} y {maximo}.");
            }

        } while (!valido || valor < minimo || valor > maximo);

        return valor;
    }

    static long LeerLong(string mensaje)
    {
        long valor;
        bool valido;

        do
        {
            Console.Write(mensaje);
            valido = long.TryParse(Console.ReadLine(), out valor);

            if (!valido || valor <= 0)
            {
                Console.WriteLine("Dato inválido. Ingrese un número positivo.");
            }

        } while (!valido || valor <= 0);

        return valor;
    }

    static double LeerDouble(string mensaje, double minimo)
    {
        double valor;
        bool valido;

        do
        {
            Console.Write(mensaje);
            valido = double.TryParse(Console.ReadLine(), out valor);

            if (!valido || valor < minimo)
            {
                Console.WriteLine($"Dato inválido. Ingrese un valor mayor o igual a {minimo}.");
            }

        } while (!valido || valor < minimo);

        return valor;
    }

    static string LeerTexto(string mensaje)
    {
        string texto;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(texto))
            {
                Console.WriteLine("El texto no puede estar vacío.");
            }

        } while (string.IsNullOrWhiteSpace(texto));

        return texto;
    }

    static void Pausar()
    {
        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }

    static void MostrarIntegrantes()
    {
        Console.Clear();
        Console.WriteLine("INTEGRANTES DEL GRUPO");
        Console.WriteLine("=====================");

        for (int i = 0; i < integrantes.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {integrantes[i]}");
        }
    }

    // =========================
    // CASO 1: IPS
    // =========================
    static void MenuIPS()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== SISTEMA DE CONTROL IPS =====");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Mostrar listado general");
            Console.WriteLine("3. Buscar paciente por documento");
            Console.WriteLine("4. Mostrar cantidad por tipo de atención");
            Console.WriteLine("5. Identificar paciente con mayor prioridad");
            Console.WriteLine("0. Volver al menú principal");

            opcion = LeerEntero("Seleccione una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegistrarPaciente();
                    break;
                case 2:
                    MostrarPacientes();
                    break;
                case 3:
                    BuscarPacientePorDocumento();
                    break;
                case 4:
                    ContarPacientesPorTipo();
                    break;
                case 5:
                    MostrarPacienteMayorPrioridad();
                    break;
            }

            if (opcion != 0)
            {
                Pausar();
            }

        } while (opcion != 0);
    }

    static void RegistrarPaciente()
    {
        Console.Clear();

        if (cantPacientes >= MAX_PACIENTES)
        {
            Console.WriteLine("No hay cupos disponibles. Ya se registraron los 30 pacientes del día.");
            return;
        }

        long documento = LeerLong("Documento: ");

        if (BuscarIndicePaciente(documento) != -1)
        {
            Console.WriteLine("Ya existe un paciente registrado con ese documento.");
            return;
        }

        ipsDocumento[cantPacientes] = documento;
        ipsNombre[cantPacientes] = LeerTexto("Nombre completo: ");
        ipsEdad[cantPacientes] = LeerEntero("Edad: ", 0, 120);
        ipsTipoAtencion[cantPacientes] = LeerTipoAtencion();
        ipsPrioridad[cantPacientes] = LeerEntero("Nivel de prioridad, 1 a 5: ", 1, 5);

        cantPacientes++;

        Console.WriteLine("Paciente registrado correctamente.");
        Console.WriteLine($"Cupos disponibles: {MAX_PACIENTES - cantPacientes}");
    }

    static string LeerTipoAtencion()
    {
        int opcion;

        Console.WriteLine("Tipo de atención:");
        Console.WriteLine("1. Urgencias");
        Console.WriteLine("2. Consulta General");
        Console.WriteLine("3. Prioritaria");

        opcion = LeerEntero("Seleccione tipo: ", 1, 3);

        if (opcion == 1) return "Urgencias";
        if (opcion == 2) return "Consulta General";
        return "Prioritaria";
    }

    static int BuscarIndicePaciente(long documento)
    {
        for (int i = 0; i < cantPacientes; i++)
        {
            if (ipsDocumento[i] == documento)
            {
                return i;
            }
        }

        return -1;
    }

    static void MostrarPacientes()
    {
        Console.Clear();

        if (cantPacientes == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        Console.WriteLine("LISTADO GENERAL DE PACIENTES");
        Console.WriteLine("Documento\tNombre\t\tEdad\tTipo\t\tPrioridad");

        for (int i = 0; i < cantPacientes; i++)
        {
            Console.WriteLine($"{ipsDocumento[i]}\t{ipsNombre[i]}\t{ipsEdad[i]}\t{ipsTipoAtencion[i]}\t{ipsPrioridad[i]}");
        }
    }

    static void BuscarPacientePorDocumento()
    {
        Console.Clear();

        long documento = LeerLong("Ingrese el documento a buscar: ");
        int indice = BuscarIndicePaciente(documento);

        if (indice == -1)
        {
            Console.WriteLine("Paciente no encontrado.");
        }
        else
        {
            Console.WriteLine("PACIENTE ENCONTRADO");
            Console.WriteLine($"Documento: {ipsDocumento[indice]}");
            Console.WriteLine($"Nombre: {ipsNombre[indice]}");
            Console.WriteLine($"Edad: {ipsEdad[indice]}");
            Console.WriteLine($"Tipo de atención: {ipsTipoAtencion[indice]}");
            Console.WriteLine($"Prioridad: {ipsPrioridad[indice]}");
        }
    }

    static void ContarPacientesPorTipo()
    {
        int urgencias = 0;
        int general = 0;
        int prioritaria = 0;

        for (int i = 0; i < cantPacientes; i++)
        {
            if (ipsTipoAtencion[i] == "Urgencias") urgencias++;
            else if (ipsTipoAtencion[i] == "Consulta General") general++;
            else if (ipsTipoAtencion[i] == "Prioritaria") prioritaria++;
        }

        Console.WriteLine("PACIENTES POR TIPO DE ATENCIÓN");
        Console.WriteLine($"Urgencias: {urgencias}");
        Console.WriteLine($"Consulta General: {general}");
        Console.WriteLine($"Prioritaria: {prioritaria}");
    }

    static void MostrarPacienteMayorPrioridad()
    {
        if (cantPacientes == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        int indiceMayor = 0;

        for (int i = 1; i < cantPacientes; i++)
        {
            if (ipsPrioridad[i] > ipsPrioridad[indiceMayor])
            {
                indiceMayor = i;
            }
        }

        Console.WriteLine("PACIENTE CON MAYOR PRIORIDAD");
        Console.WriteLine($"Nombre: {ipsNombre[indiceMayor]}");
        Console.WriteLine($"Documento: {ipsDocumento[indiceMayor]}");
        Console.WriteLine($"Tipo de atención: {ipsTipoAtencion[indiceMayor]}");
        Console.WriteLine($"Prioridad: {ipsPrioridad[indiceMayor]}");
    }

    // =========================
    // CASO 2: CAFETERÍA
    // =========================
    static void MenuCafeteria()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== INVENTARIO CAFETERÍA =====");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Realizar venta");
            Console.WriteLine("3. Actualizar inventario");
            Console.WriteLine("4. Mostrar productos agotados");
            Console.WriteLine("5. Calcular total vendido del día");
            Console.WriteLine("6. Mostrar todos los productos");
            Console.WriteLine("0. Volver al menú principal");

            opcion = LeerEntero("Seleccione una opción: ", 0, 6);

            switch (opcion)
            {
                case 1:
                    RegistrarProducto();
                    break;
                case 2:
                    RealizarVenta();
                    break;
                case 3:
                    ActualizarInventario();
                    break;
                case 4:
                    MostrarProductosAgotados();
                    break;
                case 5:
                    MostrarTotalVendido();
                    break;
                case 6:
                    MostrarProductos();
                    break;
            }

            if (opcion != 0)
            {
                Pausar();
            }

        } while (opcion != 0);
    }

    static void RegistrarProducto()
    {
        Console.Clear();

        if (cantProductos >= MAX_PRODUCTOS)
        {
            Console.WriteLine("No se pueden registrar más productos.");
            return;
        }

        int codigo = LeerEntero("Código del producto: ", 1, 999999);

        if (BuscarIndiceProducto(codigo) != -1)
        {
            Console.WriteLine("Ya existe un producto con ese código.");
            return;
        }

        cafCodigo[cantProductos] = codigo;
        cafNombre[cantProductos] = LeerTexto("Nombre del producto: ");
        cafPrecio[cantProductos] = LeerDouble("Precio unitario: ", 0);
        cafStock[cantProductos] = LeerEntero("Cantidad disponible: ", 0, 100000);
        cafCategoria[cantProductos] = LeerCategoriaProducto();

        cantProductos++;

        Console.WriteLine("Producto registrado correctamente.");
    }

    static string LeerCategoriaProducto()
    {
        int opcion;

        Console.WriteLine("Categoría:");
        Console.WriteLine("1. Bebidas");
        Console.WriteLine("2. Panadería");
        Console.WriteLine("3. Snacks");

        opcion = LeerEntero("Seleccione categoría: ", 1, 3);

        if (opcion == 1) return "Bebidas";
        if (opcion == 2) return "Panadería";
        return "Snacks";
    }

    static int BuscarIndiceProducto(int codigo)
    {
        for (int i = 0; i < cantProductos; i++)
        {
            if (cafCodigo[i] == codigo)
            {
                return i;
            }
        }

        return -1;
    }

    static void RealizarVenta()
    {
        Console.Clear();

        if (cantProductos == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        int codigo = LeerEntero("Código del producto: ", 1, 999999);
        int indice = BuscarIndiceProducto(codigo);

        if (indice == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        if (cafStock[indice] == 0)
        {
            Console.WriteLine("No se puede vender. El producto está agotado.");
            return;
        }

        Console.WriteLine($"Producto: {cafNombre[indice]}");
        Console.WriteLine($"Stock disponible: {cafStock[indice]}");

        int cantidad = LeerEntero("Cantidad a vender: ", 1, cafStock[indice]);

        cafStock[indice] -= cantidad;
        totalVentasDia += cantidad * cafPrecio[indice];

        Console.WriteLine("Venta realizada correctamente.");
        Console.WriteLine($"Subtotal: ${cantidad * cafPrecio[indice]}");
    }

    static void ActualizarInventario()
    {
        Console.Clear();

        int codigo = LeerEntero("Código del producto: ", 1, 999999);
        int indice = BuscarIndiceProducto(codigo);

        if (indice == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.WriteLine($"Producto: {cafNombre[indice]}");
        Console.WriteLine($"Stock actual: {cafStock[indice]}");

        int nuevaCantidad = LeerEntero("Nueva cantidad disponible: ", 0, 100000);
        cafStock[indice] = nuevaCantidad;

        Console.WriteLine("Inventario actualizado correctamente.");
    }

    static void MostrarProductosAgotados()
    {
        bool hayAgotados = false;

        Console.WriteLine("PRODUCTOS AGOTADOS");

        for (int i = 0; i < cantProductos; i++)
        {
            if (cafStock[i] == 0)
            {
                Console.WriteLine($"{cafCodigo[i]} - {cafNombre[i]} - {cafCategoria[i]}");
                hayAgotados = true;
            }
        }

        if (!hayAgotados)
        {
            Console.WriteLine("No hay productos agotados.");
        }
    }

    static void MostrarTotalVendido()
    {
        Console.WriteLine($"Total vendido del día: ${totalVentasDia}");
    }

    static void MostrarProductos()
    {
        if (cantProductos == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Console.WriteLine("LISTADO DE PRODUCTOS");
        Console.WriteLine("Código\tNombre\t\tPrecio\tStock\tCategoría");

        for (int i = 0; i < cantProductos; i++)
        {
            Console.WriteLine($"{cafCodigo[i]}\t{cafNombre[i]}\t\t${cafPrecio[i]}\t{cafStock[i]}\t{cafCategoria[i]}");
        }
    }

    // =========================
    // CASO 5: FÁBRICA
    // =========================
    static void MenuFabrica()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== PRODUCCIÓN FÁBRICA FARMACIA =====");
            Console.WriteLine("1. Registrar operarios");
            Console.WriteLine("2. Ingresar producción diaria");
            Console.WriteLine("3. Calcular producción semanal por operario");
            Console.WriteLine("4. Identificar mejor operario de la semana");
            Console.WriteLine("5. Mostrar promedio general de producción");
            Console.WriteLine("6. Detectar días con baja producción");
            Console.WriteLine("0. Volver al menú principal");

            opcion = LeerEntero("Seleccione una opción: ", 0, 6);

            switch (opcion)
            {
                case 1:
                    RegistrarOperarios();
                    break;
                case 2:
                    IngresarProduccionDiaria();
                    break;
                case 3:
                    MostrarProduccionSemanal();
                    break;
                case 4:
                    MostrarMejorOperario();
                    break;
                case 5:
                    MostrarPromedioGeneralProduccion();
                    break;
                case 6:
                    DetectarDiasBajaProduccion();
                    break;
            }

            if (opcion != 0)
            {
                Pausar();
            }

        } while (opcion != 0);
    }

    static void RegistrarOperarios()
    {
        Console.Clear();

        if (cantOperarios >= MAX_OPERARIOS)
        {
            Console.WriteLine("Ya se registraron los 10 operarios.");
            return;
        }

        while (cantOperarios < MAX_OPERARIOS)
        {
            Console.WriteLine($"Registro de operario {cantOperarios + 1} de {MAX_OPERARIOS}");

            int codigo = LeerEntero("Código del operario: ", 1, 999999);

            if (BuscarIndiceOperario(codigo) != -1)
            {
                Console.WriteLine("Ya existe un operario con ese código.");
            }
            else
            {
                fabCodigo[cantOperarios] = codigo;
                fabNombre[cantOperarios] = LeerTexto("Nombre del operario: ");
                fabOperarioRegistrado[cantOperarios] = true;
                cantOperarios++;

                Console.WriteLine("Operario registrado correctamente.");
            }

            if (cantOperarios < MAX_OPERARIOS)
            {
                int continuar = LeerEntero("¿Desea registrar otro? 1. Sí  0. No: ", 0, 1);

                if (continuar == 0)
                {
                    break;
                }
            }
        }
    }

    static int BuscarIndiceOperario(int codigo)
    {
        for (int i = 0; i < cantOperarios; i++)
        {
            if (fabCodigo[i] == codigo)
            {
                return i;
            }
        }

        return -1;
    }

    static void IngresarProduccionDiaria()
    {
        Console.Clear();

        if (cantOperarios == 0)
        {
            Console.WriteLine("Primero debe registrar operarios.");
            return;
        }

        for (int i = 0; i < cantOperarios; i++)
        {
            Console.WriteLine($"Operario: {fabNombre[i]}");

            for (int j = 0; j < DIAS; j++)
            {
                fabProduccion[i, j] = LeerEntero($"Producción día {j + 1}: ", 0, 100000);
            }
        }

        Console.WriteLine("Producción registrada correctamente.");
    }

    static int CalcularProduccionSemanalOperario(int indice)
    {
        int suma = 0;

        for (int j = 0; j < DIAS; j++)
        {
            suma += fabProduccion[indice, j];
        }

        return suma;
    }

    static void MostrarProduccionSemanal()
    {
        if (cantOperarios == 0)
        {
            Console.WriteLine("No hay operarios registrados.");
            return;
        }

        Console.WriteLine("PRODUCCIÓN SEMANAL POR OPERARIO");

        for (int i = 0; i < cantOperarios; i++)
        {
            int total = CalcularProduccionSemanalOperario(i);
            Console.WriteLine($"{fabCodigo[i]} - {fabNombre[i]}: {total} unidades");
        }
    }

    static void MostrarMejorOperario()
    {
        if (cantOperarios == 0)
        {
            Console.WriteLine("No hay operarios registrados.");
            return;
        }

        int mejorIndice = 0;
        int mayorProduccion = CalcularProduccionSemanalOperario(0);

        for (int i = 1; i < cantOperarios; i++)
        {
            int total = CalcularProduccionSemanalOperario(i);

            if (total > mayorProduccion)
            {
                mayorProduccion = total;
                mejorIndice = i;
            }
        }

        Console.WriteLine("MEJOR OPERARIO DE LA SEMANA");
        Console.WriteLine($"Código: {fabCodigo[mejorIndice]}");
        Console.WriteLine($"Nombre: {fabNombre[mejorIndice]}");
        Console.WriteLine($"Producción semanal: {mayorProduccion} unidades");
    }

    static void MostrarPromedioGeneralProduccion()
    {
        if (cantOperarios == 0)
        {
            Console.WriteLine("No hay operarios registrados.");
            return;
        }

        int suma = 0;
        int cantidadDatos = cantOperarios * DIAS;

        for (int i = 0; i < cantOperarios; i++)
        {
            for (int j = 0; j < DIAS; j++)
            {
                suma += fabProduccion[i, j];
            }
        }

        double promedio = (double)suma / cantidadDatos;

        Console.WriteLine($"Promedio general de producción: {promedio}");
    }

    static void DetectarDiasBajaProduccion()
    {
        if (cantOperarios == 0)
        {
            Console.WriteLine("No hay operarios registrados.");
            return;
        }

        int limite = LeerEntero("Ingrese el límite para considerar baja producción: ", 0, 100000);

        for (int dia = 0; dia < DIAS; dia++)
        {
            int sumaDia = 0;

            for (int operario = 0; operario < cantOperarios; operario++)
            {
                sumaDia += fabProduccion[operario, dia];
            }

            double promedioDia = (double)sumaDia / cantOperarios;

            if (promedioDia < limite)
            {
                Console.WriteLine($"Día {dia + 1}: baja producción. Promedio: {promedioDia}");
            }
        }
    }
}

