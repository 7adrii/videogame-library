<div align="center">
  <h1>🎮 Videogame Library API</h1>
  <p>
    <strong>API RESTful para gestión de biblioteca de videojuegos, estudios, géneros, consolas y personajes</strong>
  </p>
  
</div>

Una API REST desarrollada en **.NET 8** conectada a **Microsoft SQL Server** y orquestada con **Docker Compose**, acompañada de un cliente web contenerizado en **Nginx** para consumir sus endpoints.

---

## 📋 Descripción

**Videogame Library** es una API RESTful diseñada para administrar un catálogo de videojuegos y sus entidades relacionadas: estudios desarrolladores, géneros, consolas y personajes.

El proyecto implementa una arquitectura multicapa con separación de responsabilidades (**Controllers**, **Service**, **Repository**, **DTOs** y **Models**), validación de entrada mediante Data Annotations y reglas de negocio, manejo controlado de excepciones HTTP (`200`, `201`, `204`, `400`, `404`, `500`), consultas con filtros/ordenaciones mediante LINQ y endpoints estadísticos.

---

## ✨ Características

- 🎮 **Gestión CRUD Completa:** Endpoints para administrar `Estudio`, `Genero`, `Consola`, `Videojuego` y `Personaje`.
- 🔍 **Búsqueda, Filtros y Ordenación:** Filtrado por nombre y nota mínima de Metacritic, y ordenación ascendente/descendente por Metacritic o precio.
- 🔗 **Consultas Relacionadas:** Obtención de videojuegos filtrados por estudio o por género.
- 📊 **Endpoints Estadísticos:** Cálculo de la nota media de Metacritic y del precio máximo registrado.
- 🛡️ **DTOs Separados y Validaciones:** Uso de carpeta `DTOs/` independiente de `Models/` para validar y limpiar las peticiones `POST` y `PUT`, junto con bloques `try / catch` en los controladores.
- 🌐 **Cliente Web Contenerizado:** Interfaz HTML + JavaScript servida con Nginx que consume la API (con CORS habilitado).
- 🐳 **Docker Listo:** Orquestación completa (`db`, `api` y `cliente`) con `docker-compose.yml` y publicación de la imagen de la API en Docker Hub.

---

## 🛠️ Tecnologías Utilizadas

- **.NET 8** - Framework principal para la API REST.
- **Microsoft.Data.SqlClient (6.0.0)** - Conexión y ejecución de consultas parametrizadas contra SQL Server.
- **Microsoft SQL Server 2022** - Base de datos relacional contenerizada.
- **LINQ** - Filtrado, ordenación y cálculo de estadísticas sobre colecciones.
- **Swagger** - Documentación interactiva y pruebas de la API.
- **Docker & Docker Compose** - Contenerización y orquestación de servicios.
- **Nginx + HTML/JS** - Servidor web ligero para el cliente frontend.

---

## 📦 Requisitos Previos

Antes de comenzar, asegúrate de tener instalado:

- **Docker** y **Docker Compose** (Docker Desktop en Windows/Mac).
- **Extensión SQL Server (`mssql`)** de VS Code o cualquier cliente SQL (para ejecutar `db/init.sql` la primera vez).

---

## 🚀 Instalación y Ejecución con Docker

**1. Clona el Repositorio**

```bash
git clone https://github.com/7adrii/videogame-library.git
cd videogame-library
```

**2. Levanta los Contenedores con Docker Compose**

```bash
docker compose up -d
```

Esto iniciará los tres servicios con los siguientes puertos configurados en el equipo anfitrión:

| Servicio | Contenedor / Tecnología | Puerto Host | Puerto Interno | URL |
| -------- | ----------------------- | ----------- | -------------- | --- |
| **API** | .NET 8 Web API | `9002` | `8080` | `http://localhost:9002/swagger` |
| **Base de Datos** | SQL Server 2022 | `2009` | `1433` | `localhost,2009` |
| **Cliente Web** | Nginx + HTML/JS | `8085` | `80` | `http://localhost:8085` |

**3. Inicializa la Base de Datos (solo la primera vez)**

1. Conéctate a SQL Server en `localhost`, puerto **`2009`**, usuario **`sa`** y contraseña **`A123456b!`** (marcando *Trust server certificate*).
2. Ejecuta el script [`db/init.sql`](db/init.sql) para crear la base de datos `videogames`, sus tablas y los datos iniciales.

**4. Accede a la Aplicación**

- ✅ **Swagger UI (API):** `http://localhost:9002/swagger`
- ✅ **Cliente Web:** `http://localhost:8085`

---

## 📡 API Endpoints Principales

Puedes probar todos los endpoints desde Swagger o importando la colección de Postman (`videogame-library.postman_collection.json`).

### 🎮 Videojuegos (`/api/Videojuego`)

