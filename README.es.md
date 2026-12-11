# WallpaperControl

**WallpaperControl es una aplicación gratuita y de código abierto para el escritorio de Windows**: fondos de imagen y vídeo, transiciones animadas, modo Visitante, widgets personalizables, organización de programas, información, notificaciones y productividad. Una aplicación Android opcional controla el PC por la red local.

**Sitio oficial:** [https://wallpapercontrol.nightmahr.de/](https://wallpapercontrol.nightmahr.de/)

[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [日本語](README.ja.md)

<a id="downloads"></a>

## Versiones actuales y descargas

**Windows: 2.8.2 · Android Remote: 1.1.7**

[Lanzamiento en GitHub](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2) · [Instalador Windows x64](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe) · [APK Android 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [Sumas SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt) · [Manifiesto](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json) · [Notas de versión](docs/release-notes-2.8.2.md)

El instalador de Windows **no está firmado**. Windows puede mostrar un aviso de editor o SmartScreen. Las sumas SHA-256 verifican la integridad, pero no sustituyen una firma del editor. Android 1.1.7 no ha cambiado; su APK sigue en el lanzamiento anterior porque no se necesita una nueva compilación Android.

<a id="new"></a>

## Novedades de 2.8.2

- [Notas](#notes): **Intervalo desde la finalización** para repeticiones personalizadas por días, semanas, meses o años. La próxima fecha se calcula desde el día real en que marcas la nota; el calendario fijo sigue siendo el predeterminado.
- [Lanzador rápido](#launcher): añadir, mover, crear carpetas y convertir entre carpeta y widget es más rápido gracias a menos validaciones redundantes. Se conservan las copias completas, la integridad y la protección de recuperación.
- Preparación del lanzador más rápida antes de la ventana principal. Los tiempos reales dependen del perfil y del sistema.
- Los cinco README y enlaces actualizados a 2.8.2; Android Remote sigue en 1.1.7.

<a id="contents"></a>

## Contenido

- [Versiones actuales y descargas](#downloads)
- [Novedades de 2.8.2](#new)
- [Presentación de fondos y transiciones](#wallpaper)
- [Fondos de vídeo](#video)
- [Modo Visitante](#visitor)
- [Widgets de escritorio](#widgets)
- [Lanzador rápido 2.0](#launcher)
- [Android Remote](#android)
- [Estadísticas](#statistics)
- [Integración con Windows y atajos](#windows)
- [Notificaciones](#notifications)
- [Requisitos](#requirements)
- [Instalación y actualización](#install)
- [Protección de datos y recuperación del lanzador](#recovery)
- [Privacidad](#privacy)
- [Idiomas](#languages)
- [Desarrollo y documentación](#development)
- [Licencia](#license)

<a id="wallpaper"></a>

## Presentación de fondos y transiciones

Elige una carpeta local de imágenes, intervalo, orden aleatorio y modo de presentación de Windows. La programación se alinea con el reloj; avanzar manualmente no la reinicia. Pausa/reanuda o fija el fondo actual. Abre la imagen o su carpeta con la aplicación o el gestor de archivos predeterminado. Se detectan cambios externos.

Las transiciones aparecen detrás de los iconos: barrido, deslizamiento, fundido, zoom, división, cortina o aleatorio. Configura duración y, cuando corresponda, dirección o acercamiento/alejamiento. Aleatorio elige efecto y variantes en cada cambio. Las imágenes admiten centrado, mosaico, estirado, ajuste, relleno y extensión entre pantallas. Historial y descarte: [Integración con Windows](#windows).

<a id="fullscreen"></a>

### Pausa a pantalla completa

Wallpaper Control puede reducir automáticamente la actividad en segundo
plano mientras haya una aplicación a pantalla completa.

-   Detecta aplicaciones a pantalla completa en todos los monitores
    conectados
-   Pausa los cambios automáticos y las animaciones de transición
-   Suspende las actualizaciones periódicas de los widgets
-   Pospone las comprobaciones automáticas de actualizaciones
-   Utiliza una detección de salida de pantalla completa estabilizada y restaura los widgets al orden del escritorio al
    reanudar
-   Por ello, un breve Alt-Tab no reactiva inmediatamente la actividad
    pausada
-   Una presentación pausada manualmente permanece pausada al finalizar
    el modo de pantalla completa
-   La detección de pantalla completa está activada de forma
    predeterminada y puede desactivarse en Configuración

La captura del portapapeles y la vigilancia del correo continúan durante la pausa automática a pantalla completa. El portapapeles se puede pausar por separado y los avisos de correo aplazar hasta salir de pantalla completa.

<a id="video"></a>

## Fondos de vídeo

Utiliza un vídeo local MP4/H.264 como fondo del escritorio.

-   **libmpv con D3D11** es el motor Estándar y ofrece bucles
    prácticamente continuos
-   **Media Foundation / MFPlay** sigue disponible como motor de
    Compatibilidad
-   Representación Fill a pantalla completa sin distorsión
-   Repetición continua con audio opcional y volumen ajustable
-   Pausa/reanudación manual y pausa automática con aplicaciones a
    pantalla completa
-   El vídeo se muestra detrás de los iconos y widgets y admite
    **Mostrar escritorio** / **Win+D**
-   Recuperación limitada tras perder la conexión con el escritorio,
    incluidos reinicios de Explorer
-   Seleccionar Presentación de imágenes o Fondo de vídeo activa
    inmediatamente el modo
-   Un vídeo recién seleccionado comienza inmediatamente y el actual
    puede reiniciarse
-   El modo de vídeo guardado se restaura automáticamente al iniciar
-   Sin un vídeo válido permanece activo el fondo de imagen seguro
-   El runtime Estándar se valida estrictamente; si falta o está dañado,
    se usa Compatibilidad de forma visible sin cambiar la preferencia
    del usuario

El motor Estándar utiliza el runtime mínimo de libmpv incluido. Sus
bibliotecas nativas se instalan por separado del ejecutable single-file.

En modo vídeo se ocultan temporalmente los widgets de información del fondo y de siguiente fondo, porque se refieren a imágenes. Los widgets habilitados vuelven al regresar a la presentación; se conservan ajustes y posiciones.

<a id="visitor"></a>

## Modo Visitante

Selecciona una imagen, vídeo MP4 o carpeta de medios para visitantes. El modo Visitante impide que la presentación normal sustituya ese contenido y ofrece su propio widget de activación.

-   Selecciona una imagen, un vídeo MP4 o una carpeta de medios independiente
-   Controla la presentación de visitantes con pausa/reanudación, intervalo, orden aleatorio, fijación y acciones Siguiente/Anterior
-   Mantén disponible el widget de siguiente fondo si está activado y utilizas una carpeta de visitantes
-   Usa los ajustes existentes de visualización y transición sin cambiar el estado normal guardado para restaurarlo
-   Mantén deshabilitados el descarte de imágenes y el historial normal de fondos en modo Visitante
-   Copia la imagen normal actual solo si hay una carpeta de visitantes existente configurada; conserva los originales y numera los archivos si coinciden los nombres
-   Evita que los cambios habituales y la programación sustituyan los medios de visitantes
-   Mantén el modo activo al reiniciar la aplicación
-   Restaura el estado de reproducción normal anterior al desactivarlo, según los datos disponibles
-   Conserva la última imagen segura o un fotograma como fondo de Windows al salir
-   Guarda un fotograma cada 15 segundos; un cierre forzado conserva la última captura segura realizada correctamente
-   Usa un atajo configurable y un widget de escritorio personalizable
-   Oculta el título del widget para mostrar solo un interruptor compacto

<a id="widgets"></a>

## Widgets de escritorio

Activa y configura widgets en **Widgets**. Forman parte del escritorio, permiten posición/bloqueo independientes y recuerdan los ajustes. Muchos ofrecen Minimal, Clean y Glow.

La apariencia se previsualiza al cambiarla. **Guardar** la confirma; **Descartar** restaura apariencia, posición y tamaño no confirmados. **Restablecer** restablece los ajustes mostrados. **Las operaciones con datos tienen reglas propias:** creación, activación, eliminación, orden, movimiento de carpetas y conversiones del lanzador se guardan en cuanto terminan correctamente. Descartar en el diálogo exterior no las deshace. Otros gestores también guardan sus acciones explícitas sobre datos. La apariencia del lanzador sigue siendo una vista previa por widget hasta guardarla.

| Widget — enlace a su descripción |
|---|
| [Power-Widget](#power) |
| [Reloj](#clock) |
| [Sistema](#system) |
| [Tiempo](#weather) |
| [Calendario](#calendar) |
| [Página web](#web) |
| [Info del fondo](#wallpaper-info) |
| [Rastreo de paquetes](#packages) |
| [Twitch](#twitch) |
| [Notas y recordatorios](#notes) |
| [Nota fijada](#pinned-notes) |
| [PriceWatch](#pricewatch) |
| [Fuentes](#feeds) |
| [Reproducción actual](#now-playing) |
| [Portapapeles](#clipboard) |
| [Lanzador rápido](#launcher) |
| [Vigilante de correo](#email) |
| [Siguiente fondo](#next-wallpaper) |
| [Modo de visitas](#visitor) |

<a id="power"></a>

### Power-Widget

Configura instancias independientes en **Widgets → Power-Widget**. Cada botón realiza una acción: **Apagar, Suspender, Hibernar, Reiniciar, Bloquear el equipo o Cerrar sesión**. Añade, duplica, activa/desactiva o elimina botones. Título/visibilidad, posición/bloqueo, tamaño del botón/icono, colores, estilo y opacidad del fondo hasta 0 % son individuales. La vista previa sigue Guardar/Descartar; configurar o arrastrar no ejecuta acciones.

La confirmación está activa por defecto, identifica la acción y selecciona Cancelar. Un bloqueo compartido rechaza clics repetidos entre instancias. Se comprueban disponibilidad, permisos y directivas; no se habilita automáticamente la hibernación ni se sustituye una acción no disponible. Apagar/reiniciar/cerrar sesión no fuerzan el cierre de otros programas. Confirmaciones y errores quedan dentro del área de trabajo del monitor. Con título oculto, la información emergente indica la acción real incluso con otra aplicación activa; con título visible no aparece información redundante.

<a id="snapping"></a>

### Ajuste magnético

- Alinear bordes y líneas centrales o mantener separaciones de 10 píxeles
- Ajuste horizontal y vertical independientes
- Tolerancia adaptada al DPI, histéresis y guías visuales
- Mantener **Alt** al arrastrar para desactivar temporalmente el ajuste
- Opción global para activarlo o desactivarlo en Configuración

<a id="clock"></a>

### Reloj

El reloj de escritorio ofrece:

-   Visualización de horas y minutos
-   Segundos opcionales
-   Formato de fecha localizado
-   Tamaño ajustable
-   5 temas visuales seleccionables
-   Posicionamiento libre
-   Bloqueo opcional de posición

El reloj utiliza automáticamente el idioma seleccionado en Wallpaper
Control.

<a id="system"></a>

### Sistema

El widget Sistema ofrece directamente en el escritorio un resumen de la
información importante del hardware y del sistema.

Puede mostrar:

-   Uso de CPU
-   Temperatura de CPU
-   Uso de RAM
-   Uso de GPU
-   Temperatura de GPU
-   Uso de VRAM
-   Actividad de descarga de red
-   Actividad de subida de red
-   Uso de unidades

El widget incluye barras gráficas compactas y ofrece los estilos
**Minimal**, **Clean** y **Glow**.

La monitorización del hardware funciona de forma asíncrona para que las
actualizaciones de sensores no interfieran con las transiciones ni con
la respuesta de la aplicación.

Se pueden mostrar varias unidades locales seleccionadas por separado. El umbral de alerta de espacio libre es configurable (10 % por defecto) y el indicador se vuelve rojo por debajo del umbral.

<a id="weather"></a>

### Tiempo

El widget Tiempo muestra información meteorológica actual directamente
en el escritorio.

Puede mostrar:

-   Temperatura actual
-   Sensación térmica
-   Condiciones meteorológicas actuales
-   Humedad
-   Precipitación
-   Velocidad del viento
-   Previsión opcional de 3 días

Los datos meteorológicos los proporciona **Open-Meteo** y no requieren
una clave API.

La ubicación puede configurarse en Configuración y la información
meteorológica puede actualizarse automáticamente a intervalos
seleccionables.

El widget Tiempo ofrece los estilos **Minimal**, **Clean** y **Glow** y
puede colocarse y bloquearse de forma independiente.

<a id="calendar"></a>

### Calendario

El widget Calendario ofrece directamente en el escritorio un resumen
compacto de las próximas citas.

Los datos se cargan mediante fuentes **iCalendar / ICS** de solo
lectura.

Incluye:

-   Gestión individual de fuentes de calendario con nombre, color, tipo
    y estado de activación propios
-   Compatibilidad con varias fuentes de calendario ICS
-   Migración automática de las fuentes existentes al nuevo formato
-   Los eventos se muestran con el color asignado a su fuente de
    calendario
-   Citas con hora
-   Eventos de todo el día
-   Eventos recurrentes
-   Eventos de varios días
-   Los eventos de todo el día que abarcan varios días se muestran en
    cada día afectado
-   Las citas del mismo día se agrupan
-   Muestra los próximos días que realmente contienen citas
-   Se omiten los días vacíos
-   Visualización opcional de la ubicación del evento
-   Tamaño automático del widget según las citas mostradas
-   Altura máxima configurable del widget
-   Contenido del calendario desplazable al alcanzar la altura máxima
    configurada
-   Desplazamiento con la rueda del ratón, barra arrastrable y
    desplazamiento por página
-   Cabecera y pie permanecen fijos durante el desplazamiento
-   Intervalo de actualización configurable
-   Estilos **Minimal**, **Clean** y **Glow**
-   Posicionamiento y bloqueo independientes

Las direcciones ICS privadas se almacenan cifradas mediante **Windows
Data Protection API (DPAPI)** para el usuario actual de Windows.

Las URL de calendarios privados están ocultas de forma predeterminada en
la configuración y pueden mostrarse explícitamente para consultarlas o
editarlas.

Wallpaper Control solo lee las fuentes del calendario y no modifica sus
datos.

#### 🎌 Calendarios de festivos

Se pueden configurar fuentes ICS independientes como calendarios de
festivos.

Los festivos se resaltan visualmente y se colocan automáticamente antes
de las citas normales del mismo día para facilitar su identificación.

Se pueden combinar varias fuentes de calendarios normales y de festivos
en el mismo widget Calendario.

Las actualizaciones del calendario son resistentes a fallos temporales
de las fuentes. Los eventos cargados previamente permanecen visibles si
una fuente deja de estar disponible, mientras las demás continúan
actualizándose. Wallpaper Control indica cuándo los datos en caché
pueden estar desactualizados y elimina el aviso cuando todas las fuentes
configuradas vuelven a actualizarse correctamente. Los eventos en caché
se conservan durante la sesión actual.

<a id="web"></a>

### Página web

El widget Web integra directamente en el escritorio un sitio configurado
mediante **Microsoft WebView2**.

-   Dirección HTTP/HTTPS y nombre para mostrar configurados únicamente
    desde el área Widgets
-   Zoom ajustable e interacción con el sitio opcional
-   Perfil de navegador persistente para cookies y sesiones
-   Redimensionamiento libre desde todos los bordes y esquinas y
    movimiento mediante la cabecera personalizada
-   Plegado a una barra de título compacta y restauración del tamaño
    anterior sin recargas innecesarias
-   Recarga manual de la página mostrada
-   Persistencia de posición, tamaño expandido y estado plegado
-   **Bloquear posición/tamaño** y **Permitir interacción con el sitio**
    son opciones independientes
-   Estados de carga/error localizados; ventanas emergentes y descargas
    bloqueadas

WebView2 conserva cookies y sesiones en un perfil persistente; también pueden quedar credenciales. WallpaperControl no implementa su propio almacén de contraseñas. El widget admite Mostrar escritorio y la gestión de pantalla completa.

<a id="wallpaper-info"></a>

### Info del fondo

El widget compacto Información del fondo puede mostrar el nombre del
fondo actual, su número de visualizaciones y el número total de fondos
disponibles. Una segunda fila opcional añade el promedio, las
visualizaciones totales y el récord. El tamaño de fuente se ajusta entre
**10--24 px**. Se pueden ocultar extensiones y varios sufijos separados
por comas únicamente en el nombre mostrado. Los nombres largos se
acortan automáticamente. Admite **Minimal**, **Clean** y **Glow**.

<a id="packages"></a>

### Rastreo de paquetes

-   Seguimiento mediante **Ship24**
-   Añadir, renombrar, editar y eliminar envíos
-   Estado, historial de eventos y previsión de entrega disponible
-   Actualización manual y automática cada **15, 30, 60 o 120 minutos**
-   Respeta pantalla completa, suspensión/reanudación y envíos
    entregados
-   Protección contra actualizaciones simultáneas y solicitudes
    repetidas innecesarias
-   Errores claros para credenciales, cuota, límites de frecuencia y red
-   Configuración de Ship24 con prueba de conexión; la clave API se
    guarda cifrada para el usuario actual
-   La hora de última actualización refleja la última consulta correcta
    aunque el estado no cambie
-   Datos locales con copia de seguridad y recuperación frente a daños
-   Posición, bloqueo y altura máxima configurables, con estilos
    **Minimal**, **Clean** y **Glow**

#### Envíos entregados y notificaciones

Los envíos entregados se agrupan en una sección desplegable
**Entregado**, de modo que los envíos activos permanezcan visibles de
inmediato. Los elementos entregados se conservan y pueden seguir
desplegándose cuando sea necesario.

Se pueden activar notificaciones opcionales para los cambios de estado.
Al hacer clic en una notificación de paquete se abren los detalles del
envío correspondiente.

#### Amazon Logistics

Los números compatibles **DE** y **TBA** de Amazon Logistics se
reconocen localmente y no consumen consultas de Ship24. Los detalles en
directo siguen disponibles en Amazon. Pueden marcarse manualmente como
entregados y dicha marca puede revertirse.

Un envío entregado pasa al grupo de entregados después de medianoche al comienzo del día siguiente y sigue disponible allí.

<a id="twitch"></a>

### Twitch

El widget de Twitch muestra qué canales que sigues están emitiendo en
directo.

-   Conecta tu cuenta de Twitch directamente desde Wallpaper Control
-   Muestra imagen de perfil, nombre del canal, categoría, espectadores
    y duración actual de la emisión
-   Un clic en un canal lo abre en el navegador predeterminado
-   Intervalo de actualización de **1, 5, 10 o 15 minutos**
-   Las actualizaciones se alinean con minutos completos y se realiza
    una consulta inmediata al iniciar
-   Estados separados para carga, cuenta desconectada y ningún canal en
    directo
-   Notificación opcional cuando un canal seguido empieza a emitir
-   Los canales que ya están en directo al iniciar no generan avisos y
    se evitan notificaciones duplicadas
-   Las imágenes de perfil se almacenan temporalmente en memoria y usan
    una imagen alternativa si no están disponibles
-   Altura máxima configurable con desplazamiento
-   Compatible con los estilos **Minimal**, **Clean** y **Glow**

La autenticación de Twitch utiliza el flujo público de código de
dispositivo y solicita únicamente el permiso necesario para leer los
canales seguidos.

<a id="notes"></a>

### Notas y recordatorios

En **Repetición → Personalizada**, elige **Fechas fijas desde la fecha de inicio** (opción predeterminada existente) o **Intervalo desde la finalización**. La segunda calcula la próxima fecha desde el día real en que marcas la nota: siete días, completada el 10 de diciembre → 17 de diciembre. Tanto al completar antes como después se usa el día real; se conserva la hora elegida. La primera fecha sigue siendo la configurada. Una nota sin completar permanece vencida; al completarla desaparece hasta el próximo vencimiento. Los cambios y reinicios conservan la fecha calculada.

El nuevo modo requiere la versión 5 del documento de notas. Las aplicaciones anteriores rechazan ese formato en vez de tratarlo silenciosamente como calendario fijo. Conserva una copia completa antes de actualizar o volver a una versión anterior. Sin el nuevo modo se mantiene la versión existente del documento.

Crea, edita, completa, reabre y elimina tareas con título, descripción y fecha/hora opcional. Repetición: ninguna, diaria, mensual, anual o intervalo positivo de días, semanas, meses o años. En el calendario fijo se mantiene la fecha de referencia para evitar desplazamientos permanentes por fines de mes y años bisiestos; fechas/intervalos inválidos se rechazan.

Las recurrentes aparecen al vencer; las atrasadas siguen hasta completarse. Al completarlas se programa la próxima futura. Las completadas hoy se agrupan con su hora. Recordatorios al vencimiento o 5/10 minutos antes, sin robar el foco; pantalla completa los aplaza. Hay acciones de completar, cerrar y posponer; los estados persisten al reiniciar. El contenido largo se desplaza bajo una cabecera fija y la altura máxima es configurable. JSON local con copias y protección de archivos dañados. Es un gestor de tareas distinto de la [Nota fijada](#pinned-notes).

<a id="pinned-notes"></a>

### Nota fijada

Activa el creador de mensajes en **Widgets → Nota fijada** y elige **Dejar un mensaje …**. Crea varias notas independientes con escritura manuscrita, esquina doblada y chinchetas de color aleatorio. Mueve cada nota; doble clic en el papel para editar, clic en la chincheta para quitarla. Intro guarda/fija; Mayús+Intro inserta un salto. El texto se ajusta y reduce hasta un mínimo legible; el demasiado largo se rechaza, no se recorta. Mensajes, posiciones y colores persisten. La capacidad depende de las áreas de trabajo y del DPI de Windows; menos espacio no borra notas existentes. Son mensajes persistentes, no tareas con fecha.

<a id="pricewatch"></a>

### PriceWatch

- Buscar juegos y añadirlos o quitarlos de una lista persistente; carátulas y desplazamiento de títulos largos.
- Detalles redimensionables con desarrollador, editor y fecha de lanzamiento; tamaño guardado y bloqueable.
- Establecer, editar o eliminar el precio objetivo por juego.
- Siete tiendas seleccionables: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store y EA Store**.
- Hasta tres ofertas válidas más baratas en el widget y todas las tiendas seleccionadas en los detalles; precios, descuentos, enlaces y filtro de ofertas inválidas o caducadas.
- Actualización manual con conservación de precios ante fallos; comprobaciones automáticas a las **08:00 y 20:00** mientras funcionen programa y widget, recuperando comprobaciones omitidas al iniciar si es necesario.
- Notificaciones Windows al alcanzar el precio objetivo, con supresión persistente de duplicados; vigilancia y avisos configurables por separado.
- Historial de **7, 30 y 90 días**, filtros de tiendas independientes del gráfico, curvas suavizadas, colores, leyenda, línea de precio objetivo y detalles de puntos mediante información emergente o teclado.
- Distinción entre precios históricos suministrados, observaciones locales y último precio registrado; almacenamiento adicional en SQLite.
- Estilos **Minimal**, **Clean**, **Glow** y adaptación a distintos DPI.

<a id="feeds"></a>

### Fuentes

- Fuentes RSS y Atom con imágenes y vista previa de artículos
- Gestión de varias fuentes; mostrar una fuente o todas juntas
- Vista de lista, destacar el primer elemento o mostrar solo títulos
- Filtros de día, semana, mes o todas las entradas
- Intervalos de actualización configurables y notificaciones opcionales por fuente, indicadas con una campana en la administración

<a id="now-playing"></a>

### Reproducción actual

- Carátula, título, artista, álbum y progreso de sesiones multimedia compatibles de Windows
- Anterior, reproducir/pausar y siguiente; selección automática o manual de fuente
- Control opcional del volumen del sistema mediante la rueda del ratón
- Reconocimiento de carátulas y nombres legibles de aplicaciones en lugar de identificadores técnicos
- Vista estable al cambiar de pista; espera de cinco segundos antes de ocultarse si desaparece una sesión
- Con la ocultación sin sesión activada, los errores multimedia también desaparecen a los cinco segundos; una nueva sesión vuelve a mostrar el widget

<a id="clipboard"></a>

### Portapapeles

- Conservar 5, 10, 20 o 50 textos **solo en RAM**; el historial de texto se borra al desactivar el widget o salir
- Capturar imágenes compatibles del portapapeles, incluidas capturas con Impr. Pant. o Win + Mayús + S
- Mostrar miniaturas proporcionales junto al texto; pulsar para volver a copiar el original sin pegarlo automáticamente
- Copiar sin cambiar la posición en el historial; ver el texto completo, borrar entradas o vaciar el historial
- Guardar capturas localmente como PNG sin pérdida, independientes de su origen
- Elegir 10, 20 o 50 capturas y una duración de 1 hora, 24 horas, 7 días o hasta el borrado manual
- Captura y conservación tras reiniciar activadas por defecto: **20 imágenes durante 24 horas**; ambas opciones se pueden desactivar
- Limpieza automática de capturas caducadas o sobrantes; borrar una captura elimina también su archivo
- La pausa manual detiene textos e imágenes; al reanudar no se importan cambios hechos durante la pausa
- La captura continúa durante la pausa automática a pantalla completa; el widget sigue disponible con otros diálogos abiertos
- Respeta los indicadores de privacidad compatibles de Windows; no reconoce contraseñas de forma fiable

<a id="email"></a>

### Vigilante de correo

Activa el widget, configura una cuenta IMAP, añade reglas y guarda. La prueba de conexión permite comprobar los ajustes antes de iniciar la vigilancia.

- Conexión segura mediante TLS (normalmente puerto 993) o STARTTLS (puerto 143); los puertos estándar cambian con la selección, los personalizados se conservan
- Filtrar por dirección completa, dominio exacto del remitente (con o sin `@`) y/o texto del asunto; las reglas de dominio no incluyen subdominios
- Remitente y asunto de una misma regla deben coincidir; cualquier regla activa coincidente puede generar un aviso
- Mostrar remitente, asunto, hora de recepción y vista previa opcional de texto sin formato, con desplazamiento
- Mantener los avisos hasta cerrarlos u ocultarlos automáticamente; aplazarlos a pantalla completa sin detener la vigilancia
- Elegir Magical, Premium, Fanfare o ningún sonido y escucharlo con **Vista previa**
- Seleccionar programas de correo detectados, con el predeterminado de Windows marcado, o buscar otro ejecutable
- **Abrir buzón** activa una ventana existente cuando es posible o inicia el programa; sin programa seleccionado puede usarse una dirección HTTPS de correo web opcional
- No se exige una dirección web; dejar ambos destinos vacíos oculta el enlace
- Acceso mediante contraseña/contraseña de aplicación; no incluye OAuth ni vigilancia de varias cuentas

El acceso es de solo lectura: no marca mensajes como leídos, ni los mueve o elimina. Usa el nombre oficial del servidor del proveedor y un certificado válido. Las credenciales están protegidas para tu usuario de Windows; no se crea un archivo local de correos.

<a id="next-wallpaper"></a>

### Siguiente fondo

El widget Siguiente fondo ofrece un botón compacto para pasar
inmediatamente al siguiente fondo.

Ofrece los estilos **Minimal**, **Clean** y **Glow**. Los cambios se
muestran inmediatamente en la vista previa y el estilo seleccionado se
recuerda entre sesiones. El estilo predeterminado es **Minimal**.

Puede colocarse y bloquearse independientemente de los demás widgets y
utiliza la misma lógica de cambio y transición que la aplicación
principal.

<a id="launcher"></a>

## Lanzador rápido 2.0

La versión 2.8.2 reduce las validaciones repetidas de copias y recuperación dentro de una misma inspección para acelerar cambios estructurales y la preparación del lanzador al iniciar. Se conservan el guardado inmediato confirmado, las copias completas con recursos, la integridad y los puntos de recuperación independientes. No cambia el esquema del lanzador. Los tiempos dependen del perfil, el almacenamiento y la carga del sistema.

### Destinos e importación

Inicia programas, accesos directos de Windows, archivos, carpetas y sitios HTTP/HTTPS. Los programas directos admiten argumentos y directorio de trabajo opcionales; los accesos directos conservan su configuración integrada. Importa arrastrando desde escritorio, Explorador o menú Inicio. Edita, duplica, elimina y reordena entradas.

### Widgets independientes y apariencia

Crea, activa/desactiva, renombra, duplica y elimina lanzadores en la gestión de widgets. Desactivar oculta sin borrar entradas. Cada widget tiene título, posición, dimensiones, apariencia y bloqueo propios. Oculta el título, muestra solo iconos o también nombres y elige tamaños 24/32/48/64. Hay disposición automática y dimensiones independientes. El ajuste sigue siendo **2–6 columnas**; un widget estrecho puede mostrar menos y desplazarse cuando haga falta. El antiguo límite de 100 entradas no se aplica al documento 2.0 activo, pero siguen las validaciones y los presupuestos de recursos: no se promete capacidad ilimitada. Borrar todo el widget y sus entradas requiere una confirmación con su nombre; los demás widgets se conservan.

### Carpetas y minilanzadores

Crea carpetas anidadas explícitamente o mantén un lanzador individual sobre el centro de otro para agruparlos; en el borde se reordena. Las carpetas abren cascadas de miniventanas conectadas; vuelve al nivel superior y arrastra entre niveles. Edita, duplica o elimina carpetas, pudiendo conservar sus contenidos en la carpeta superior. **Solo se disuelve una carpeta que pase de dos entradas a una por una eliminación o un movimiento real**, subiendo la entrada restante. Las carpetas vacías o que ya tienen una entrada no se disuelven al cargar, añadir o copiar.

Cada minilanzador se despliega desde su propio icono y vuelve a él en unos 180 ms, con zoom, fundido y un suave efecto de embudo, también en niveles anidados. Un cambio termina el cierre anterior antes de abrir la última selección; Esc o un clic fuera cancelan la apertura pendiente. Se conserva el foco de la ventana principal. La apertura por arrastre sigue siendo inmediata y se respeta la opción de animación de menús de Windows.

### Lanzamientos múltiples

Un clic ejecuta una lista ordenada de forma asíncrona, sin bloquear la interfaz. Añade destinos por arrastre; edita, duplica, retira y reordena tareas en el editor. Cada tarea tiene una espera posterior salvo la última; fallos tratados y omisiones también la respetan si continúa la secuencia. Continuar tras un error es el valor predeterminado; detenerse es opcional. Progreso, ayudas y resumen muestran tareas iniciadas, omitidas, fallidas o no ejecutadas. Varios clics no duplican la misma secuencia; las independientes pueden coexistir. Los cambios se aplican en la próxima ejecución. Eliminar el widget propietario o salir cancela inicios/esperas pendientes, **sin cerrar programas ya iniciados**.

Omitir programas en ejecución está activo para tareas nuevas. La comprobación fiable se limita a rutas de ejecutables directos; no compara argumentos/perfiles ni deduce la identidad de procesos de accesos directos. Si el estado es inaccesible/desconocido, inicia el destino.

### Arrastre y conversiones

Mueve dentro de un widget, entre carpetas/minis o entre widgets independientes. Sin tecla se mueve; **Ctrl** copia y **Esc** cancela. Cambia Ctrl durante el arrastre, con indicaciones visuales distintas. Se copian completos carpetas anidadas y lanzamientos múltiples con identidades independientes; iconos/accesos directos inmutables pueden compartir recursos. Se bloquean el movimiento saliente entre widgets y la conversión de un propietario ocupado durante su secuencia; copiar es otra operación y no debe detenerla.

Convierte una carpeta en lanzador independiente o mueve un lanzador a otro como carpeta. Se conservan contenidos y apariencia pertinente; la posición de destino puede adaptarse. Carpetas/widgets vacíos o con una entrada son conversiones válidas sin aplanado automático. La fuente solo se elimina tras el éxito.

### Iconos y nombres

Los iconos de programas se detectan automáticamente. Los de sitios se descargan y almacenan en caché local, con sustituto si no hay uno válido. Elige PNG, JPG, ICO o WEBP; imágenes y accesos importados se gestionan como copias locales. Previsualiza iconos y acepta sugerencias de nombres sin sobrescribir los tuyos. Los iconos/nombres automáticos usan la red; consulta [Privacidad](#privacy).

<a id="android"></a>

## Android Remote

WallpaperControl Remote **1.1.7** necesita Android 12+ ARM64; su interfaz está en alemán. Instala el APK como actualización sin desinstalar para conservar el emparejamiento.

En el PC activa WallpaperControl Remote en los ajustes generales y elige un adaptador físico privado; el servidor HTTPS local está desactivado por defecto. Empareja por QR, compara los códigos y confirma en el PC. Existe una regla de cortafuegos Windows opcional y limitada. Renombra/revoca dispositivos y asigna permisos, incluido uno específico para desactivar el modo Visitante.

Controla modo Visitante, pausa/reanudación, siguiente imagen, intervalo, aleatorio, presentación y vídeo configurado. Se sincroniza el estado; el emparejamiento y la reconexión sobreviven a interrupciones de red/servidor. Incluye descubrimiento local, ayuda para dirección manual, diagnóstico y licencias. Los widgets Android 1×1 y 2×1 activan el modo Visitante; desactivar requiere estado reciente, permiso y confirmación. Se muestran estados desconectados/desconocidos/obsoletos; no se repiten a ciegas órdenes fallidas.

Fijación del certificado TLS y credenciales por dispositivo protegen la conexión. Secretos Windows con DPAPI; Android con SecureStorage/Keystore. Es control de red local, no un escritorio remoto en la nube.

<a id="statistics"></a>

## Estadísticas

Wallpaper Control mantiene estadísticas persistentes sobre los fondos
mostrados por la presentación.

El panel de estadísticas puede mostrar:

-   Número total de visualizaciones de cada fondo
-   Cuándo se mostró por última vez cada fondo
-   Proporción de visualizaciones y clasificación de popularidad
-   Estadísticas de hoy, ayer, los últimos 7 días y los últimos 30 días
-   Fondos más y menos vistos
-   Promedio de visualizaciones
-   Uniformidad de distribución
-   Tiempo medio de reaparición
-   Gráfico Top 10
-   Fondos nunca mostrados o que llevan mucho tiempo sin aparecer

Las estadísticas se almacenan localmente y se conservan tras reiniciar
la aplicación.

Las estadísticas se cargan antes de que los componentes de inicio puedan guardarlas. Se conservan fechas iniciales sin inventar períodos anteriores. Si el archivo principal está dañado, puede cargarse una copia válida con un aviso sobre posibles contadores recientes ausentes. Se protegen los originales dañados. Si ninguna fuente es legible/válida, las estadísticas no están disponibles y se bloquean escrituras en lugar de guardar un documento vacío encima. Se informan los fallos al guardar; cambios recientes pueden quedar en memoria. Borrar entradas/restablecer requiere confirmación. El historial perdido no se reconstruye automáticamente; una copia no garantiza recuperación universal.

<a id="windows"></a>

## Integración con Windows y atajos

La ventana separa fondo, widgets, ajustes e información de la aplicación. Tema del sistema, claro u oscuro, opacidad y posición recordada. Tamaño fijo adaptado al DPI, con minimización. La bandeja mantiene la aplicación activa; cerrar a la bandeja hace que X solo oculte. Doble clic en el icono para restaurar y Salir para terminar completamente.

Hay inicio automático opcional y uso del gestor de archivos predeterminado. Una instancia principal por usuario Windows. Al salir se restaura la gestión nativa del fondo.

Atajos globales para siguiente fondo, pausa/reanudación, abrir la ubicación del archivo y descartarlo. Se personalizan/desactivan; se avisa de duplicados y registros Windows fallidos. Descartar por defecto: Ctrl+Alt+Mayús+R. El historial reciente es de sesión, permite abrir/vista previa y se borra al salir.

Reiniciar, apagar o cerrar sesión en Windows ya no usa el cierre asíncrono normal hacia la bandeja, que podía bloquear involuntariamente la finalización. Si Windows cancela, WallpaperControl sigue funcionando. Al confirmarse, guarda posición/estadísticas y termina las tareas del lanzador y los medios, sin aplicar borradores de ajustes ni mostrar diálogos estadísticos bloqueantes. Otros programas aún pueden impedir el apagado; una terminación forzada o un fallo físico no garantiza conservar todos los cambios.

<a id="reject-history"></a>

### Descartar fondos

¿No te gusta el fondo que aparece actualmente?

Wallpaper Control cambia primero al siguiente fondo y espera a que
termine el cambio antes de mover la imagen no deseada a una carpeta
`Aussortiert`. El descarte se desactiva temporalmente mientras haya una
transición en curso para evitar que la imagen actual se mueva antes de
finalizarla.

El destino puede estar dentro de la carpeta actual de fondos o
configurarse como una carpeta global de descartes.

¿Has descartado la imagen equivocada por error? El último descarte puede
deshacerse durante la sesión actual.

<a id="external-control"></a>

### Control externo

Wallpaper Control puede recibir comandos de aplicaciones externas,
scripts, accesos directos o herramientas de escritorio mientras está en
ejecución.

#### Siguiente fondo

Se admite el siguiente comando:

``` text
WallpaperControl.exe --next
```

Esto envía una solicitud a la instancia de Wallpaper Control en
ejecución y cambia inmediatamente al siguiente fondo.

Wallpaper Control se ejecuta como una única instancia para el usuario
actual de Windows. Si se vuelve a iniciar normalmente, la ventana
principal existente pasa al primer plano. La comunicación de comandos
como `--next` está restringida al usuario actual y las solicitudes mal
formadas, demasiado grandes o bloqueadas se rechazan sin impedir los
comandos posteriores.

Las solicitudes externas utilizan la misma lógica de presentación,
programación y transición que los cambios iniciados directamente desde
Wallpaper Control.

Esto permite integrar Wallpaper Control con scripts personalizados,
lanzadores, herramientas de automatización u otras aplicaciones sin
abrir la ventana principal.

#### Estado del widget Reloj

Las aplicaciones externas pueden determinar si el reloj nativo de
Wallpaper Control está activado leyendo:

``` text
HKEY_CURRENT_USER\Software\WallpaperControl
```

Valor del Registro:

``` text
ClockWidgetEnabled
```

Valores:

``` text
0 = Widget de reloj nativo desactivado
1 = Widget de reloj nativo activado
```

Esto permite que aplicaciones externas o herramientas de escritorio
adapten su comportamiento según esté activado o no el reloj nativo.

El valor del Registro representa la configuración guardada del widget.
Los cambios de vista previa no se aplican permanentemente hasta guardar
la configuración.

<a id="updates"></a>

### Buscar actualizaciones

Wallpaper Control puede consultar GitHub Releases para detectar nuevas
versiones sin quitar al usuario el control sobre las actualizaciones.

-   Comprobación manual disponible en Configuración
-   Comprobación automática opcional cada vez que se inicia Wallpaper
    Control
-   Mientras la aplicación siga abierta, las comprobaciones automáticas
    se repiten cada 24 horas
-   Diálogos específicos muestran la versión instalada y la última
    disponible
-   La página de la versión puede abrirse directamente cuando hay una
    actualización
-   Las comprobaciones automáticas pueden desactivarse en Configuración
-   Wallpaper Control **nunca descarga ni instala actualizaciones
    automáticamente**

Si la versión instalada ya está actualizada, las comprobaciones
automáticas permanecen silenciosas. Las manuales siempre muestran una
respuesta.

<a id="notifications"></a>

## Notificaciones

Los sonidos de notificación se configuran **por separado para Twitch, seguimiento de paquetes, fuentes y notas y recordatorios**. Incluyen sonidos adicionales, el sonido predeterminado de Windows y Desactivado. Las notificaciones de Twitch mencionan directamente el canal, por ejemplo « Gronkh está en directo ».

Wallpaper Control utiliza un sistema de notificaciones compartido para
Notas y recordatorios, seguimiento de paquetes, fuentes y Twitch.

Cuando llegan varias notificaciones de Twitch o
de paquetes al mismo tiempo, se muestran una tras otra con la acción de
clic correspondiente. Las notificaciones en cola que dejan de ser útiles
caducan después de dos minutos.

<a id="requirements"></a>

## Requisitos

- **Windows x64:** mínimo del instalador Windows 10 versión 1809 (build 17763). Windows 11 probado; Windows 10 es compatible como objetivo, sin prueba personal en esta versión. Sin garantía universal de hardware/monitores/DPI.
- .NET 10 incluido; no requiere instalar su runtime aparte.
- El widget Web necesita Microsoft Edge WebView2 Runtime; se informa si falta. Es distinto de .NET.
- El motor Standard usa el runtime nativo incluido y fijado; controladores, códecs y hardware afectan al vídeo y a los sensores.
- Instalación para el usuario actual sin administrador. Algunos sensores o la configuración opcional del cortafuegos pueden necesitar permisos adicionales.
- Android Remote: Android 12+ (API 31), ARM64, PC accesible en la red local.

<a id="install"></a>

## Instalación y actualización

1. Descarga el **instalador Windows x64 de la versión actual** desde los enlaces superiores; compara SHA-256 si lo deseas.
2. Sal de todas las copias desde la bandeja. X puede limitarse a ocultar.
3. Ejecuta la instalación para tu usuario; el acceso directo al escritorio es opcional.
4. Inicia desde Inicio o el acceso directo. Abrir la aplicación al terminar la instalación es opcional y está desmarcado por defecto.

Ruta: `%LOCALAPPDATA%\Programs\Wallpaper Control`. La identidad estable del instalador mantiene la continuidad de las actualizaciones. Conserva ajustes/estadísticas; redirige el autoinicio habilitado al EXE instalado y deja desactivada una entrada vacía/ausente. Los nuevos usuarios lo habilitan en la aplicación. Desinstalar retira programa/accesos y solo el autoinicio que aún le pertenece, pero conserva ajustes/estadísticas. No borra carpetas portables. Guarda una copia completa del perfil antes de actualizar; consulta [Recuperación](#recovery).

<a id="recovery"></a>

## Protección de datos y recuperación del lanzador

Los datos 2.0 sanos se abren sin volver a migrar. La incorporación de datos antiguos requiere revisión/confirmación y conserva originales protegidos y copias locales. La estructura se guarda inmediatamente tras confirmar la aplicación que la operación terminó correctamente. No borres evidencias de recuperación ni recursos gestionados para eludir avisos.

El asistente diagnostica incoherencias y ofrece puntos verificados adecuados cuando existen. Revisa el destino y confirma expresamente; evidencias dudosas/ajenas siguen bloqueadas. Conserva una copia completa de ajustes, recursos y archivos de recuperación. No se promete ausencia absoluta de pérdidas ni recuperación universal.

Las versiones antiguas no representan en general las nuevas carpetas, lanzamientos múltiples, widgets y puntos de recuperación. Ejecutar un EXE antiguo **no es volver sin pérdidas**. Se necesita una copia completa correspondiente y un proceso aparte; los cambios posteriores pueden perderse. No mezcles programas antiguos con datos nuevos ni los restablezcas automáticamente.

<a id="privacy"></a>

## Privacidad

No se necesita una cuenta central de WallpaperControl para las funciones locales. Los servicios opcionales tienen sus propios requisitos. Los datos se guardan para el usuario Windows actual; local **no significa que todo esté cifrado o funcione sin red**.

- **Ajustes y contenido:** Registro/carpetas de la aplicación guardan widgets, destinos, iconos/accesos, copias, notas fijadas, tareas/recordatorios, estadísticas, envíos/precios e historial de notificaciones. Las copias pueden ser sensibles. Notas fijadas y tareas tienen almacenes distintos.
- **Portapapeles:** texto solo en RAM; capturas PNG locales con duración/conservación configurables. Captura y conservación entre reinicios habilitadas por defecto (20 imágenes, 24 horas). Se respetan indicadores Windows compatibles; no se detectan contraseñas de forma fiable. Borrar capturas elimina sus archivos.
- **PriceWatch:** solicitudes autenticadas a `https://api.nightmahr.de/`, con IsThereAnyDeal como fuente declarada. Se envían búsquedas, IDs de juegos y selección de tiendas/historial; las ilustraciones pueden descargarse de los hosts devueltos. El escritorio no consulta precios directamente en las siete tiendas. Credenciales protegidas por usuario; observaciones/historial locales, también SQLite.
- **Fuentes:** solicitudes a URL RSS/Atom y hosts de imágenes de artículos. Miniaturas en memoria e historial de notificaciones local. Un widget local no vuelve privados los artículos.
- **Tiempo:** Open-Meteo recibe ubicaciones configuradas/buscadas, sin clave API.
- **Calendario:** acceso de lectura a URL ICS; direcciones privadas protegidas con DPAPI y eventos en caché de sesión. Los proveedores reciben las solicitudes.
- **Twitch:** autorización OAuth/dispositivo y peticiones a API/imágenes de Twitch para canales seguidos en directo. Tokens protegidos por usuario; desconecta/revoca cuando sea necesario.
- **Paquetes:** Ship24 recibe consultas compatibles y credencial API configurada/protegida. IDs Amazon Logistics DE/TBA reconocidos se clasifican localmente, sin Ship24; abrir detalles en directo contacta con Amazon en el navegador.
- **Web:** WebView2 solicita el sitio y recursos de terceros y conserva cookies/sesiones en un perfil local persistente. No presupongas anonimato ni ausencia de credenciales. La aplicación no implementa su propio almacén de contraseñas. Bloquea ventanas emergentes, descargas y solicitudes de permisos.
- **Actualizaciones y lanzador:** consulta opcional a GitHub, sin descarga/instalación automática. Iconos/nombres automáticos consultan los sitios indicados y hosts de imágenes candidatos; las imágenes importadas se copian localmente.
- **Correo:** conexión IMAP con contraseña/contraseña de aplicación protegida por usuario. Puede mostrar/notificar coincidencias, sin modificar mensajes del servidor ni crear un archivo local de correo. Reglas y puntos de sincronización locales. No se promete OAuth ni varias cuentas.
- **Android Remote:** servidor HTTPS activado expresamente, descubrimiento y dispositivos emparejados intercambian órdenes/estado. DPAPI Windows y SecureStorage/Keystore Android protegen secretos; red y cortafuegos siguen bajo tu responsabilidad.
- **Diagnóstico:** registros/exportaciones locales pueden incluir rutas, estado técnico y errores pese a ocultaciones selectivas. Revísalos antes de compartir; no se implica subida pública automática.

- **Power-Widget:** guarda su configuración localmente y ejecuta la acción Windows elegida mediante el proceso de ejecución/confirmación; configurar y previsualizar no ejecuta acciones del sistema.

<a id="languages"></a>

## Idiomas

Interfaz y widgets: **alemán, inglés, francés, español y japonés**. Se elige en ajustes; texto y fechas la siguen cuando son compatibles. Android 1.1.7 sigue en alemán.

<a id="development"></a>

## Desarrollo y documentación

C# / .NET 10 / Windows Forms, Windows/COM nativo y WebView2. Se agradecen código y contribuciones.

- [Pruebas y analizadores](TESTING.md), [herramienta de regresión](WallpaperControl.RegressionTests/README.md).
- [Compilación del instalador y pruebas aisladas](installer/README.md).
- [Requisitos/evidencias del lanzador](docs/QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [arquitectura](docs/QUICKLAUNCHER_20_ARCHITECTURE.md), [validación](docs/RELEASE_2_8_1_REPORT.md).
- [Historial de cambios](CHANGELOG.md), [notas de versión](docs/release-notes-2.8.2.md), [auditoría de README](docs/README_2_8_0_AUDIT_REPORT.md). Los informes históricos conservan su alcance original, no definen las funciones actuales.

<a id="diagnostics"></a>

### Diagnóstico

Registros en `%APPDATA%\WallpaperControl\Logs` (`wallpaper-control.log`, con rotación). Se pueden exportar diagnósticos del fondo desde la aplicación. Pueden contener rutas personales; revisa antes de compartir. Registrar eventos no sustituye una revisión de privacidad.

<a id="license"></a>

## Licencia

Copyright © 2026 Yasmin Mahr. Gratuito y de código abierto bajo **GNU GPL v3.0 únicamente**; consulta [LICENSE](LICENSE). Bibliotecas de terceros y runtime de vídeo conservan sus licencias, avisos y fuentes correspondientes incluidos.
