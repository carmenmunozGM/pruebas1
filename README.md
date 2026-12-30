# Agenda GM

Aplicación de escritorio para Windows construida con **.NET MAUI Blazor Hybrid**. Es el cliente (frontend) del **Proyecto SPEC** y consume la API **APIProyectoSPEC**.

> El proyecto se llama `pruebas1`, pero la aplicación se publica como **Agenda GM**.

## Funcionalidades

- Inicio de sesión (usuario y contraseña, o entrada directa desde la Red GM)
- **Calendario:** vistas diaria y semanal; tareas, subtareas, eventos y reglas de recurrencia
- **Plan de trabajo**
- **Autoevaluación**
- **Minutas** con historial
- **Dashboard** de tareas, autoevaluaciones, órdenes de trabajo y servicio al cliente
- **Configuración:**
  - Personalización (vista vertical, horizontal o cuadrícula)
  - Apariencia (modo claro/oscuro)
  - Directorio, administrar agendas, asignar clientes, ver agendas
  - Reportes, días inhábiles, perfiles, ficha de puesto
- **Archivo permanente** y **archivo institucional** (carpetas y archivos en SharePoint a través de la API)
- **Actualización automática** con Velopack

## Tecnologías

- .NET 8 MAUI – Blazor Hybrid (`BlazorWebView`)
- Plataforma: Windows (`net8.0-windows10.0.19041.0`)
- Blazored.LocalStorage, Newtonsoft.Json
- Bootstrap + CSS propio con temas
- Flatpickr (selector de fechas)
- Velopack (auto-actualizaciones)

## Requisitos

- .NET SDK **8.0.422** (fijado en `global.json`)
- Workload de MAUI:

  ```bash
  dotnet workload install maui
  ```

- Windows 10 versión 1809 (10.0.17763) o superior
- Visual Studio 2022 con la carga de trabajo **Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET**
- **APIProyectoSPEC** en ejecución

## Configuración de la API

En `pruebas1/MauiProgram.cs`, cambia `BaseAddress` según el ambiente:

```csharp
//BaseAddress = new Uri("https://redgm.site:9096/")  // PRODUCCIÓN
BaseAddress = new Uri("http://localhost:5231/")       // LOCAL
//BaseAddress = new Uri("https://redgm.site:9097/")  // PRUEBAS
```

> ⚠️ **Antes de publicar** deja activa solo la de **PRODUCCIÓN**. Si se publica con `localhost`, la app no podrá iniciar sesión en ningún equipo excepto en el del desarrollador.

## Ejecución

**Desde Visual Studio:** abre `pruebas1.sln`, selecciona **Windows Machine** y presiona **F5**.

**Desde la terminal:**

```bash
dotnet build pruebas1/pruebas1.csproj -t:Run -f net8.0-windows10.0.19041.0
```

## Estructura

```
pruebas1/
├── pruebas1.sln
└── pruebas1/
    ├── Components/
    │   ├── DTOs/
    │   ├── Layout/          # MainLayout, LoginLayout, NavMenu
    │   ├── Models/
    │   ├── Pages/           # Calendario, Semanal, Dia2, Plantrabajo, Autoevaluacion, Minuta...
    │   │   └── Configuracion/
    │   └── UI/              # Button, Card, Input, Select, Table, SearchBar...
    ├── Entidades/
    ├── Servicios/           # Servicios HTTP, estado de usuario, tema, Updater
    ├── Platforms/
    ├── Releases/            # Paquetes que genera vpk pack
    ├── Resources/
    ├── wwwroot/             # index.html, css, js, imágenes
    └── MauiProgram.cs
```

## Actualizaciones automáticas

`Servicios/Updater.cs` usa Velopack. Las versiones se publican en `https://redgm.site:9096/AgendaGM` (carpeta `C:\inetpub\AgendaGMUpdates` del servidor).

1. Unos segundos después de abrir la app (`Platforms/Windows/App.xaml.cs`), busca si hay una versión nueva.
2. Si la hay, muestra el aviso **"Actualización disponible"** con la versión y un botón **Aceptar**.
3. Al aceptar, se abre una pantalla con la versión y una barra de progreso de la descarga.
4. Al terminar, la app se cierra, Velopack instala la nueva versión y la vuelve a abrir (regresa al login).

