using System;
using MembershipSystem;
using ConsoleApp;

/// <summary>
/// Aplicación consola: Interfaz de usuario para testing manual.
/// Usa InMemoryRepositories (con persistencia JSON) 
/// </summary>
class Program
{
    // ========== VARIABLES GLOBALES ==========
    
    /// <summary>Servicio principal con lógica de negocio</summary>
    static MembershipService _service;
    
    /// <summary>Repositorio real de membresías (con persistencia JSON)</summary>
    static InMemoryMembershipRepository _membershipRepo;
    
    /// <summary>Repositorio real de transacciones (con persistencia JSON)</summary>
    static InMemoryTransactionRepository _transactionRepo;
    
    /// <summary>Flag de rol actual: true = Admin, false = Usuario</summary>
    static bool _isAdmin = false;
    
    /// <summary>ID del usuario actual (cuando está logeado como Usuario)</summary>
    static int _currentUserId = -1;

    /// <summary>
    /// Punto de entrada: Inicializa repositorios y servicio con valores por defecto (PointsPerUse=15, CostPerBenefit=50).
    /// Inicia el loop de login y menús.
    /// </summary>
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         SISTEMA DE GESTIÓN DE MEMBRESÍAS CON PUNTOS            ║");
        Console.WriteLine("║                   (Interfaz de Pruebas Manual)                 ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

        // ========== INICIALIZACIÓN ==========
        
        // Crear repositorios (cargan datos existentes del disco automáticamente)
        _membershipRepo = new InMemoryMembershipRepository();
        _transactionRepo = new InMemoryTransactionRepository();
        
        // Inyectar repositorios en el servicio (INYECCIÓN DE DEPENDENCIAS)
        _service = new MembershipService(_membershipRepo, _transactionRepo);

        // Configurar reglas por defecto (Admin puede cambiarlas)
        _service.PointsPerUse = 15;           // 15 puntos por acumulación
        _service.CostPerBenefit = 50;         // 50 puntos para redimir

        // ========== LOOP PRINCIPAL ==========
        
        // Mantener ejecutando hasta que el usuario seleccione "Salir"
        bool appRunning = true;
        while (appRunning)
        {
            // Mostrar login y validar credenciales
            if (!Login())
            {
                appRunning = false;
                Console.WriteLine("\n✅ Gracias por usar el sistema. ¡Hasta luego!");
                break;
            }

            // Mostrar menú según rol del usuario
            if (_isAdmin)
                AdminMenu();
            else
                UserMenu();
        }
    }

    /// <summary>
    /// Pantalla de login: Permite seleccionar rol (Admin/Usuario) o Salir. Retorna false si elige Salir.
    /// </summary>
    static bool Login()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                         LOGIN                                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine("┌─ TIPO DE USUARIO ─────────────────────────────────────────┐");
        Console.WriteLine("│ 1. Administrador");
        Console.WriteLine("│ 2. Usuario");
        Console.WriteLine("│ 0. Salir del sistema");
        Console.WriteLine("└──────────────────────────────────────────────────────────┘");
        Console.Write("\n▶ Selecciona tu rol: ");

        string choice = Console.ReadLine() ?? "0";

