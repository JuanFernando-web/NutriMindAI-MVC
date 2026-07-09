# NutriMind AI — Aplicación Web MVC

Proyecto **ASP.NET Core 8 MVC** generado a partir del diseño de la app móvil "NutriMind AI" (Figma), replicando sus 9 módulos funcionales:

| Módulo MVC | Controller | Funcionalidad |
|---|---|---|
| Autenticar Usuario | `AccountController` | Inicio de sesión y control de acceso (Identity) |
| Registrar Usuario | `AccountController` | Registro de nuevos usuarios (CRUD) |
| Gestionar Perfil | `PerfilController` | Visualización y edición de perfil |
| Planificar Alimentación | `PlanAlimenticioController` | CRUD de planes alimenticios (desayuno/almuerzo/cena) |
| Registrar Consumo Alimenticio | `ComidaController` | Búsqueda y registro de alimentos consumidos |
| Monitorear Nutrición | `HomeController`, `CaloriasController` | Dashboard de calorías y objetivo diario |
| Analizar Progreso | `ProgresoController` | Gráficas de calorías y macronutrientes (Chart.js) |
| Generar Recomendaciones | `RecomendacionesController` | Sugerencias nutricionales |
| Administrar Configuración | `PerfilController` | Preferencias del usuario |

## Tecnologías
- ASP.NET Core 8 MVC
- Entity Framework Core 8 + SQL Server (LocalDB por defecto)
- ASP.NET Core Identity (autenticación real con cookies)
- Chart.js (CDN) para las gráficas de progreso

## Diseño de interfaz (versión web de escritorio)

La interfaz fue rediseñada para escritorio siguiendo la arquitectura de información propuesta:

- **Sidebar izquierdo fijo**: logo + navegación (Inicio, Plan Alimenticio, Mi Progreso, Recomendaciones IA, Mi Perfil).
- **Top bar**: título de la sección + saludo al usuario + notificaciones + avatar.
- **Dashboard (Inicio)**: 3 columnas — Accesorios Rápidos/Resumen de Hoy/vista previa de Progreso (izquierda), Resumen Diario de Calorías (centro), Tu Objetivo Diario (derecha).
- **Plan Alimenticio**: vista dividida (split view) — plan del día a la izquierda, buscador/registro de alimentos a la derecha, sin cambiar de página.
- **Mi Progreso**: gráficos de barras y pastel expandidos lado a lado, filtros por Semana/Mes/Año, y tabla de historial de peso/altura.
- **Mi Perfil**: tarjeta fija con foto/datos + pestañas internas (Objetivos, Notificaciones y Alertas, Seguridad y Cuenta).
- **Login / Registro**: pantalla dividida 50/50 (marca a la izquierda, formulario a la derecha); el registro usa un formulario de dos columnas.
- En pantallas angostas (menú), el sidebar se oculta y aparece una barra de navegación inferior como respaldo (responsive).

## Roles y Panel de Administración

El sistema usa **ASP.NET Core Identity Roles** (tabla `AspNetRoles`) con dos roles definidos en `Models/RolUsuario.cs`: `Usuario` y `Administrador`.

- Todo usuario que se registra desde `/Account/Register` recibe automáticamente el rol **Usuario**.
- Al arrancar la aplicación por primera vez, `SeedData.cs` crea ambos roles y una cuenta de **Administrador** por defecto:
  - **Correo:** `admin@nutrimind.ai`
  - **Contraseña:** `Admin123!`

  ⚠️ Cambia esta contraseña (o crea tu propio admin y elimina este por defecto) antes de usar el proyecto en producción.

**Endpoints exclusivos del Administrador** (`AdminController`, protegidos con `[Authorize(Roles = "Administrador")]`):
- `GET /Admin/Usuarios` — lista global de usuarios registrados, con rol y estado.
- `POST /Admin/HabilitarDeshabilitarUsuario` — habilita/deshabilita una cuenta (un usuario deshabilitado no puede iniciar sesión).
- `GET /Admin/Alimentos` — catálogo oficial (global) de alimentos.
- `GET/POST /Admin/AlimentoCrear`, `GET/POST /Admin/AlimentoEditar/{id}`, `POST /Admin/AlimentoEliminar/{id}` — CRUD completo del catálogo global.

El enlace **"Administración"** solo aparece en el sidebar si el usuario autenticado tiene el rol Administrador.

## Favoritos y Mis Comidas

