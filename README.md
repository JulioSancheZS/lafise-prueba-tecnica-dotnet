# Prueba Técnica - API de Banca .NET 8

## Descripción
Este proyecto es una API de banca que permite a los usuarios manejar sus cuentas bancarias. La API implementa las siguientes funcionalidades:


1. Crear perfil del cliente.
2. Crear cuenta bancaria.
3. Consultar saldo de una cuenta específica.
4. Registrar transacciones (depósito y retiro).
5. Consultar historial de transacciones y saldo final.

---

##  Estructura del Repositorio

Este repositorio contiene **dos proyectos principales**, organizados de la siguiente manera



###  **BankApi**
Proyecto principal de la solución.  
Aquí se encuentra la **API desarrollada en .NET 8**, incluyendo toda la lógica solicitada en la prueba técnica: controladores, servicios, entidades, repositorios y configuración del DbContext.

---

###  **BankApi.Test**
Proyecto independiente destinado a **pruebas unitarias** utilizando **xUnit**.  Incluye los tests que solicita la prueba.

---

## Tecnologías
- .NET 8
- ASP.NET Web API
- SQLite 
- xUnit
- Entity Framework Core
- Visual Studio 2022

---

## Requisitos
- Visual Studio 2022
- .NET 8 SDK
- SQLite

---

## Abrir y ejecutar el proyecto

