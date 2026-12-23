# Prácticas de ASP.NET MVC

Dos aplicaciones web de curso en C# conectadas a SQL Server. Cada una usa una forma distinta de acceder a los datos.

## Tecnologías
C#, ASP.NET MVC (.NET Framework 4.7.2), Entity Framework y SQL Server.

## Proyectos

| Carpeta | Qué hace | Scripts |
|---|---|---|
| `mascotas` | Registra y lista clientes y sus mascotas con Entity Framework | `CREATE_DATABASE_Practica2_Mascotas.sql` |
| `reservas-hotel` | Registra y lista reservas de hotel con procedimientos almacenados | `Caso1.sql`, `ProcedimientosAlmacenados.sql` |

## Cómo ejecutarlos
1. Ejecutar los scripts del proyecto en SQL Server.
2. En `Web.config`, cambiar el servidor y `CAMBIAR_CLAVE` en la cadena de conexión.
3. Abrir la solución en Visual Studio, restaurar los paquetes NuGet y ejecutar.

## Alcance
Son prácticas de registro y consulta. No están pensadas para producción.
