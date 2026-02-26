using System;
using System.Collections.Generic;
using System.Linq;

namespace MembershipSystem
{
    /// <summary>
    /// Representa la información de una membresía: estado y puntos disponibles.
    /// Usada en Historias #1-3 (registro, activación y consulta)
    /// </summary>
    public class Membership
    {
        /// <summary>Identificador único del usuario (clave primaria)</summary>
        public int UserId { get; set; }

        /// <summary>Indica si la membresía está vigente y puede acumular/redimir puntos</summary>
        public bool IsActive { get; set; }

        /// <summary>Saldo actual de puntos disponibles para redimir</summary>
        public int Points { get; set; }
    }

    /// <summary>
    /// Tipos de movimientos de puntos: acumulación o redención.
    /// Usados en Historias #4-5, #8, #10 para registrar transacciones
    /// </summary>
    public enum TransactionType { Accumulate, Redeem }

    /// <summary>
    /// Registra un movimiento de puntos con datos de auditoría (usuario, monto, tipo, fecha)
    /// </summary>
    public class PointTransaction
    {
        /// <summary>ID del usuario que realizó la transacción</summary>
        public int UserId { get; set; }

        /// <summary>Cantidad de puntos movidos</summary>
        public int Amount { get; set; }

        /// <summary>Tipo de movimiento (Acumular o Redimir)</summary>
        public TransactionType Type { get; set; }

        /// <summary>Fecha y hora exacta de la transacción para auditoría</summary>
        public DateTime Date { get; set; }
    }

    /// <summary>
    /// Contrato para repositorio de membresías. Abstrae acceso a datos (permite Mock en tests, JSON en producción)
    /// </summary>
    public interface IMembershipRepository
    {
        /// <summary>Guarda o actualiza una membresía</summary>
        void Save(Membership membership);

        /// <summary>Obtiene una membresía por su ID de usuario</summary>
        Membership GetById(int userId);

        /// <summary>Obtiene todas las membresías registradas</summary>
        List<Membership> GetAll();
    }

    /// <summary>
    /// Contrato para repositorio de transacciones. Abstrae acceso a datos (permite Mock en tests, JSON en producción)
    /// </summary>
    public interface ITransactionRepository
    {
        /// <summary>Registra una nueva transacción de puntos</summary>
        void Save(PointTransaction transaction);

        /// <summary>Obtiene todas las transacciones de un usuario específico</summary>
        List<PointTransaction> GetByUserId(int userId);

        /// <summary>Obtiene todas las transacciones del sistema (para reportes globales)</summary>
        List<PointTransaction> GetAll();
    }

    /// <summary>
    /// Servicio principal: lógica de negocio para membresías y puntos.
    /// Usa INYECCIÓN DE DEPENDENCIAS (recibe repositorios por constructor) para permitir mocks en tests.
    /// </summary>
    public class MembershipService
    {
        /// <summary>Repositorio de membresías (inyectado en constructor)</summary>
        private readonly IMembershipRepository _membershipRepo;

        /// <summary>Repositorio de transacciones (inyectado en constructor)</summary>
        private readonly ITransactionRepository _transactionRepo;

        /// <summary>
        /// Regla de negocio: Puntos que gana un usuario cada vez que acumula.
        /// Admin puede modificar este valor dinamicamente (Historia 6)
        /// Default: 10 puntos
        /// </summary>
        public int PointsPerUse { get; set; } = 10;

        /// <summary>
        /// Regla de negocio: Puntos que cuesta canjear un beneficio.
        /// Admin puede modificar este valor dinamicamente (Historia 7)
        /// Default: 50 puntos
        /// </summary>
        public int CostPerBenefit { get; set; } = 50;

        /// <summary>
        /// Constructor con INYECCIÓN DE DEPENDENCIAS.
        /// Recibe las implementaciones concretas de los repositorios.
        /// 
        /// VENTAJA: En tests inyectamos Mock, en producción inyectamos InMemory
        /// </summary>
        public MembershipService(IMembershipRepository membershipRepo, ITransactionRepository transactionRepo)
        {
            _membershipRepo = membershipRepo;
            _transactionRepo = transactionRepo;
        }

        /// <summary>
        /// Historia #1: Crea una nueva membresía (activa, 0 puntos). Valida que el usuario no exista previamente.
        /// </summary>
        /// <param name="userId">ID único del usuario</param>
        /// <exception cref="InvalidOperationException">Si el usuario ya existe</exception>
        public void RegisterMembership(int userId)
        {
            // Validación: ¿El usuario ya existe?
            if (_membershipRepo.GetById(userId) != null)
                throw new InvalidOperationException("La membresía ya existe.");
            
            // Crear nueva membresía: activa, 0 puntos
            _membershipRepo.Save(new Membership { UserId = userId, IsActive = true, Points = 0 });
        }

