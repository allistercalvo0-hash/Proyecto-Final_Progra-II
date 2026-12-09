# **Sistema de Gestión de Productos y Ventas**

Aplicación de escritorio desarrollada en C\# con Windows Forms y SQL Server para administrar productos, clientes y registrar ventas de un comercio.

**Curso:** ISB-13 Programación II  
 **Universidad:** Universidad Internacional San Isidro Labrador (UISIL)  
 **Profesor:** Ing. Joshua Granados Loría  
 **Estudiante:** Allister Sail Barrantes Calvo  
 **Proyecto final:** Defensa del 8 de diciembre de 2026

---

## **1\. Descripción del proyecto**

El sistema de Gestión de Productos y Ventas permite administrar la información de productos y clientes, así como registrar ventas mediante una interfaz gráfica.

La aplicación almacena la información en una base de datos relacional de SQL Server. Además, incorpora validaciones para evitar datos incorrectos, cálculos automáticos de subtotales y totales, y mensajes para informar al usuario sobre las operaciones realizadas.

## **2\. Tecnologías utilizadas**

* Lenguaje de programación: C\#.  
* Interfaz gráfica: Windows Forms.  
* Entorno de desarrollo: Visual Studio.  
* Plataforma: .NET 10\.  
* Base de datos: Microsoft SQL Server.  
* Gestor de base de datos: SQL Server Management Studio (SSMS).  
* Acceso a datos: ADO.NET mediante Microsoft.Data.SqlClient.  
* Control de versiones: Git y GitHub.

## **3\. Herramientas adicionales utilizadas**

Ninguna biblioteca ni herramienta adicional aparte de las vistas en clase.

## **4\. Requisitos para ejecutar el sistema**

* Sistema operativo Windows 10 u 11\.  
* Visual Studio con soporte para Windows Forms.  
* .NET 10\.  
* Microsoft SQL Server Express o una instancia compatible.  
* SQL Server Management Studio (SSMS).

## **5\. Instalación y configuración de la base de datos**

1. Abrir SQL Server Management Studio.  
2. Conectarse a la instancia de SQL Server.  
3. Abrir el archivo `BaseDatos/GestionProductosVentas.sql`.  
4. Ejecutar el script completo para crear la base de datos, las tablas y los registros de ejemplo.  
5. Verificar que se haya creado la base de datos `GestionProductosVentas`.  
6. Comprobar que existan las siguientes tablas:  
   * Categorias  
   * Productos  
   * Clientes  
   * Ventas  
   * DetalleVenta

## **6\. Configuración de la conexión**

La cadena de conexión se encuentra en:

`Datos/Conexion.cs`

La configuración utilizada es:

* Servidor: `.\SQLEXPRESS`  
* Base de datos: `GestionProductosVentas`  
* Autenticación: Windows Authentication.

Si se utiliza otra instancia de SQL Server, se debe modificar el nombre del servidor en la cadena de conexión.

## **7\. Cómo ejecutar el proyecto**

1. Clonar el repositorio: `git clone https://github.com/allistercalvo0-hash/Proyecto-Final_Progra-II.git`  
2. Abrir Visual Studio.  
3. Seleccionar la solución `Proyecto Final_Progra II.slnx`.  
4. Esperar a que se cargue el proyecto.  
5. Verificar que la conexión a la base de datos esté correctamente configurada.  
6. Compilar la solución utilizando `Ctrl + Shift + B`.  
7. Ejecutar el sistema con `F5`.

## **8\. Estructura del proyecto**

El sistema está organizado mediante programación por capas:

* **Datos:** contiene las clases responsables de la conexión y las operaciones con la base de datos.  
* **Lógica:** contiene las entidades, propiedades, métodos y reglas de negocio.  
* **Presentación:** contiene los formularios y la interfaz gráfica del sistema.  
* **BaseDatos:** contiene el script SQL de creación de la base de datos y los datos de prueba.  
* **Documentación:** contiene el manual de usuario, el manual técnico y el diagrama de la base de datos.

Entre los archivos principales se encuentran:

* `Program.cs`: punto de inicio de la aplicación.  
* `Conexion.cs`: administra la conexión con SQL Server.  
* `FrmPrincipal`: menú principal.  
* `FrmProductos`: gestión de productos.  
* `FrmClientes`: gestión de clientes.  
* `FrmVentas`: registro de ventas.

## **9\. Funcionalidades principales**

### **Gestión de productos**

* Registrar productos.  
* Consultar productos.  
* Buscar productos.  
* Modificar productos.  
* Eliminar productos.  
* Administrar categorías y existencias.

### **Gestión de clientes**

* Registrar clientes.  
* Consultar clientes.  
* Buscar clientes.  
* Modificar clientes.  
* Eliminar clientes.

### **Registro de ventas**

* Seleccionar un cliente.  
* Seleccionar productos.  
* Indicar cantidades.  
* Agregar y quitar productos del detalle.  
* Calcular subtotales y total.  
* Registrar ventas.  
* Actualizar las existencias de los productos vendidos.

## **10\. Validaciones y programación orientada a objetos**

El proyecto incorpora:

* Validación de campos obligatorios.  
* Validación de valores numéricos y cantidades.  
* Control de códigos y cédulas duplicadas.  
* Validaciones visuales mediante ErrorProvider.  
* Mensajes informativos mediante MessageBox.  
* Encapsulamiento mediante propiedades.  
* Herencia: la clase `Cliente` hereda de `Persona`.  
* Métodos para realizar cálculos y operaciones del sistema.

## **11\. Credenciales de acceso**

El sistema no requiere inicio de sesión ni contraseña para acceder a sus formularios.

La conexión con SQL Server utiliza autenticación de Windows.

## **12\. Documentación del proyecto**

La carpeta `Documentación` contiene los siguientes documentos:

* Manual de Usuario.  
* Manual Técnico.  
* Diagrama de la base de datos.

Estos documentos explican el funcionamiento, la estructura y la configuración del sistema.

## **13\. Declaración del uso de inteligencia artificial generativa**

* **Herramientas utilizadas:** Claude (Anthropic) y ChatGPT (OpenAI).  
* **Para qué se utilizaron:** resolver dudas conceptuales, comprender errores de programación, apoyar la depuración, revisar los requisitos de entrega y elaborar borradores de la documentación.  
* **Partes del proyecto apoyadas:** la documentación (manual técnico, manual de usuario y README) y la depuración de errores.  
* **Modificaciones y validaciones del estudiante:** se revisó, adaptó y verificó todo el contenido, se probó el sistema y el estudiante puede explicar el código y la documentación presentados.

El estudiante es responsable de todo el código y la documentación entregados.

## **14\. Licencia y uso académico**

Este proyecto fue desarrollado con fines académicos para el curso ISB-13 Programación II de la Universidad Internacional San Isidro Labrador (UISIL).

**Autor:** Allister Sail Barrantes Calvo.