        switch (choice)
        {
            case "1":
                // Login como Admin
                _isAdmin = true;
                Console.WriteLine("\n✅ Iniciado sesión como ADMINISTRADOR");
                System.Threading.Thread.Sleep(1500);
                return true;

            case "2":
                // Login como Usuario: pedir ID
                _isAdmin = false;
                Console.Write("\n👤 Ingresa tu ID de usuario: ");
                if (int.TryParse(Console.ReadLine(), out int userId))
                {
                    _currentUserId = userId;
                    Console.WriteLine($"✅ Iniciado sesión como USUARIO {userId}");
                    System.Threading.Thread.Sleep(1500);
                    return true;
                }
                else
                {
                    Console.WriteLine("❌ ID inválido");
                    System.Threading.Thread.Sleep(1000);
                    return Login();  // Reintentar
                }

            case "0":
                // Usuario selecciono "Salir"
                return false;

            default:
                Console.WriteLine("❌ Opción inválida");
                System.Threading.Thread.Sleep(1000);
                return Login();  // Reintentar
        }
    }

    /// <summary>
    /// Menú administrador: Opciones de registro, configuración, reportes y mantenimiento.
    /// Repite hasta que el usuario cierre sesión (opción 0).
    /// </summary>
    static void AdminMenu()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n┌─ MENÚ ADMINISTRADOR ─────────────────────────────────────┐");
            Console.WriteLine("│ GESTIÓN DE MEMBRESÍAS");
            Console.WriteLine("│ 1. Registrar nueva membresía");
            Console.WriteLine("│ 2. Activar/Desactivar membresía");
            Console.WriteLine("│");
            Console.WriteLine("│ CONFIGURACIÓN DE REGLAS");
            Console.WriteLine("│ 3. Definir puntos por uso");
            Console.WriteLine("│ 4. Definir costo de redención");
            Console.WriteLine("│");
            Console.WriteLine("│ REPORTES");
            Console.WriteLine("│ 5. Reporte de membresías");
            Console.WriteLine("│ 6. Reporte de puntos");
            Console.WriteLine("│ 7. Ver todas las membresías");
            Console.WriteLine("│");
            Console.WriteLine("│ MANTENIMIENTO");
            Console.WriteLine("│ 8. Limpiar todos los datos");
            Console.WriteLine("│");
            Console.WriteLine("│ 0. Cerrar sesión");
            Console.WriteLine("└──────────────────────────────────────────────────────────┘");
            Console.Write("\n▶ Selecciona una opción: ");

            string option = Console.ReadLine() ?? "0";

            try
            {
                switch (option)
                {
                    case "1":
                        RegisterMembership();        // Historia 1
                        break;
                    case "2":
                        SetMembershipStatus();       // Historia 2
                        break;
                    case "3":
                        ConfigurePointsPerUse();     // Historia 6
                        break;
                    case "4":
                        ConfigureCostPerBenefit();   // Historia 7
                        break;
                    case "5":
                        MembershipReport();          // Historia 9
                        break;
                    case "6":
                        PointsReport();              // Historia 10
                        break;
                    case "7":
                        ShowAllMemberships();        // Utilidad
                        break;
                    case "8":
                        ClearAllData();              // Mantenimiento
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\n✅ Sesión cerrada. ¡Hasta luego!");
                        System.Threading.Thread.Sleep(1500);
                        break;
                    default:
                        Console.WriteLine("❌ Opción inválido");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Menú usuario: Opciones para acumular, redimir, consultar estado e historial.
    /// Repite hasta que el usuario cierre sesión (opción 0).
    /// </summary>
    static void UserMenu()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine($"\n┌─ MENÚ USUARIO {_currentUserId} ─────────────────────────────────────┐");
            Console.WriteLine("│ PUNTOS");
            Console.WriteLine("│ 1. Acumular puntos");
            Console.WriteLine("│ 2. Redimir puntos");
            Console.WriteLine("│");
            Console.WriteLine("│ MI INFORMACIÓN");
            Console.WriteLine("│ 3. Consultar estado de mi membresía");
            Console.WriteLine("│ 4. Ver mi historial de movimientos");
            Console.WriteLine("│");
            Console.WriteLine("│ 0. Cerrar sesión");
            Console.WriteLine("└──────────────────────────────────────────────────────────┘");
            Console.Write("\n▶ Selecciona una opción: ");

            string option = Console.ReadLine() ?? "0";

            try
            {
                switch (option)
                {
                    case "1":
                        AccumulatePointsForUser();       // Historia 4
                        break;
                    case "2":
                        RedeemPointsForUser();           // Historia 5
                        break;
                    case "3":
                        CheckUserMembershipStatus();     // Historia 3
                        break;
                    case "4":
                        ViewUserHistory();               // Historia 8
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\n✅ Sesión cerrada. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("❌ Opción inválida");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }
        }
    }

    // --- ACCIONES ADMINISTRADOR ---

    /// <summary>
    /// Historia #1: Registra una nueva membresía. Pide ID del usuario y valida que no exista.
    /// </summary>
    static void RegisterMembership()
    {
        Console.Write("\n📝 Ingresa ID del usuario a registrar: ");
        if (int.TryParse(Console.ReadLine(), out int userId))
        {
            _service.RegisterMembership(userId);  // Lanza excepción si duplicado
            Console.WriteLine($"✅ Usuario {userId} registrado exitosamente como membresía activa");
        }
        else
        {
            Console.WriteLine("❌ ID inválido");
        }
    }

    /// <summary>
    /// Historia #2: Activa o desactiva una membresía existente. Pide ID y estado deseado.
    /// </summary>
    static void SetMembershipStatus()
    {
        Console.Write("\n👤 Ingresa ID del usuario: ");
        if (int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.Write("🔄 ¿Activar? (s/n): ");
            bool isActive = Console.ReadLine()?.ToLower() == "s";
            _service.SetMembershipStatus(userId, isActive);
            Console.WriteLine($"✅ Estado actualizado: {(isActive ? "Activa" : "Inactiva")}");
        }
    }

    /// <summary>
    /// Historia #6: Configura puntos por uso (PointsPerUse). Afecta futuras acumulaciones.
    /// </summary>
    static void ConfigurePointsPerUse()
    {
        Console.Write("\n⚙️  Valor actual de puntos por uso: ");
        Console.WriteLine(_service.PointsPerUse);
        Console.Write("🔧 Nuevo valor: ");
        if (int.TryParse(Console.ReadLine(), out int value))
        {
            _service.PointsPerUse = value;
            Console.WriteLine($"✅ Regla actualizada: {value} puntos por uso");
        }
        else
        {
            Console.WriteLine("❌ Valor inválido");
        }
    }

    /// <summary>
    /// Historia #7: Configura costo por redención (CostPerBenefit). Afecta futuras redenciones.
    /// </summary>
    static void ConfigureCostPerBenefit()
    {
        Console.Write("\n⚙️  Valor actual de costo por redención: ");
        Console.WriteLine(_service.CostPerBenefit);
        Console.Write("🔧 Nuevo valor: ");
        if (int.TryParse(Console.ReadLine(), out int value))
        {
            _service.CostPerBenefit = value;
            Console.WriteLine($"✅ Regla actualizada: {value} puntos por redención");
        }
        else
        {
            Console.WriteLine("❌ Valor inválido");
        }
    }

    /// <summary>
    /// Historia #9: Muestra cantidad de membresías activas vs inactivas.
    /// </summary>
    static void MembershipReport()
    {
        var (active, inactive) = _service.GetMembershipReport();
        Console.WriteLine($"\n📈 REPORTE DE MEMBRESÍAS:");
        Console.WriteLine($"   ✓ Activas: {active}");
        Console.WriteLine($"   ✗ Inactivas: {inactive}");
        Console.WriteLine($"   Total: {active + inactive}");
    }

    /// <summary>
    /// Historia #10: Muestra total de puntos acumulados vs redimidos en el sistema.
    /// </summary>
    static void PointsReport()
    {
        var (accumulated, redeemed) = _service.GetPointsReport();
        Console.WriteLine($"\n💰 REPORTE DE PUNTOS:");
        Console.WriteLine($"   ⬆️ Acumulados: {accumulated}");
        Console.WriteLine($"   ⬇️ Redimidos: {redeemed}");
        Console.WriteLine($"   Saldo: {accumulated - redeemed}");
    }

    /// <summary>
    /// Utilidad: Muestra todas las membresías registradas (ID, estado, puntos). Útil para debugging.
    /// </summary>
    static void ShowAllMemberships()
    {
        var memberships = _membershipRepo.GetAll();
        Console.WriteLine($"\n👥 TODAS LAS MEMBRESÍAS ({memberships.Count}):");

        if (memberships.Count == 0)
        {
            Console.WriteLine("   (Ninguna registrada)");
        }
        else
        {
            foreach (var m in memberships)
            {
                string status = m.IsActive ? "✅ Activa" : "❌ Inactiva";
                Console.WriteLine($"   Usuario {m.UserId}: {status} - {m.Points} puntos");
            }
        }
    }

    /// <summary>
    /// Mantenimiento: Elimina todas las membresías y transacciones (pide confirmación). Útil para testing.
    /// </summary>
    static void ClearAllData()
    {
        Console.Write("\n⚠️  ¿Estás seguro de que deseas eliminar TODAS las membresías y transacciones? (s/n): ");
        string confirm = Console.ReadLine()?.ToLower() ?? "n";

        if (confirm == "s" || confirm == "si")
        {
            _membershipRepo.Clear();      // Borra membresías
            _transactionRepo.Clear();     // Borra transacciones
            Console.WriteLine("✅ Todos los datos han sido eliminados.");
        }
        else
        {
            Console.WriteLine("❌ Operación cancelada.");
        }
        System.Threading.Thread.Sleep(1500);
    }

    // --- ACCIONES USUARIO ---

    /// <summary>
    /// Historia #4: Acumula puntos para el usuario actual (suma PointsPerUse) y registra transacción.
    /// </summary>
    static void AccumulatePointsForUser()
    {
        Console.Write("\n➕ ¿Cuántas veces acumular puntos? (default 1): ");
        int times = int.TryParse(Console.ReadLine(), out int t) ? t : 1;

        // Acumular múltiples veces
        for (int i = 0; i < times; i++)
        {
            _service.AccumulatePoints(_currentUserId);
        }

        // Mostrar resultado
        var membership = _membershipRepo.GetById(_currentUserId);
        Console.WriteLine($"✅ Se acumularon {times * _service.PointsPerUse} puntos");
        Console.WriteLine($"   Saldo actual: {membership?.Points ?? 0} puntos");
    }

    /// <summary>
    /// Historia #5: Redime puntos para el usuario actual (resta CostPerBenefit) si hay suficientes y registra transacción.
    /// </summary>
    static void RedeemPointsForUser()
    {
        // Obtener saldo antes
        var membershipBefore = _membershipRepo.GetById(_currentUserId);
        int pointsBefore = membershipBefore?.Points ?? 0;

        // Redimir
        _service.RedeemPoints(_currentUserId);

        // Obtener saldo después
        var membershipAfter = _membershipRepo.GetById(_currentUserId);
        int pointsAfter = membershipAfter?.Points ?? 0;

        // Mostrar transición
        Console.WriteLine($"✅ Se redimieron {_service.CostPerBenefit} puntos");
        Console.WriteLine($"   Antes: {pointsBefore} → Ahora: {pointsAfter}");
    }

    /// <summary>
    /// Historia #3: Consulta si la membresía del usuario actual está activa y muestra puntos disponibles.
    /// </summary>
    static void CheckUserMembershipStatus()
    {
        bool isActive = _service.IsMembershipActive(_currentUserId);
        var membership = _membershipRepo.GetById(_currentUserId);
        int points = membership?.Points ?? 0;

        Console.WriteLine($"\n📋 MI MEMBRESÍA:");
        Console.WriteLine($"   Estado: {(isActive ? "✅ Activa" : "❌ Inactiva")}");
        Console.WriteLine($"   Puntos disponibles: {points}");
    }

    /// <summary>
    /// Historia #8: Muestra historial de movimientos (acumulaciones y redenciones) del usuario actual en orden cronológico.
    /// </summary>
    static void ViewUserHistory()
    {
        var history = _service.GetHistory(_currentUserId);
        Console.WriteLine($"\n📊 MI HISTORIAL DE MOVIMIENTOS:");

        if (history.Count == 0)
        {
            Console.WriteLine("   (Sin transacciones)");
        }
        else
        {
            foreach (var transaction in history)
            {
                string typeIcon = transaction.Type == TransactionType.Accumulate ? "⬆️" : "⬇️";
                string typeText = transaction.Type == TransactionType.Accumulate ? "Acumular" : "Redimir";
                Console.WriteLine($"   {typeIcon} {typeText}: {transaction.Amount} puntos");
            }
        }
    }
}