| Método | Endpoint | Descripción |
| ------ | -------- | ----------- |
| GET | `/api/Videojuego` | Listar todos los videojuegos |
| GET | `/api/Videojuego/{id}` | Obtener un videojuego por su ID |
| POST | `/api/Videojuego` | Crear un nuevo videojuego (usa `VideojuegoDTO`) |
| PUT | `/api/Videojuego/{id}` | Actualizar un videojuego existente |
| DELETE | `/api/Videojuego/{id}` | Eliminar un videojuego |
| GET | `/api/Videojuego/buscar` | Filtrar por `nombre`, `metacriticMin` y ordenar con `sortBy` (`metacritic` \| `precio`) y `order` (`asc` \| `desc`) |
| GET | `/api/Videojuego/estudio/{estudioId}` | Obtener los videojuegos de un estudio concreto |
| GET | `/api/Videojuego/genero/{generoId}` | Obtener los videojuegos de un género concreto |
| GET | `/api/Videojuego/estadisticas/media-metacritic` | Obtener la nota media de Metacritic |
| GET | `/api/Videojuego/estadisticas/precio-maximo` | Obtener el precio máximo de salida |

### 📚 Resto de Entidades (CRUD Completo)

| Recurso | Endpoint Base | DTO de Entrada | Descripción |
| ------- | ------------- | -------------- | ----------- |
| **Estudios** | `/api/Estudio` | `EstudioDTO` | Gestión de estudios desarrolladores |
| **Géneros** | `/api/Genero` | `GeneroDTO` | Gestión de géneros de videojuegos |
| **Consolas** | `/api/Consola` | `ConsolaDTO` | Gestión de consolas |
| **Personajes** | `/api/Personaje` | `PersonajeDTO` | Gestión de personajes asociados a videojuegos |

---

## 📁 Estructura del Proyecto

```text
videogame-library/
├── client/                          # Cliente web contenerizado
│   ├── Dockerfile                   # Imagen Nginx para servir el frontend
│   └── index.html                   # Interfaz HTML + JS (fetch a la API)
├── Controllers/                     # Controladores RESTful (rutas HTTP y try/catch)
│   ├── ConsolaController.cs
│   ├── EstudioController.cs
│   ├── GeneroController.cs
│   ├── PersonajeController.cs
│   └── VideojuegoController.cs
├── db/                              # Script de base de datos
│   └── init.sql                     # Creación de BD, tablas, FKs y datos iniciales
├── DTOs/                            # Objetos de entrada y validaciones
│   ├── ConsolaDTO.cs
│   ├── EstudioDTO.cs
│   ├── GeneroDTO.cs
│   ├── PersonajeDTO.cs
│   └── VideojuegoDTO.cs
├── Models/                          # Entidades del dominio
│   ├── Consola.cs
│   ├── Estudio.cs
│   ├── Genero.cs
│   ├── Personaje.cs
│   └── Videojuego.cs
├── Repository/                      # Acceso a datos con Microsoft.Data.SqlClient
│   ├── ConsolaRepository.cs / IConsolaRepository.cs
│   ├── EstudioRepository.cs / IEstudioRepository.cs
│   ├── GeneroRepository.cs / IGeneroRepository.cs
│   ├── PersonajeRepository.cs / IPersonajeRepository.cs
│   └── VideojuegoRepository.cs / IVideojuegoRepository.cs
├── Service/                         # Lógica de negocio, validaciones, filtros y estadísticas
│   ├── ConsolaService.cs / IConsolaService.cs
│   ├── EstudioService.cs / IEstudioService.cs
│   ├── GeneroService.cs / IGeneroService.cs
│   ├── PersonajeService.cs / IPersonajeService.cs
│   └── VideojuegoService.cs / IVideojuegoService.cs
├── .dockerignore                    # Archivos excluidos al construir la imagen Docker
├── appsettings.json                 # Configuración y cadena de conexión local
├── docker-compose.yml               # Orquestación de db, api y cliente
├── Dockerfile                       # Build multi-stage de la API en .NET 8
├── Program.cs                       # Inyección de dependencias, CORS y Swagger
└── README.md
```

---

## 🏗️ Arquitectura Multicapa

El proyecto sigue una arquitectura por capas bien definida:

1. **Controllers (`Controllers/`)**: Reciben las peticiones HTTP, validan el DTO de entrada, llaman al Service y devuelven el código de estado adecuado (`200`, `201`, `204`, `400`, `404`, `500`).
2. **Services (`Service/`)**: Contienen las validaciones de negocio, los filtros/ordenaciones con LINQ y las estadísticas.
3. **Repositories (`Repository/`)**: Única capa que interactúa con SQL Server mediante `SqlConnection` y consultas SQL parametrizadas.
4. **DTOs (`DTOs/`) & Models (`Models/`)**: Separación clara entre los modelos de datos y los objetos de entrada expuestos en la API.

---

## 👤 Autor

<table align="center">
  <tr>
    <td align="center">
      <a href="https://github.com/7adrii">
        <img src="https://github.com/7adrii.png" width="100px;" style="border-radius: 50%" alt="Avatar Adrian"/><br />
        <sub><b>Adrián</b></sub>
      </a><br />
    </td>
  </tr>
</table>

🏆 **Créditos**

Proyecto desarrollado como **Actividad de Aprendizaje 1 (1ª Evaluación)** de **Desarrollo Web en Entorno Servidor** — 2º DAW, Centro San Valero (Curso 2026-2027).