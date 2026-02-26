using NUnit.Framework;
using Moq;
using System;
using System.Collections.Generic;
using MembershipSystem;

namespace MembershipSystem.Tests
{
    /// <summary>
    /// SUITE DE PRUEBAS UNITARIAS: MembershipService
    /// EJECUCIÓN:
    ///   dotnet test
    /// 
    /// 
    /// </summary>
    [TestFixture]
    public class MembershipServiceTests
    {
        // ========== SETUP: Se ejecuta ANTES de cada test ==========

        /// <summary>Mock del repositorio de membresías (no toca archivos)</summary>
        private Mock<IMembershipRepository> _mockMembershipRepo;

        /// <summary>Mock del repositorio de transacciones (no toca archivos)</summary>
        private Mock<ITransactionRepository> _mockTransactionRepo;

        /// <summary>Instancia real del servicio (con mocks inyectados)</summary>
        private MembershipService _service;

        /// <summary>
        /// Se ejecuta ANTES de cada test [Test].
        /// 
        /// RESPONSABILIDAD:
        /// 1. Crear mocks freshcos (sin estado anterior)
        /// 2. Crear instancia de servicio con mocks
        /// 
        /// RESULTADO: Cada test empieza limpio
        /// </summary>
        [SetUp]
        public void Setup()
        {
            // Crear mocks puros (en memoria, sin archivo)
            _mockMembershipRepo = new Mock<IMembershipRepository>();
            _mockTransactionRepo = new Mock<ITransactionRepository>();
            
            // Inyectar mocks en servicio
            _service = new MembershipService(
                _mockMembershipRepo.Object,      // IMembershipRepository implementado por mock
                _mockTransactionRepo.Object      // ITransactionRepository implementado por mock
            );
        }

        // --- HISTORIA 1: REGISTRAR ---

        [Test]
        public void RegisterMembership_Success_SavesNewMembership()
        {
            // ARRANGE: Usuario no existe
            int userId = 1;
            _mockMembershipRepo
                .Setup(r => r.GetById(userId))
                .Returns((Membership)null);  // null = no existe

            // ACT: Registrar
            _service.RegisterMembership(userId);

            // ASSERT: Verificar que se guardó correctamente
            _mockMembershipRepo.Verify(
                r => r.Save(It.Is<Membership>(m => 
                    m.UserId == userId &&      // Mismo ID
                    m.IsActive                 // Activa por defecto
                )), 
                Times.Once                     // Llamado EXACTAMENTE una vez
            );
        }

        [Test]
        public void RegisterMembership_Fail_ThrowsExceptionIfUserExists()
        {
            // ARRANGE: Usuario YA existe
            int userId = 1;
            _mockMembershipRepo
                .Setup(r => r.GetById(userId))
                .Returns(new Membership { UserId = userId });  // Existe

            // ACT + ASSERT: Registrar lanza excepción
            var ex = Assert.Throws<InvalidOperationException>(
                () => _service.RegisterMembership(userId)
            );
            
            // Verificar mensaje exacto
            Assert.That(ex.Message, Is.EqualTo("La membresía ya existe."));
        }

        // --- HISTORIA 2: ACTIVAR/DESACTIVAR ---

        [Test]
        public void SetMembershipStatus_Success_UpdatesStatus()
        {
            // ARRANGE: Membresía existe pero inactiva
            var membership = new Membership { UserId = 1, IsActive = false };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);  // Devuelve objeto real

            // ACT: Cambiar a activa
            _service.SetMembershipStatus(1, true);

            // ASSERT: Verificar estado cambió
            Assert.That(membership.IsActive, Is.True);
            _mockMembershipRepo.Verify(r => r.Save(membership), Times.Once);
        }