        /// <summary>
        /// Historia #2: Activa o desactiva una membresía existente.
        /// Un usuario inactivo no puede acumular/redimir puntos.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="isActive">true = activar, false = desactivar</param>
        /// <exception cref="KeyNotFoundException">Si el usuario no existe</exception>
        public void SetMembershipStatus(int userId, bool isActive)
        {
            // Obtener la membresía existente
            var membership = _membershipRepo.GetById(userId);
            if (membership == null) 
                throw new KeyNotFoundException("Membresía no encontrada.");
            
            // Cambiar estado y persistir
            membership.IsActive = isActive;
            _membershipRepo.Save(membership);
        }

        /// <summary>
        /// Historia #3: Consulta si una membresía está activa y puede operar.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>true si está activa</returns>
        /// <exception cref="KeyNotFoundException">Si el usuario no existe</exception>
        public bool IsMembershipActive(int userId)
        {
            var membership = _membershipRepo.GetById(userId);
            if (membership == null) 
                throw new KeyNotFoundException("Membresía no encontrada.");
            
            return membership.IsActive;
        }

        /// <summary>
        /// Historia #4: Suma PointsPerUse a una membresía activa y registra la transacción.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <exception cref="InvalidOperationException">Si no existe o está inactiva</exception>
        public void AccumulatePoints(int userId)
        {
            // Obtener membresía y validar
            var membership = _membershipRepo.GetById(userId);
            if (membership == null || !membership.IsActive) 
                throw new InvalidOperationException("Membresía inactiva o no existe.");
            
            // Sumar puntos según regla configurada
            membership.Points += PointsPerUse;
            _membershipRepo.Save(membership);
            
            // Registrar transacción para auditoría
            _transactionRepo.Save(new PointTransaction 
            { 
                UserId = userId, 
                Amount = PointsPerUse, 
                Type = TransactionType.Accumulate, 
                Date = DateTime.Now 
            });
        }

        /// <summary>
        /// Historia #5: Resta CostPerBenefit de una membresía activa si hay puntos suficientes y registra la transacción.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <exception cref="InvalidOperationException">Si está inactiva o no tiene suficientes puntos</exception>
        public void RedeemPoints(int userId)
        {
            // Obtener membresía y validar estado
            var membership = _membershipRepo.GetById(userId);
            if (membership == null || !membership.IsActive) 
                throw new InvalidOperationException("Membresía inactiva o no existe.");
            
            // Validar saldo suficiente
            if (membership.Points < CostPerBenefit) 
                throw new InvalidOperationException("Puntos insuficientes.");

            // Restar puntos según regla configurada
            membership.Points -= CostPerBenefit;
            _membershipRepo.Save(membership);
            
            // Registrar transacción para auditoría
            _transactionRepo.Save(new PointTransaction 
            { 
                UserId = userId, 
                Amount = CostPerBenefit, 
                Type = TransactionType.Redeem, 
                Date = DateTime.Now 
            });
        }

        /// <summary>
        /// Historia #8: Devuelve el historial de movimientos (acumulaciones y redenciones) de un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Lista de transacciones (puede estar vacía)</returns>
        public List<PointTransaction> GetHistory(int userId)
        {
            return _transactionRepo.GetByUserId(userId);
        }

        /// <summary>
        /// Historia #9: Cuenta membresías activas vs inactivas en el sistema.
        /// </summary>
        /// <returns>Tupla (activas, inactivas)</returns>
        public (int Active, int Inactive) GetMembershipReport()
        {
            var all = _membershipRepo.GetAll();
            return (
                all.Count(m => m.IsActive),      // Cuenta las activas
                all.Count(m => !m.IsActive)      // Cuenta las inactivas
            );
        }

        /// <summary>
        /// Historia #10: Suma total de puntos acumulados y redimidos en el sistema. Útil para análisis financiero y auditoría.
        /// </summary>
        /// <returns>Tupla (acumulados, redimidos)</returns>
        public (int Accumulated, int Redeemed) GetPointsReport()
        {
            var all = _transactionRepo.GetAll();
            
            // Sumar solo transacciones de acumulación
            int accumulated = all
                .Where(t => t.Type == TransactionType.Accumulate)
                .Sum(t => t.Amount);
            
            // Sumar solo transacciones de redención
            int redeemed = all
                .Where(t => t.Type == TransactionType.Redeem)
                .Sum(t => t.Amount);
            
            return (accumulated, redeemed);
        }
    }
}