- **Favoritos**: tabla intermedia `AlimentosFavoritos` (`Models/AlimentoFavorito.cs`) que asocia `UsuarioId` + `AlimentoId`. Endpoints en `ComidaController`:
  - `POST /Comida/AgregarFavorito` — marca un alimento como favorito.
  - `POST /Comida/QuitarFavorito` — lo quita de favoritos.
  - La pestaña **Favoritos** en "Registrar Comida" llama automáticamente a la lista filtrada por el usuario autenticado.
- **Mis Comidas** (alimentos personalizados): el modelo `Alimento` tiene un campo `UsuarioId` nullable — `null` significa alimento global (catálogo oficial), con valor significa alimento privado de ese usuario.
  - `GET/POST /Comida/CrearPersonalizado` — crea un alimento propio (no aparece para otros usuarios).
  - `POST /Comida/EliminarPersonalizado` — elimina un alimento propio.
  - La pestaña **Mis comidas** lista únicamente los alimentos donde `UsuarioId == usuarioAutenticadoId`.

## Cómo abrir el proyecto en Visual Studio 2022

1. Descomprime este proyecto en tu equipo.
2. Abre **Visual Studio 2022** → *Abrir un proyecto o solución* → selecciona `NutriMindAI.sln`.
3. Verifica que tengas instalada la carga de trabajo **"Desarrollo web y ASP.NET"** (Visual Studio Installer).
4. Restaura los paquetes NuGet: Visual Studio lo hace automáticamente al abrir; si no, clic derecho en la solución → **Restaurar paquetes NuGet**.

## Configurar la base de datos

El proyecto usa **SQL Server LocalDB** (incluido con Visual Studio) por defecto. La cadena de conexión está en `appsettings.json`:

```
Server=(localdb)\mssqllocaldb;Database=NutriMindAI;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Si prefieres usar tu propio SQL Server, reemplaza esa cadena por la tuya.

### Crear la base de datos con migraciones

Abre la **Consola del Administrador de Paquetes** (Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes) y ejecuta:

```powershell
Add-Migration InicialNutriMind
Update-Database
```

> **Si ya habías corrido una migración antes de este cambio** (roles, favoritos, alimentos personalizados, `Activo`), necesitas generar una migración adicional para que EF Core actualice el esquema:
> ```powershell
> Add-Migration AgregarRolesFavoritosYAlimentosPersonalizados
> Update-Database
> ```

Esto crea la base de datos `NutriMindAI` con las tablas de Identity (usuarios y roles), la tabla `AlimentosFavoritos`, el campo `UsuarioId` en `Alimentos`, y todas las demás tablas del dominio. Al ejecutar la aplicación por primera vez, `SeedData.cs` aplica las migraciones automáticamente, crea los roles y el usuario Administrador, y precarga el catálogo de alimentos y recomendaciones que aparecen en el diseño.

> Alternativa por terminal (si tienes el SDK de .NET instalado):
> ```
> dotnet ef migrations add InicialNutriMind
> dotnet ef database update
> ```
> Puede que necesites instalar la herramienta: `dotnet tool install --global dotnet-ef`

## Ejecutar la aplicación

Presiona **F5** (o el botón ▶ "https") en Visual Studio 2022. Se abrirá el navegador en la pantalla de bienvenida (`/Account/Welcome`).

1. Regístrate con un correo y contraseña (mínimo 6 caracteres).
2. Serás dirigido automáticamente al dashboard principal.
3. Explora: Plan Alimenticio, Registrar Comida, Recomendaciones IA, Mi Progreso y Mi Perfil, tal como en el diseño original.

## Estructura del proyecto

```
NutriMindAI/
├── Controllers/       Lógica de cada módulo MVC
├── Models/             Entidades EF Core (Alimento, PlanAlimenticio, ConsumoDiario, etc.)
├── Models/ViewModels/  Modelos específicos para cada vista
├── Data/                ApplicationDbContext + SeedData
├── Views/                Vistas Razor (.cshtml) fieles al diseño Figma
└── wwwroot/              CSS (tema verde NutriMind), JS e imágenes
```

## Notas
- El diseño visual (colores, tarjetas redondeadas, barra inferior Menú/Progreso/Perfil) fue tomado directamente de las capturas de Figma proporcionadas.
- Las imágenes de alimentos usan marcadores de posición (`.food-thumb`); puedes reemplazarlas por fotos reales en `wwwroot/images/` y actualizar `ImagenUrl` en `SeedData.cs`.
- La validación de formularios de Login/Registro incluye tanto validación de servidor (Data Annotations) como de cliente (jQuery Validation vía CDN).
