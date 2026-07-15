\# Sistema de Becas - Windows Forms (C#)

\## Autor

\- \*\*Nombre:\*\* \[Cristian Navas]

\- \*\*NIE:\*\* \[20253469]

\## ️ Tecnologías Utilizadas

\- \*\*Lenguaje:\*\* C#

\- \*\*Framework:\*\* .NET Framework 4.7.2

\- \*\*Base de Datos:\*\* SQL Server

\- \*\*IDE:\*\* Visual Studio Community 2022

\## Instalación y Ejecución

\### 1. Configurar la Base de Datos

1\. Abre SQL Server Management Studio.

2\. Ejecuta el script `database/QUERYBD.sql` para crear las tablas.

\### 2. Configurar la Conexión

1\. Abre el proyecto `becas.sln` en Visual Studio.

2\. Abre el archivo `App.config`.

3\. Verifica que la cadena de conexión apunte a la instancia de SQL Server.

\### 3. Ejecutar el Proyecto

1\. Presiona \*\*F5\*\* o hacer clic en el botón \*\*Iniciar\*\* en Visual Studio.

2\. Se abrirá el formulario de registro de aspirantes.

\# Sistema de Becas - PHP + MySQL

\## Tecnologías Utilizadas

\- \*\*Lenguaje:\*\* PHP 8.2

\- \*\*Base de Datos:\*\* MySQL 8.0

\- \*\*Editor de Código:\*\* Visual Studio Code (VSC)

\- \*\*Gestor de BD:\*\* MySQL Workbench

\## Requisitos Previos

\- PHP 8.2 o superior instalado y configurado en el PATH.

\- MySQL 8.0 corriendo en el puerto 3306.

\- Navegador web moderno (Chrome, Edge, Firefox).

\## Instalación y Ejecución

\### 1. Configurar la Base de Datos

1\. Abre MySQL Workbench y conéctate a tu instancia local.

2\. Ejecuta el script `database/becas\_DB.sql` para crear la base de datos `becas\_DB`.

\### 2. Configurar la Conexión PHP

1\. Abre la carpeta del proyecto en VS Code.

2\. Abre el archivo `config.php`.

3\. Asegúrate de que las credenciales coincidan con el servidor MySQL:

&#x20; ```php

&#x20; define('DB_HOST', 'localhost');

&#x20; define('DB_NAME', 'becas');

&#x20; define('DB_USER', 'root');

&#x20; define('DB_PASS', 'avila123');