Notas:

- Si la descarga falla, la app avisa y lo vuelve a intentar la próxima vez que se abra.
- Sin internet, la app abre normal.
- Solo busca al abrirse: quien la tenga abierta cuando se publique, recibirá la actualización al cerrarla y volver a abrirla.
- Desde Visual Studio no busca actualizaciones, porque la app no está instalada con Velopack.

## Publicación a producción

### Requisito (solo la primera vez)

Instala `vpk` con la misma versión que el paquete Velopack del proyecto (hoy `0.0.1298`):

```powershell
dotnet tool install -g vpk --version 0.0.1298
```

### 1. Preparar la versión

1. En `pruebas1/MauiProgram.cs`, deja activa **solo** la `BaseAddress` de **PRODUCCIÓN**.
2. En `pruebas1/pruebas1.csproj`, bloque `<!-- Velopack versioning -->`, sube `Version`, `AssemblyVersion` y `FileVersion` (las tres iguales).
   La versión debe ser **mayor** que la publicada, que puedes ver en https://redgm.site:9096/AgendaGM/releases.win.json
3. Guarda todo.

### 2. Publicar y empaquetar

Abre PowerShell o la terminal de Visual Studio y ejecuta todo en la **misma ventana**.

1. Entra a la carpeta del proyecto (donde está `pruebas1.csproj`):

   ```powershell
   cd C:\Users\0360\source\repos\pruebas1\pruebas1
   ```

2. Escribe la versión, la misma del `.csproj`. Se usa en los pasos siguientes; si cierras la ventana, vuelve a escribirla:

   ```powershell
   $version = "1.3.3"
   ```

3. Comprueba la URL de la API. La línea **sin** `//` debe ser la de PRODUCCIÓN:

   ```powershell
   Select-String -Path .\MauiProgram.cs -Pattern "BaseAddress"
   ```

4. Borra la publicación anterior para que no se mezclen archivos:

   ```powershell
   Remove-Item ".\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish" -Recurse -Force -ErrorAction SilentlyContinue
   ```

5. Publica:

   ```powershell
   dotnet publish .\pruebas1.csproj -c Release -f net8.0-windows10.0.19041.0 -r win-x64 --self-contained true -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
   ```

6. Comprueba que el `.exe` tenga la versión correcta. Si no coincide con `$version`, revisa el `.csproj` y vuelve al paso 4:

   ```powershell
   (Get-Item ".\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\pruebas1.exe").VersionInfo.FileVersion
   ```

7. Descarga la última versión publicada en el servidor. Así el delta y el historial de versiones se generan a partir de ella, aunque publiques desde otro equipo:

   ```powershell
   vpk download http --url https://redgm.site:9096/AgendaGM --outputDir .\Releases
   ```

8. Empaqueta con Velopack:

   ```powershell
   vpk pack --packId AgendaGM --packVersion $version --packDir ".\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish" --mainExe pruebas1.exe --packTitle "Agenda GM" --outputDir ".\Releases"
   ```

Si todo sale bien, los archivos de la nueva versión quedan en `pruebas1\Releases`.

### 3. Subir al servidor

1. Entra al servidor por escritorio remoto.
2. Abre `C:\inetpub\AgendaGMUpdates`.
3. Pega estos 7 archivos de `Releases`, **reemplazando** los que ya existan:
   - `AgendaGM-<versión>-full.nupkg`
   - `AgendaGM-<versión>-delta.nupkg`
   - `releases.win.json`
   - `assets.win.json`
   - `RELEASES`
   - `AgendaGM-win-Setup.exe`
   - `AgendaGM-win-Portable.zip`

   No borres los `.nupkg` de versiones anteriores.
4. En IIS, reinicia el sitio **APIProyectoSPEC**.
5. Abre https://redgm.site:9096/AgendaGM/releases.win.json en el navegador. La primera `"Version"` debe ser la nueva.

Listo: cada equipo recibirá el aviso de actualización la próxima vez que abra la app.
