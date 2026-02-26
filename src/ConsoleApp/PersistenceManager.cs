using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MembershipSystem;

namespace ConsoleApp
{
    /// <summary>
    /// Abstrae lectura/escritura de memberships.json y transactions.json.
    /// Los errores de I/O se capturan y muestran (fail-safe, no lanzan excepciones).
    /// </summary>
    public class PersistenceManager
    {
        /// <summary>Archivo que almacena todas las membresías</summary>
        private const string MEMBERSHIPS_FILE = "memberships.json";

        /// <summary>Archivo que almacena todas las transacciones</summary>
        private const string TRANSACTIONS_FILE = "transactions.json";

        /// <summary>
        /// Guarda la lista de membresías en memberships.json con formato indentado.
        /// </summary>
        /// <param name="memberships">Membresías a guardar</param>
        public void SaveMemberships(List<Membership> memberships)
        {
            try
            {
                // Serializar a JSON con formato legible
                var json = JsonSerializer.Serialize(
                    memberships, 
                    new JsonSerializerOptions { WriteIndented = true }
                );
                
                // Escribir en archivo
                File.WriteAllText(MEMBERSHIPS_FILE, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error guardando membresías: {ex.Message}");
            }
        }

        /// <summary>
        /// Carga membresías desde memberships.json. Devuelve lista vacía si el archivo no existe o hay error.
        /// </summary>
        /// <returns>Lista de membresías</returns>
        public List<Membership> LoadMemberships()
        {
            try
            {
                // Verificar si el archivo existe
                if (File.Exists(MEMBERSHIPS_FILE))
                {
                    // Leer contenido
                    var json = File.ReadAllText(MEMBERSHIPS_FILE);
                    
                    // Deserializar JSON a objetos
                    return JsonSerializer.Deserialize<List<Membership>>(json) 
                        ?? new List<Membership>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error cargando membresías: {ex.Message}");
            }
            
            // Retornar lista vacía en caso de error
            return new List<Membership>();
        }

        /// <summary>
        /// Guarda la lista de transacciones en transactions.json con formato indentado (patrón Append-Only).
        /// </summary>
        /// <param name="transactions">Transacciones a guardar</param>
        public void SaveTransactions(List<PointTransaction> transactions)
        {
            try
            {
                // Serializar a JSON con formato legible
                var json = JsonSerializer.Serialize(
                    transactions, 
                    new JsonSerializerOptions { WriteIndented = true }
                );
                
                // Escribir en archivo
                File.WriteAllText(TRANSACTIONS_FILE, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error guardando transacciones: {ex.Message}");
            }
        }

        /// <summary>
        /// Carga transacciones desde transactions.json. Devuelve lista vacía si el archivo no existe o hay error.
        /// </summary>
        /// <returns>Lista de transacciones</returns>
        public List<PointTransaction> LoadTransactions()
        {
            try
            {
                // Verificar si el archivo existe
                if (File.Exists(TRANSACTIONS_FILE))
                {
                    // Leer contenido
                    var json = File.ReadAllText(TRANSACTIONS_FILE);
                    
                    // Deserializar JSON a objetos
                    return JsonSerializer.Deserialize<List<PointTransaction>>(json) 
                        ?? new List<PointTransaction>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error cargando transacciones: {ex.Message}");
            }
            
            // Retornar lista vacía en caso de error
            return new List<PointTransaction>();
        }

        /// <summary>
        /// Elimina memberships.json y transactions.json. Útil para resetear el sistema.
        /// </summary>
        public void ClearAllData()
        {
            try
            {
                if (File.Exists(MEMBERSHIPS_FILE)) 
                    File.Delete(MEMBERSHIPS_FILE);
                    
                if (File.Exists(TRANSACTIONS_FILE)) 
                    File.Delete(TRANSACTIONS_FILE);
                    
                Console.WriteLine("✅ Todos los datos han sido eliminados");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error limpiando datos: {ex.Message}");
            }
        }
    }
}
