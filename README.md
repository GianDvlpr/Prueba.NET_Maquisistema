# Solucion - Desafio Tecnico Maquisistema

Este proyecto contiene mi propuesta para el desafio de gestion de productos solicitado por Maquisistema, desarrollado con la ultima version de .NET Core.

## Arquitectura y Patrones de Diseño

El proyecto ha sido estructurado siguiendo los principios de Clean Architecture para garantizar un codigo limpio, mantenible y desacoplado. He organizado la solucion en las siguientes capas:

- **Api:** Contiene los controladores y la configuracion de los servicios y middlewares.
- **Application:** Implementa la logica de negocio a traves del patron CQRS utilizando MediatR. Cada operacion tiene su propio manejador independiente. Ademas, las validaciones se realizan de manera fluida con FluentValidation.
- **Domain:** Define las entidades de negocio centrales, como el Producto.
- **Infrastructure:** Gestiona el acceso a datos mediante Entity Framework Core con SQLite y la comunicacion con servicios externos.

### Patrones principales utilizados:
- **CQRS:** Para separar las operaciones de lectura y escritura.
- **Mediator Pattern:** Para desacoplar los controladores de la logica de los casos de uso.
- **Repository Pattern:** Para abstraer la persistencia de datos.
- **TDD:** Se ha incluido un proyecto de pruebas unitarias para validar los handlers principales.

## Como ejecutar el proyecto localmente

Para poner en marcha la solucion, se requiere tener instalado el SDK de .NET 9.

1.  Clonar el repositorio desde GitHub.
2.  Desde una terminal, navegar hasta la carpeta del proyecto API: `src/Maquisistema.Products.Api`.
3.  Ejecutar el comando: `dotnet run`.
    - La base de datos SQLite (archivo products.db) se creara y configurara automaticamente en el primer inicio.
4.  Una vez iniciado, acceder a la documentacion interactiva en: `http://localhost:5000/swagger`.

Para ejecutar las pruebas unitarias, situarse en la raiz de la solucion y correr el comando `dotnet test`.

## Informacion adicional importante

- **Caching:** Los estados del producto se almacenan en una cache en memoria con una expiracion de 5 minutos, tal como se solicitaba.
- **External Discount:** He implementado un cliente HttpClient que simula la consulta a un servicio externo para obtener el porcentaje de descuento basado en el ID del producto.
- **Logs:** Se ha configurado un middleware que registra automaticamente el tiempo de respuesta de cada peticion en el archivo `request-log.txt`.
