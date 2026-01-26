API RESTful desarrollada en ASP.NET Core que gestiona Personas y Pedidos, implementando autenticación segura con Identity + JWT + Refresh Tokens, arquitectura basada en principios SOLID, manejo global de excepciones y mapeo DTO ↔ Entity mediante métodos de extensión.

Objetivo del proyecto
Construir una API robusta, segura y escalable, aplicando buenas prácticas reales de backend orientadas a entornos productivos, no solo a ejemplos académicos.



Stack Tecnológico & Arquitectura:

El proyecto está estructurado bajo un patrón de N-Capas, garantizando el desacoplamiento y la escalabilidad:

Capa de Controladores (API):

Gestión de endpoints RESTful.
Validación de modelos y manejo de códigos de estado HTTP.
Implementación de políticas de autorización con Identity y JWT.

Capa de Servicios (Business Logic):

Orquestación de la lógica de negocio (procesamiento de pedidos y cálculos de gastos).
Uso de Métodos de Extensión para un mapeo de DTOs de alto rendimiento.

Implementación de la lógica del Refresh Token para sesiones persistentes.
Cálculo del Top 5 de personas con mayor gasto en los últimos 30 días.

Capa de Repositorios (Data Access):

Abstracción de Entity Framework Core para el acceso a datos.
Consultas optimizadas mediante LINQ (uso de AsNoTracking e Include).
Manejo de la persistencia de entidades de Personas y Pedidos.

Componentes Transversales:

Global Exception Handling: Middleware centralizado para capturar errores y estandarizar respuestas.
SOLID Principles: Estricto cumplimiento para facilitar el mantenimiento y las pruebas.
Identity & Security: Autenticación robusta basada en roles y gestión de tokens


🔄 Mapeo Eficiente (DTOs)
En lugar de usar librerías pesadas, este proyecto utiliza Extension Methods de C#.

