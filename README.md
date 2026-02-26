# Sistema de Gestión de Membresías con Puntos

Proyecto universitario de Calidad de Software. Implementa un sistema de membresías con acumulación y redención de puntos, 10 historias de usuario, 20+ pruebas unitarias con NUnit y Moq, e interfaz de consola con login por roles.

**Deadline:** Lunes, 2 de marzo de 2026

---

## 🎯 Historias de Usuario

| # | Descripción                | Rol       | Método |
|---|----------------------------|-----|--------|
| 1 | Registrar nueva membresía  | Admin | `RegisterMembership()` |
| 2 | Activar/Desactivar membresía | Admin | `SetMembershipStatus()` |
| 3 | Consultar estado de membresía | Usuario | `IsMembershipActive()` |
| 4 | Acumular puntos por uso | Usuario | `AccumulatePoints()` |
| 5 | Redimir puntos por beneficio | Usuario | `RedeemPoints()` |
| 6 | Definir regla de acumulación | Admin | `PointsPerUse` |
| 7 | Definir regla de redención | Admin | `CostPerBenefit` |
| 8 | Ver historial de movimientos | Usuario | `GetHistory()` |
| 9 | Reporte de membresías | Admin | `GetMembershipReport()` |
| 10 | Reporte de puntos | Admin | `GetPointsReport()` |

---

## 🏗️ Estructura del Proyecto

```
proyectoCalidad01/
├── src/
│   ├── MembershipSystem/       # Librería principal
│   │   ├── Entities/
│   │   ├── Repositories/
│   │   └── MembershipService.cs
│   └── ConsoleApp/             # Interfaz de consola con login
├── tests/
│   └── MembershipSystem.Tests/ # Suite de pruebas unitarias
└── ProyectoCalidad.sln
```

---

## 🚀 Comandos

```powershell
# Compilar
dotnet build

# Ejecutar pruebas
dotnet test

# Ejecutar aplicación
dotnet run --project src/ConsoleApp
```

---

## 🔐 Login y Roles

Al iniciar la aplicación se presenta un login donde se elige el rol:

- **Administrador:** registrar membresías, configurar reglas, generar reportes.
- **Usuario:** acumular/redimir puntos, consultar estado y ver historial.

---

## 🧪 Pruebas Unitarias

- Patrón **AAA** (Arrange, Act, Assert) en todos los tests.
- **Mocking** completo con Moq sobre `IMembershipRepository` e `ITransactionRepository`.
- 2 casos por historia: éxito y fallo.
- **Resultado:** ✅ 100% tests pasando.

---

## 🧩 Arquitectura

Patrón **Repository + Inyección de Dependencias**, que permite desacoplamiento y fácil testabilidad.

---

## ⚙️ Requisitos

- .NET SDK 8.0 o superior
- NUnit 4.1.0 / Moq 4.20.70

---

