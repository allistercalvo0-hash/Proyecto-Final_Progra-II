# Sistema de Gestión de Productos y Ventas

Aplicación de escritorio desarrollada en C# con Windows Forms y SQL Server para administrar productos, clientes y registrar ventas de un comercio.

**Curso:** ISB-13 Programación II  
**Universidad:** Universidad Internacional San Isidro Labrador (UISIL)  
**Profesor:** Ing. Joshua Granados Loría  
**Estudiante:** Allister Sail Barrantes Calvo  
**Proyecto final:** Defensa del 8 de diciembre de 2026

---

## 1. Descripción del proyecto

El sistema de Gestión de Productos y Ventas permite administrar la información de productos y clientes, así como registrar ventas mediante una interfaz gráfica.

La aplicación almacena la información en una base de datos relacional de SQL Server. Además, incorpora validaciones para evitar datos incorrectos, cálculos automáticos de subtotales y totales, y mensajes para informar al usuario sobre las operaciones realizadas.

## 2. Tecnologías utilizadas

- Lenguaje de programación: C#.
- Interfaz gráfica: Windows Forms.
- Entorno de desarrollo: Visual Studio.
- Base de datos: Microsoft SQL Server.
- Gestor de base de datos: SQL Server Management Studio (SSMS).
- Acceso a datos: ADO.NET mediante Microsoft.Data.SqlClient.
- Control de versiones: Git y GitHub.

## 3. Requisitos para ejecutar el sistema

- Sistema operativo Windows 10 u 11.
- Visual Studio con soporte para Windows Forms.
- .NET compatible con el proyecto.
- Microsoft SQL Server Express o una instancia compatible.
- SQL Server Management Studio (SSMS).

## 4. Instalación y configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server.
3. Abrir el archivo `GestionProductosVentas.sql`.
4. Ejecutar el script completo para crear la base de datos, las tablas y los registros de ejemplo.
5. Verificar que se haya creado la base de datos `GestionProductosVentas`.
6. Comprobar que existan las siguientes tablas:
   - Categorias
   - Productos
   - Clientes
   - Ventas
   - DetalleVenta

## 5. Configuración de la conexión

La cadena de conexión se encuentra en:

`Datos/Conexion.cs`

La configuración utilizada es:

- Servidor: `.\SQLEXPRESS`
- Base de datos: `GestionProductosVentas`
- Autenticación: Windows Authentication.

Si se utiliza otra instancia de SQL Server, se debe modificar el nombre del servidor en la cadena de conexión.

## 6. Cómo ejecutar el proyecto

1. Abrir Visual Studio.
2. Seleccionar la solución `Proyecto Final_Progra II.slnx`.
3. Esperar a que se cargue el proyecto.
4. Verificar que la conexión a la base de datos esté correctamente configurada.
5. Compilar la solución utilizando `Ctrl + Shift + B`.
6. Ejecutar el sistema con `F5`.

## 7. Estructura del proyecto

El sistema está organizado mediante programación por capas:

- **Datos:** contiene las clases responsables de la conexión y las operaciones con la base de datos.
- **Logica:** contiene las entidades, propiedades, métodos y reglas de negocio.
- **Presentacion:** contiene los formularios y la interfaz gráfica del sistema.
- **Documentacion:** contiene el manual de usuario, el manual técnico y el diagrama de la base de datos.

Entre los archivos principales se encuentran:

- `Program.cs`: punto de inicio de la aplicación.
- `Conexion.cs`: administra la conexión con SQL Server.
- `FrmPrincipal`: menú principal.
- `FrmProductos`: gestión de productos.
- `FrmClientes`: gestión de clientes.
- `FrmVentas`: registro de ventas.

## 8. Funcionalidades principales

### Gestión de productos
- Registrar productos.
- Consultar productos.
- Buscar productos.
- Modificar productos.
- Eliminar productos.
- Administrar categorías y existencias.

### Gestión de clientes
- Registrar clientes.
- Consultar clientes.
- Buscar clientes.
- Modificar clientes.
- Eliminar clientes.

### Registro de ventas
- Seleccionar un cliente.
- Seleccionar productos.
- Indicar cantidades.
- Agregar y quitar productos del detalle.
- Calcular subtotales y total.
- Registrar ventas.
- Actualizar las existencias de los productos vendidos.

## 9. Validaciones y programación orientada a objetos

El proyecto incorpora:

- Validación de campos obligatorios.
- Validación de valores numéricos y cantidades.
- Control de códigos y cédulas duplicadas.
- Validaciones visuales mediante ErrorProvider.
- Mensajes informativos mediante MessageBox.
- Encapsulamiento mediante propiedades.
- Herencia: la clase `Cliente` hereda de `Persona`.
- Métodos para realizar cálculos y operaciones del sistema.

## 10. Credenciales de acceso

El sistema no requiere inicio de sesión ni contraseña para acceder a sus formularios.

La conexión con SQL Server utiliza autenticación de Windows.

## 11. Documentación del proyecto

La carpeta `Documentacion` contiene los siguientes documentos:

- Manual de Usuario.
- Manual Técnico.
- Diagrama de la base de datos.

Estos documentos explican el funcionamiento, la estructura y la configuración del sistema.

## 12. Herramientas de inteligencia artificial

Se utilizó ChatGPT (OpenAI) como herramienta de apoyo para resolver dudas conceptuales, comprender errores de programación, apoyar la depuración y elaborar borradores de documentación.

Se reviso, se adaptó y se verificó el contenido utilizado, además de realizar pruebas del sistema.

## 13. Licencia y uso académico

Este proyecto fue desarrollado con fines académicos para el curso ISB-13 Programación II de la Universidad Internacional San Isidro Labrador (UISIL).

**Autor:** Allister Sail Barrantes Calvo.