1. Clonar el repositorio:
```bash
git clone https://github.com/JulioSancheZS/lafise-prueba-tecnica-dotnet.git
````

2. Abrir el proyecto:

   * Abrir **Visual Studio 2022**.
   * Seleccionar **Abrir un proyecto o solución** y navegar hasta el archivo `.sln` del repositorio.

3. Configurar la base de datos SQLite

   El proyecto utiliza **SQLite** como motor de base de datos y **Entity Framework Core** para manejar el esquema.

   El archivo `bank.db` ya está incluido dentro del proyecto, por lo que **la API funciona sin necesidad de ejecutar migraciones manualmente**.

   Solo es necesario ejecutar migraciones si no esta el archivo `bank.db`:

   * Abrir la **Consola del Administrador de Paquetes** en Visual Studio y ejecutar:

     ```
     Update-Database
     ```


4. Ejecutar la API:

   * Seleccionar el proyecto principal como proyecto de inicio.
   * Presionar **F5** o hacer clic en **Iniciar depuración**.

---

## Endpoints Principales

| Método | Ruta                                      | Descripción                          |
| ------ | ----------------------------------------- | ------------------------------------     |
| POST   | /api/PerfilCliente                        | Crear perfil de cliente                |
| GET    | /api/PerfilCliente                        | Consultar Clientes                      |
| POST   | /api/CuentaBancaria                       | Crear cuenta bancaria                   |
| GET    | /api/CuentaBancaria                       | Consultar todas las cuentas                |
| GET    | /api/CuentaBancaria/{numeroCuenta}saldo   | Consultar saldo por Número de cuenta                     |
| POST   | /api/Transaccion/Retiro                   | Retiro de saldo                          |
| POST   | /api/Transaccion/Deposito                 | Deposito a cuenta                        |
| GET    | /api/Transaccion/{numeroCuenta}resumen    | Consultar historial de transacciones por número de cuenta |

---

## Pruebas Unitarias

El proyecto incluye pruebas unitarias para:

* Creación de cuentas bancarias.
* Operaciones de depósito y retiro.
* Aplicación de intereses al saldo de la cuenta.
* Consulta de saldo
* Resumen de transacciones.

Para ejecutar las pruebas en Visual Studio 2022:

1. Abrir el **Explorador de Pruebas** (Test Explorer).
2. Ejecutar **Todas las pruebas**.

---

## Buenas prácticas implementadas

* Inyección de dependencias para servicios y repositorios.
* Manejo de excepciones para operaciones inválidas.
* Principios SOLID aplicados.
* Código limpio y estructurado en capas:

  * Controllers
  * Data (DbContext)
  * DTOs
  * Models
  * Services
  * Repositories
  * Utils

---

## Observaciones

* Los retiros sin saldo suficiente son rechazados con un mensaje de error.
* Cada transacción incluye: ID, tipo (depósito/retiro), monto y saldo después de la operación.
* Recomiendo usar **Postman** o **Swagger** para probar los endpoints de la API.

---


#  **Detalles por Endpoint**

---

##  1. Crear Perfil de Cliente

### **POST /api/PerfilCliente**

###  Body (JSON)

```json
{
  "nombre": "Julio Sanchez",
  "fechaNacimiento": "1995-09-23T00:00:00",
  "sexo": "Masculino",
  "ingresos": 31200.00
}
```

###  Respuesta (200 OK)

```json
{
  "id": 1,
  "nombre": "Julio Serrano",
  "fechaNacimiento": "1995-09-23T00:00:00",
  "sexo": "Masculino",
  "ingresos": 31200
}
```

---

##  2. Consultar Clientes

### **GET /api/PerfilCliente**

###  Respuesta (200 OK)

```json
[
  {
    "id": 1,
    "nombre": "Julio Sanchez",
    "fechaNacimiento": "1995-09-23T00:00:00",
    "sexo": "Masculino",
    "ingresos": 31200
  }
]
```

---

##  3. Crear Cuenta Bancaria

### **POST /api/CuentaBancaria**

###  Body (JSON)

```json
{
  "saldoInicial": 500.00,
  "clienteId": 1
}
```

###  Respuesta (200 OK)

```json
{
  "id": 1,
  "numeroCuenta": "923723961",
  "saldoInicial": 5000,
  "saldoActual": 5000,
  "clienteId": 2
}
```

---

##  4. Consultar Todas las cuentas

### **GET /api/CuentaBancaria**

###  Respuesta (200 OK)

```json
[
  {
    "id": 1,
    "numeroCuenta": "572018249",
    "saldoInicial": 20000,
    "saldoActual": 19700,
    "nombreCliente": "Julio Sanchez",
    "clienteId": 1
  },
  {
    "id": 2,
    "numeroCuenta": "176500550",
    "saldoInicial": 2000,
    "saldoActual": 2100,
    "nombreCliente": "Julio Serrano",
    "clienteId": 2
  },
  {
    "id": 3,
    "numeroCuenta": "923723961",
    "saldoInicial": 5000,
    "saldoActual": 5000,
    "nombreCliente": "Julio Serrano",
    "clienteId": 2
  }
]
```

---

##  5. Consultar Saldo

### **GET /api/CuentaBancaria/\{numeroCuenta\}/saldo**

###  Respuesta (200 OK)

```json
{
  "id": 2,
  "numeroCuenta": "176500550",
  "saldoActual": 2000
}
```

---

##  6. Depósito

### **POST /api/Transaccion/deposito**

###  Body (JSON)

```json
{
  "numCuenta": "176500550",
  "monto": 200.00
}
```

###  Respuesta (200 OK)

```json
{
  "id": 5,
  "tipo": "Deposito",
  "monto": 200,
  "fecha": "2025-12-11T13:28:33.0895265-06:00",
  "saldoDespues": 2200
}
```

###  Errores posibles

| Código | Descripción                       |
| ------ | --------------------------------- |
| 400    | "El monto debe ser mayor a cero." |
| 400    | "Cuenta no encontrada."           |

---

##  7. Retiro

### **POST /api/Transaccion/retiro**

### ✔ Body (JSON)

```json
{
  "numCuenta": "176500550",
  "monto": 100.00
}
```

### ✔ Respuesta (200 OK)

```json
{
  "id": 6,
  "tipo": "Retiro",
  "monto": 100,
  "fecha": "2025-12-11T13:34:57.0898205-06:00",
  "saldoDespues": 2100
}
```

###  Errores posibles

| Código | Descripción                                     |
| ------ | ----------------------------------------------- |
| 400    | "El monto debe ser mayor a cero."               |
| 400    | "Cuenta no encontrada."                         |
| 400    | "Fondos insuficientes para realizar el retiro." |

---

##  8. Historial de Transacciones

### **GET /api/Transaccion/\{numeroCuenta\}/resumen**

###  Respuesta (200 OK)

```json
{
  "numeroCuenta": "176500550",
  "saldoFinal": 2100,
  "transacciones": [
    {
      "id": 5,
      "tipo": "Deposito",
      "monto": 200,
      "fecha": "2025-12-11T13:28:33.0895265",
      "saldoDespues": 2200
    },
    {
      "id": 6,
      "tipo": "Retiro",
      "monto": 100,
      "fecha": "2025-12-11T13:34:57.0898205",
      "saldoDespues": 2100
    }
  ]
}
```