        [Test]
        public void SetMembershipStatus_Fail_ThrowsIfNotFound()
        {
            // ARRANGE: Usuario no existe
            _mockMembershipRepo
                .Setup(r => r.GetById(99))
                .Returns((Membership)null);

            // ACT + ASSERT: Lanza excepción
            Assert.Throws<KeyNotFoundException>(
                () => _service.SetMembershipStatus(99, true)
            );
        }

        // --- HISTORIA 3: CONSULTAR ESTADO ---

        [Test]
        public void IsMembershipActive_Success_ReturnsCorrectStatus()
        {
            // ARRANGE: Membresía activa
            var membership = new Membership { UserId = 1, IsActive = true, Points = 0 };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);

            // ACT: Consultar estado
            bool result = _service.IsMembershipActive(1);

            // ASSERT: Devuelve true
            Assert.That(result, Is.True);
        }

        [Test]
        public void IsMembershipActive_Fail_ThrowsIfNotFound()
        {
            // ARRANGE: Usuario no existe
            _mockMembershipRepo
                .Setup(r => r.GetById(99))
                .Returns((Membership)null);

            // ACT + ASSERT: Lanza excepción
            Assert.Throws<KeyNotFoundException>(
                () => _service.IsMembershipActive(99)
            );
        }

        // --- HISTORIA 4: ACUMULAR PUNTOS ---

        [Test]
        public void AccumulatePoints_Success_AddsPoints()
        {
            // ARRANGE: Membresía activa, 0 puntos
            var membership = new Membership { UserId = 1, IsActive = true, Points = 0 };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);

            // ACT: Acumular (suma 10 puntos por defecto)
            _service.AccumulatePoints(1);

            // ASSERT: Verifica puntos
            Assert.That(membership.Points, Is.EqualTo(10));
            
            // ASSERT: Verifica transacción registrada
            _mockTransactionRepo.Verify(
                t => t.Save(It.IsAny<PointTransaction>()),
                Times.Once
            );
        }

        [Test]
        public void AccumulatePoints_Fail_IfInactive()
        {
            // ARRANGE: Membresía inactiva
            var membership = new Membership { UserId = 1, IsActive = false };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);

            // ACT + ASSERT: Lanza excepción
            Assert.Throws<InvalidOperationException>(
                () => _service.AccumulatePoints(1)
            );
        }

        // --- HISTORIA 5: REDIMIR PUNTOS ---

        [Test]
        public void RedeemPoints_Success_DeductsPoints()
        {
            // ARRANGE: Membresía activa con 100 puntos
            var membership = new Membership { UserId = 1, IsActive = true, Points = 100 };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);

            // ACT: Redimir (resta 50 puntos por defecto)
            _service.RedeemPoints(1);

            // ASSERT: Verifica que restó correctamente
            Assert.That(membership.Points, Is.EqualTo(50));
        }

        [Test]
        public void RedeemPoints_Fail_InsufficientPoints()
        {
            // ARRANGE: Membresía activa pero POCOS puntos
            var membership = new Membership { UserId = 1, IsActive = true, Points = 10 };
            _mockMembershipRepo
                .Setup(r => r.GetById(1))
                .Returns(membership);

            // ACT + ASSERT: Lanza excepción
            Assert.Throws<InvalidOperationException>(
                () => _service.RedeemPoints(1)
            );
        }

        // --- HISTORIA 6: CONFIGURAR ACUMULACIÓN ---

        [Test]
        public void PointsPerUse_Default_IsCorrect()
        {
            // ASSERT: Valor por defecto
            Assert.That(_service.PointsPerUse, Is.EqualTo(10));
        }

        [Test]
        public void PointsPerUse_CanBeConfigured()
        {
            // ACT: Cambiar valor
            _service.PointsPerUse = 25;
            
            // ASSERT: Cambió
            Assert.That(_service.PointsPerUse, Is.EqualTo(25));
        }

        // --- HISTORIA 7: CONFIGURAR REDENCIÓN ---

        [Test]
        public void CostPerBenefit_Default_IsCorrect()
        {
            // ASSERT: Valor por defecto
            Assert.That(_service.CostPerBenefit, Is.EqualTo(50));
        }

        [Test]
        public void CostPerBenefit_CanBeConfigured()
        {
            // ACT: Cambiar valor
            _service.CostPerBenefit = 75;
            
            // ASSERT: Cambió
            Assert.That(_service.CostPerBenefit, Is.EqualTo(75));
        }

        // --- HISTORIA 8: VER HISTORIAL ---

        [Test]
        public void GetHistory_Success_ReturnsList()
        {
            // ARRANGE: Usuario tiene 1 transacción
            var list = new List<PointTransaction> { 
                new PointTransaction { 
                    UserId = 1, 
                    Amount = 10, 
                    Type = TransactionType.Accumulate 
                } 
            };
            _mockTransactionRepo
                .Setup(r => r.GetByUserId(1))
                .Returns(list);

            // ACT: Obtener historial
            var result = _service.GetHistory(1);

            // ASSERT: Devuelve la transacción
            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetHistory_Empty_WhenNoData()
        {
            // ARRANGE: Sin transacciones
            _mockTransactionRepo
                .Setup(r => r.GetByUserId(1))
                .Returns(new List<PointTransaction>());

            // ACT: Obtener historial
            var result = _service.GetHistory(1);

            // ASSERT: Lista vacía
            Assert.That(result, Is.Empty);
        }

        // --- HISTORIA 9: REPORTE DE MEMBRESÍAS ---

        [Test]
        public void GetMembershipReport_ReturnsCorrectCounts()
        {
            // ARRANGE: 1 activa, 1 inactiva
            var memberships = new List<Membership> { 
                new Membership { IsActive = true }, 
                new Membership { IsActive = false } 
            };
            _mockMembershipRepo
                .Setup(r => r.GetAll())
                .Returns(memberships);

            // ACT: Obtener reporte
            var (active, inactive) = _service.GetMembershipReport();

            // ASSERT: Conteos correctos
            Assert.That(active, Is.EqualTo(1));
            Assert.That(inactive, Is.EqualTo(1));
        }

        [Test]
        public void GetMembershipReport_Empty_WhenNoData()
        {
            // ARRANGE: Sin membresías
            _mockMembershipRepo
                .Setup(r => r.GetAll())
                .Returns(new List<Membership>());

            // ACT: Obtener reporte
            var (active, inactive) = _service.GetMembershipReport();

            // ASSERT: (0, 0)
            Assert.That(active, Is.EqualTo(0));
            Assert.That(inactive, Is.EqualTo(0));
        }

        // --- HISTORIA 10: REPORTE DE PUNTOS ---

        [Test]
        public void GetPointsReport_ReturnsSums()
        {
            // ARRANGE: Transacciones mixtas
            var trans = new List<PointTransaction> {
                new PointTransaction { Amount = 100, Type = TransactionType.Accumulate },
                new PointTransaction { Amount = 40, Type = TransactionType.Redeem }
            };
            _mockTransactionRepo
                .Setup(r => r.GetAll())
                .Returns(trans);

            // ACT: Obtener reporte
            var (accumulated, redeemed) = _service.GetPointsReport();

            // ASSERT: Sumas correctas
            Assert.That(accumulated, Is.EqualTo(100));
            Assert.That(redeemed, Is.EqualTo(40));
        }

        [Test]
        public void GetPointsReport_Empty_WhenNoData()
        {
            // ARRANGE: Sin transacciones
            _mockTransactionRepo
                .Setup(r => r.GetAll())
                .Returns(new List<PointTransaction>());

            // ACT: Obtener reporte
            var (accumulated, redeemed) = _service.GetPointsReport();

            // ASSERT: (0, 0)
            Assert.That(accumulated, Is.EqualTo(0));
            Assert.That(redeemed, Is.EqualTo(0));
        }
    }
}