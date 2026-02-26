using System;
using System.Collections.Generic;
using System.Linq;
using MembershipSystem;

namespace ConsoleApp
{
    /// <summary>
    /// Implementación de IMembershipRepository: Diccionario en memoria con persistencia en memberships.json.
    /// Búsquedas O(1), I/O delegado a PersistenceManager.
    /// </summary>
    public class InMemoryMembershipRepository : IMembershipRepository
    {
        /// <summary>Diccionario en memoria: UserId -> Membership</summary>
        private Dictionary<int, Membership> _memberships = new();

        /// <summary>Gestor de persistencia (carga/guarda JSON)</summary>
        private readonly PersistenceManager _persistence = new();

        /// <summary>Constructor: Carga datos del disco al inicializar</summary>
        public InMemoryMembershipRepository()
        {
            LoadFromDisk();
        }

        /// <summary>
        /// Carga todas las membresías desde memberships.json al diccionario.
        /// Si el archivo no existe, inicia con diccionario vacío.
        /// </summary>
        private void LoadFromDisk()
        {
            var loaded = _persistence.LoadMemberships();
            _memberships = loaded.ToDictionary(m => m.UserId);
        }

        /// <summary>
        /// Guarda una membresía en RAM y persiste en memberships.json.
        /// </summary>
        /// <param name="membership">Membresía a guardar</param>
        /// <exception cref="ArgumentNullException">Si membership es null</exception>
        public void Save(Membership membership)
        {
            if (membership == null) 
                throw new ArgumentNullException(nameof(membership));
            
            // Actualizar en diccionario
            _memberships[membership.UserId] = membership;
            
            // Persistir en archivo
            _persistence.SaveMemberships(_memberships.Values.ToList());
        }

        /// <summary>
        /// Obtiene una membresía por ID (búsqueda O(1)).
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Membresía encontrada, o null si no existe</returns>
        public Membership GetById(int userId)
        {
            _memberships.TryGetValue(userId, out var membership);
            return membership;
        }

        /// <summary>
        /// Obtiene todas las membresías registradas.
        /// </summary>
        /// <returns>Lista de membresías</returns>
        public List<Membership> GetAll()
        {
            return _memberships.Values.ToList();
        }

        /// <summary>
        /// Limpia todas las membresías de memoria y disco (para testing).
        /// </summary>
        public void Clear()
        {
            _memberships.Clear();
            _persistence.SaveMemberships(new List<Membership>());
        }
    }

    /// <summary>
    /// Implementación de ITransactionRepository: Lista en memoria con patrón Append-Only y persistencia en transactions.json.
    /// Cada transacción es inmutable para auditoría perfecta.
    /// </summary>
    public class InMemoryTransactionRepository : ITransactionRepository
    {
        /// <summary>Lista en memoria de todas las transacciones (append-only)</summary>
        private List<PointTransaction> _transactions = new();

        /// <summary>Gestor de persistencia (carga/guarda JSON)</summary>
        private readonly PersistenceManager _persistence = new();

        /// <summary>Constructor: Carga datos del disco al inicializar</summary>
        public InMemoryTransactionRepository()
        {
            LoadFromDisk();
        }

        /// <summary>
        /// Carga todas las transacciones desde transactions.json a la lista.
        /// Si el archivo no existe, inicia con lista vacía.
        /// </summary>
        private void LoadFromDisk()
        {
            _transactions = _persistence.LoadTransactions();
        }

        /// <summary>
        /// Registra una nueva transacción (patrón Append-Only: nunca se modifica, solo se agrega).
        /// </summary>
        /// <param name="transaction">Transacción a registrar</param>
        /// <exception cref="ArgumentNullException">Si transaction es null</exception>
        public void Save(PointTransaction transaction)
        {
            if (transaction == null) 
                throw new ArgumentNullException(nameof(transaction));
            
            // Agregar a lista
            _transactions.Add(transaction);
            
            // Persistir en archivo
            _persistence.SaveTransactions(_transactions);
        }

        /// <summary>
        /// Obtiene todas las transacciones de un usuario específico (búsqueda O(n)).
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Lista de transacciones (puede estar vacía)</returns>
        public List<PointTransaction> GetByUserId(int userId)
        {
            return _transactions.Where(t => t.UserId == userId).ToList();
        }

        /// <summary>
        /// Obtiene todas las transacciones del sistema.
        /// </summary>
        /// <returns>Copia de la lista de transacciones</returns>
        public List<PointTransaction> GetAll()
        {
            return new List<PointTransaction>(_transactions);
        }

        /// <summary>
        /// Limpia todas las transacciones de memoria y disco (para testing).
        /// </summary>
        public void Clear()
        {
            _transactions.Clear();
            _persistence.SaveTransactions(new List<PointTransaction>());
        }
    }
}

