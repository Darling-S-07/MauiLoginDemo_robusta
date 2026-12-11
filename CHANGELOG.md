# Changelog

Todas las versiones notables de **Conecta MAUI** se documentan en este archivo.
El formato sigue aproximadamente [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/),
y el proyecto usa versionado `MAJOR.MINOR.PATCH` (`ApplicationDisplayVersion`) junto con
un entero incremental (`ApplicationVersion`) para cada build.

## [1.0.0] - 2026-12-11

### Agregado
- **Conectividad**: `ConnectivityService` envuelve `Connectivity.Current.NetworkAccess` y
  se suscribe a `ConnectivityChanged` para notificar cambios de red en tiempo real a toda
  la app desde un único punto (Singleton).
- **Banner "Sin conexión"**: aparece/desaparece automáticamente en `LoginPage` y
  `ProfilePage` según el estado real de la red, sin necesidad de recargar la pantalla.
- **Manejo de errores de comunicación**: `AuthService` distingue y traduce a mensajes
  claros los casos `HttpRequestException` (servidor inalcanzable), `TaskCanceledException`
  (timeout de 15s) y códigos de respuesta HTTP distintos de 2xx.
- **Botón Reintentar**: visible en `LoginPage` y `ProfilePage` ante cualquier error de
  red/servidor, permitiendo reintentar la operación sin reiniciar la app.
- **Notificaciones**:
  - Snackbar de bienvenida al iniciar sesión correctamente (`CommunityToolkit.Maui`).
  - Toast al restablecerse la conexión a internet.
  - Notificación local del sistema operativo al completar el login
    (`Plugin.LocalNotification`), visible incluso si el usuario cambia de app.
- **Permiso de notificaciones en Android 13+**: solicitud en runtime desde
  `MainActivity.OnCreate` (`POST_NOTIFICATIONS`).
- **Ícono de la app**: generado a partir del SVG "nube de API" provisto por el equipo.
- **Nombre y versión de la app**: `ApplicationTitle` = "Conecta MAUI",
  `ApplicationId` = `com.companyname.conectamaui`.

### Cambiado
- `AuthService` ahora requiere `ConnectivityService` por inyección de dependencias y
  verifica conectividad **antes** de disparar cualquier solicitud HTTP.
- `LoginPage` y `ProfilePage` reciben `ConnectivityService` por constructor y gestionan
  su suscripción al evento en `OnAppearing`/`OnDisappearing` para evitar fugas de memoria.

### Dependencias
- `CommunityToolkit.Maui` 9.1.0
- `Plugin.LocalNotification` 14.1.2

### Pruebas documentadas
- Con internet (login exitoso + notificación).
- Sin internet (bloqueo antes de la solicitud + banner en tiempo real).
- Error de servidor / timeout (credenciales inválidas vs. timeout de red, cada uno con
  su mensaje y comportamiento de Reintentar correspondiente).

### Problemas conocidos corregidos durante el desarrollo
- `Plugin.LocalNotification` 11.1.4 no es compatible con `net10.0-android`; se actualizó
  a 14.1.2.
- La API del plugin cambió `NotificationTime` (propiedad plana) por `Schedule.NotifyTime`
  (objeto anidado) a partir de la v6; el código quedó alineado con la API actual.
- El punto de entrada correcto en .NET MAUI es `LocalNotificationCenter.Current`, no
  `NotificationCenter.Current` (este último pertenece a versiones antiguas/Xamarin.Forms).

---

## [Unreleased]

### Por considerar en próximas versiones
- Reintentos automáticos con backoff exponencial en `AuthService`.
- Pruebas unitarias automatizadas para `ConnectivityService` y `AuthService`
  (actualmente las 3 pruebas están documentadas manualmente en el README).
- Soporte de notificaciones push remotas además de las locales.
