# Aldea Amigos - Web de Eventos

Proyecto base en ASP.NET Core MVC (.NET 8) con Bootstrap para una web de eventos con reservas.

## Estado actual

- Estructura MVC creada y funcional.
- Home personalizada con secciones: hero, listado de eventos y formulario de reserva.
- Seccion de imagen corporativa creada con los dos PDF integrados en la Home.
- Estilos base personalizados en CSS.
- Configuracion inicial de cadena de conexion para fase de persistencia.

## Tecnologias

- .NET 8
- ASP.NET Core MVC
- Bootstrap 5

## Ejecutar en local

1. Restaurar y compilar:

   dotnet build

2. Ejecutar la aplicacion:

   dotnet run

3. Abrir en navegador la URL que muestre la consola.

## Siguiente fase (BD reservas)

- Crear entidades: Evento, Reserva y Cliente (si aplica).
- Configurar Entity Framework Core con SQL Server.
- Crear migraciones y base de datos.
- Guardar reservas desde formulario.

## Azure (objetivo de despliegue)

- Publicar en Azure App Service.
- Configurar Azure SQL Database.
- Mover cadena de conexion a secretos/configuracion de Azure.

## Publicar gratis en Render (modo prueba)

Este proyecto ya incluye archivo `render.yaml` para despliegue rapido.

### 1) Subir proyecto a GitHub

1. Crea un repositorio en GitHub.
2. Sube este proyecto completo.

### 2) Crear servicio en Render

1. Entra en Render y pulsa "New +" > "Blueprint".
2. Conecta tu cuenta de GitHub.
3. Selecciona el repositorio de este proyecto.
4. Render detectara `render.yaml` y creara el servicio web automaticamente.

### 3) Esperar despliegue

- Render ejecutara:
   - Build: `dotnet publish "aldea amigos.csproj" -c Release -o out`
   - Start: `dotnet "out/aldea amigos.dll" --urls http://0.0.0.0:$PORT`
- Al finalizar te dara una URL publica tipo `https://tu-servicio.onrender.com`.

### 4) Variables de entorno recomendadas en Render

- `ASPNETCORE_ENVIRONMENT=Production` (ya definida en `render.yaml`).
- `PORT` la inyecta Render automaticamente.

Si luego conectamos SQL para reservas, anadiremos en Render la cadena `ConnectionStrings__DefaultConnection`.

### 5) Probar las dos variantes de diseno

- Fiesta: `https://tu-servicio.onrender.com/Home/Fiesta`
- Profesional: `https://tu-servicio.onrender.com/Home/Profesional`

Notas del plan gratis:

- El servicio puede "dormirse" por inactividad.
- El primer acceso tras dormir puede tardar unos segundos.

## Si en local aparece "no compila"

Puede pasar si tienes `dotnet run` activo y luego lanzas `dotnet build` en paralelo.
En ese caso, para validar compilacion sin parar la app, usa:

`dotnet publish "./aldea amigos.csproj" -c Release -o ./out-render-check`

## Recursos visuales

Se han detectado dos PDFs en la raiz del proyecto para tomar como referencia de diseno/logo:

- aldea_magica_final.pdf
- a496b7c7-9508-410f-9df1-dc644bd17a97.pdf

Estos recursos ya se sirven en web desde `wwwroot/assets/brand` y se muestran en la seccion de marca de la portada.
Para integrar el logo en cabecera y favicon de forma optima en la siguiente iteracion, conviene exportarlos tambien a PNG o SVG.
