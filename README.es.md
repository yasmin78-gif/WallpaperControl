# 🖼️ Wallpaper Control

> **Versión 2.8.0 publicada:** [Lanzamiento en GitHub](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0).

🌐 **Idioma:** [English](README.md) · [Deutsch](README.de.md) ·
[Français](README.fr.md) · [Español](README.es.md) ·
[日本語](README.ja.md)

**Wallpaper Control** es una utilidad ligera para Windows que permite
gestionar y mostrar presentaciones de fondos de escritorio con una
programación precisa, transiciones animadas, estadísticas, widgets de
escritorio nativos y funciones adicionales para facilitar el uso.

Amplía las funciones estándar de fondos de escritorio de Windows con su
propio motor de presentación sincronizado con el reloj, efectos de
transición renderizados directamente en el escritorio y widgets
opcionales. Se integra limpiamente con el escritorio de Windows y
restaura la gestión nativa de fondos al cerrar la aplicación.

**Versión actual: v2.8.0 · Android Remote: v1.1.7**

[Windows x64 2.8.0](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe) · [SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/SHA256SUMS.txt) · [Manifiesto](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/RELEASE-MANIFEST.json) · [Notas de versión EN/DE](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0)

## ✨ Novedades de la versión 2.8.0 — Lanzador rápido 2.0

- **Varios widgets independientes:** cada uno tiene su propio título, posición, tamaño, contenido y apariencia. Puedes ocultar el título o mostrar solo iconos o iconos con nombres.
- **Carpetas y subcarpetas:** organiza programas, accesos directos de Windows, archivos, carpetas y sitios HTTP/HTTPS. Los minilanzadores se abren en cascada para navegar por las carpetas anidadas.
- **Lanzamientos múltiples:** ejecuta varias tareas en el orden elegido, con esperas individuales y, para ejecutables directos, argumentos y directorio de trabajo opcionales. En las tareas nuevas se omiten de forma predeterminada los programas que ya están en ejecución; si su estado es desconocido, se inicia el destino.
- **Arrastrar y soltar entre lanzadores:** mueve elementos dentro de un widget, entre sus minilanzadores o entre widgets independientes. Arrastra para mover, mantén **Ctrl** para copiar y pulsa **Esc** para cancelar. Puedes cambiar Ctrl durante el arrastre; las carpetas y los lanzamientos múltiples se copian completos.
- **Conversión en ambos sentidos:** convierte una carpeta en un widget independiente o mueve un widget a otro lanzador como carpeta.
- **Conservación y recuperación de datos:** la configuración existente se incorpora mediante el proceso integrado de actualización, con originales protegidos, copias de seguridad y un asistente de recuperación. Revisa y confirma la incorporación cuando se solicite; los datos dudosos no se descartan silenciosamente.
- **Corrección importante de las estadísticas:** se cargan antes de que los componentes de inicio puedan guardarlas. Se conservan los contadores existentes y las fechas de inicio del seguimiento; el historial que ya se perdió **no** se reconstruye.

**Antes de actualizar:** cierra la aplicación desde su icono de la bandeja del sistema y conserva una copia completa del perfil. Las versiones antiguas no pueden representar sin pérdida las nuevas carpetas, los lanzamientos múltiples, los widgets y los puntos de recuperación. Iniciar 2.7.0 no es una vuelta atrás sin pérdida; se necesita una copia completa compatible y un procedimiento aparte. Android Remote sigue en **1.1.7**; no hace falta actualizar Android.

La versión 2.8.0 está publicada y sus descargas se han verificado de forma independiente. El instalador de Windows **no está firmado**; las sumas SHA-256 no sustituyen una firma del editor. [Notas de versión completas en inglés y alemán](docs/release-notes-2.8.0.md). Las descargas de 2.7.0 que aparecen a continuación se conservan como referencia histórica.

## Versión anterior: 2.7.0

- **Notas fijadas:** deja varios mensajes independientes en papel amarillo mantequilla, con una esquina curvada, letra manuscrita y chinchetas de color asignado al azar.
- **Escribir desde el escritorio:** activa el widget de mensajes en **Widgets → Nota fijada** y selecciona **Dejar un mensaje …**. El diálogo utiliza Minimal, Clean o Glow y el tema de la aplicación.
- **Legible y persistente:** ajuste de líneas y reducción automática hasta un tamaño mínimo legible. Intro fija la nota; Mayús+Intro inserta un salto de línea. Los mensajes, las posiciones y los colores se conservan tras reiniciar.
- **Control independiente:** mueve cada nota, haz doble clic en el papel para editarla o pulsa su chincheta para retirarla. El máximo depende del área de trabajo de los monitores y de la escala de Windows; reducir ese espacio no elimina las notas existentes.
- Android Remote sigue en la versión **1.1.7**; se incluye el mismo APK previamente validado.

**Validación de 2.7.0:** superadas 6.317 comprobaciones de regresión de escritorio, 109 de notas fijadas, 102 de Remote y 84 pruebas aisladas del instalador.

[Instalador Windows x64](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl-2.7.0-Setup-x64.exe) · [APK Android 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [Sumas SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/SHA256SUMS.txt) · [Notas de versión](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.7.0)

**Configuración Android:** Android 12 o posterior, ARM64; la interfaz de la aplicación está actualmente en alemán. Instala la APK como actualización sin desinstalar. En el PC, abre **Ajustes → General → WallpaperControl Remote**, habilita el adaptador de la red privada y vincula mediante el código QR. Añade después un widget desde el selector del teléfono. Android puede retrasar las actualizaciones en segundo plano; el estado lleva una marca de tiempo. Si el estado es desconocido o está desactualizado, tocar el widget solo intenta activar el modo, nunca desactivarlo a ciegas. [Guía de configuración (alemán)](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/REMOTE_PRODUCTION_GUIDE.md).

## 📱 WallpaperControl Remote para Android

Servidor HTTPS integrado, desactivado por defecto, con selección explícita de adaptador físico de red privada y regla opcional y limitada del firewall de Windows. Vinculación por QR, comparación de códigos y confirmación en el PC. Cambiar nombres y permisos de dispositivos o revocar acceso; permiso independiente para desactivar el modo Visitante.

Interfaz oscura de tarjetas: modo Visitante, pausa/reanudación, imagen siguiente (sin botón Anterior), intervalo, orden aleatorio, visualización y vídeo configurado. Sincronización en directo entre PC y dispositivos, vinculación persistente y reconexión automática tras reiniciar el servidor o interrumpirse el Wi-Fi. Detección local, ayuda de dirección manual, diagnóstico y licencias.

### Widgets Android del modo Visitante

Compacto **1×1** e interruptor **2×1**, independientes. Un toque activa explícitamente el modo incluso con el proceso de la aplicación detenido. Desactivar exige estado activo confirmado reciente, permiso y confirmación en un diálogo separado; después se vuelven a comprobar permisos y estado del servidor. Todas las instancias se actualizan juntas y muestran carga, error, desconexión y estado obsoleto. Se bloquean comandos paralelos y no se repiten órdenes fallidas sin conexión. Un mensaje confirma la activación e indica tocar de nuevo para desactivar. Pasar a segundo plano conserva el estado sin ampliar su validez. Corregido el fallo del listener NSD al detener la búsqueda; diseños pequeños y marcas de tiempo adaptados a tamaños Pixel.

### Seguridad y validación

Fijación TLS SPKI para HTTPS y WebSocket, autenticación individual y almacenamiento protegido por Windows DPAPI y Android SecureStorage/Keystore. Límites de solicitudes, tiempos de espera y deduplicación; no se repiten automáticamente órdenes de ejecución incierta. APK firmada con clave permanente de actualización; instalador Windows y APK publicados con sumas SHA-256 individuales y conjuntas.

Validación de la versión anterior 2.6.1: **6.302 pruebas de regresión de escritorio, 102 comprobaciones Remote, 15 de empaquetado Android y 84 del instalador** superadas. Pruebas reales en Pixel: arranque en frío, estado de ambos widgets y ciclo completo de activación/desactivación. Actualizados los cinco README, guías e informes técnicos.

## ✨ Funciones

-   🛡️ **Modo Visitante**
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

-   🖼️ **Control de presentación de fondos**
    -   Selecciona tu carpeta de fondos
    -   Cambia el intervalo de la presentación
    -   Activa o desactiva el orden aleatorio
    -   Cambia inmediatamente al siguiente fondo
    -   Acción **Siguiente fondo** resaltada para facilitar el acceso
    -   Sección dedicada al fondo actual con acciones rápidas e
        información emergente de la ruta completa
    -   Pausa y reanuda la presentación
    -   Pausa automática mientras haya aplicaciones a pantalla completa,
        también en monitores adicionales
    -   Las pausas manuales de la presentación se conservan de forma
        independiente
    -   Fija el fondo actual
-   🎬 **Efectos de transición**
    -   Transiciones suaves renderizadas directamente en el escritorio
        de Windows
    -   Wipe con dirección seleccionable: izquierda, derecha, arriba,
        abajo o aleatoria
    -   Slide con dirección seleccionable: izquierda, derecha, arriba,
        abajo o aleatoria
    -   Fade
    -   Zoom con variantes de acercamiento y alejamiento
    -   Split
    -   Curtain
    -   El modo aleatorio elige un efecto diferente en cada cambio y
        también varía la dirección o el modo de zoom cuando corresponde
    -   Duración de transición configurable
    -   Los iconos y herramientas del escritorio permanecen visibles
        sobre la capa de transición
-   🕐 **Widgets de escritorio nativos**
    -   Widget de fuentes RSS/Atom con vistas previas y notificaciones por fuente
    -   Widget de reproducción actual para controlar sesiones multimedia de Windows
    -   Widget Portapapeles con textos en RAM e historial local configurable de capturas
    -   ✉️ Vigilancia de correo IMAP mediante reglas y apertura opcional en un programa local
    -   Lanzador rápido para programas, archivos, carpetas y URL
    -   Widget de reloj con 5 temas seleccionables
    -   Widget de monitorización del sistema
    -   Widget del tiempo con previsión opcional de 3 días
    -   Widget de calendario compatible con iCalendar / ICS
    -   Widget compacto de información del fondo con estadísticas del fondo actual
    -   Widget de Notas y recordatorios con gestión local y repetición diaria, mensual, anual o personalizada
    -   Widget PriceWatch para precios de juegos, avisos e historial
    -   Widget de seguimiento de paquetes con Ship24, actualización automática, notificaciones de estado y gestión local de Amazon Logistics
    -   Widget de Twitch con los canales seguidos que están en directo, imágenes de perfil, categorías, espectadores, duración de la emisión y notificaciones opcionales
    -   Widget Web redimensionable y plegable basado en Microsoft WebView2
    -   Botón opcional Siguiente fondo
    -   Los widgets pueden colocarse independientemente en cualquier parte del escritorio
    -   Bloqueo independiente de posición para cada widget
    -   Se recuerdan las posiciones y configuraciones de los widgets
    -   Vista previa en directo al cambiar la configuración
    -   Los widgets forman parte del escritorio y no permanecen sobre las ventanas normales
-   🖥️ **Integración con Windows**
    -   Se integra con las API nativas de fondos de Windows y aporta su
        propio motor de temporización y transiciones
    -   Temporización personalizada sincronizada con el reloj para
        cambios precisos
    -   Los cambios manuales no reinician la programación automática
    -   Admite diferentes modos de visualización
    -   Detecta cambios externos del fondo
    -   Abre carpetas con el gestor de archivos predeterminado
        configurado
    -   Inicio automático opcional con Windows
    -   Restaura la gestión nativa de fondos de Windows al cerrar
        Wallpaper Control
    -   Se ejecuta como una única instancia por usuario de Windows
    -   Volver a iniciar Wallpaper Control trae la ventana existente al
        primer plano
    -   Permite cambiar externamente el fondo mediante el argumento
        `--next`
    -   Los comandos `--next` se envían de forma segura a la instancia
        en ejecución del usuario actual
    -   Expone el estado del widget de reloj nativo para aplicaciones y
        scripts externos
-   📊 **Panel de estadísticas**
    -   Estadísticas persistentes de los fondos incluso después de
        reiniciar la aplicación
    -   Registra las visualizaciones y cuándo se mostró por última vez
        cada fondo
    -   Estadísticas por periodo: hoy, ayer, últimos 7 días y últimos 30
        días
    -   Vistas de Top 10, Top 25 y estadísticas completas
    -   Métricas del panel para los fondos más vistos, menos vistos y el
        promedio de visualizaciones
    -   Métrica de uniformidad de la distribución
    -   Gráfico Top 10 de fondos
    -   Tiempo medio de reaparición de los fondos
    -   Análisis de fondos poco mostrados
    -   Detecta fondos que nunca se han mostrado
    -   Búsqueda y columnas ordenables
    -   Miniaturas de los fondos y vista previa al pasar el cursor
    -   Establece un fondo directamente desde la ventana de estadísticas
    -   Abre los fondos o sus carpetas desde el menú contextual
    -   Elimina entradas individuales o restablece todas las
        estadísticas
    -   Copia de seguridad y recuperación automáticas si no puede
        cargarse el archivo principal de estadísticas
    -   Los archivos de estadísticas dañados se conservan para una
        posible recuperación
-   🗑️ **Descarte rápido de fondos**
    -   Mueve los fondos no deseados a una carpeta `Aussortiert` con un
        solo clic
    -   El descarte de fondos se desactiva temporalmente mientras se
        ejecuta una transición
    -   El siguiente fondo se muestra por completo antes de mover el
        fondo descartado
    -   Carpeta global de descartes opcional
    -   Subcarpetas opcionales para colecciones individuales de fondos
    -   Deshace el último descarte
-   📜 **Historial de fondos**
    -   Registra los fondos mostrados recientemente durante la sesión
        actual
    -   Abre los fondos directamente en el visor de imágenes
        predeterminado
    -   Vista previa al pasar el cursor para identificarlos rápidamente
-   ⌨️ **Atajos de teclado globales**
    -   Siguiente fondo
    -   Pausar / Reanudar
    -   Mostrar el fondo actual en el gestor de archivos
    -   Descartar el fondo actual
    -   Los atajos pueden personalizarse o desactivarse
    -   Detecta asignaciones de atajos duplicadas
    -   Avisa cuando Windows no puede registrar un atajo seleccionado
    -   Los atajos pueden intercambiarse entre acciones sin conflictos
        con asignaciones anteriores
    -   Los atajos no modificados permanecen registrados cuando se
        cambian otros
    -   Atajo predeterminado para descartar: `Ctrl+Alt+Shift+R`
-   🔔 **Compatibilidad con el área de notificación**
    -   Wallpaper Control puede seguir ejecutándose en el área de
        notificación
    -   Haz doble clic en el icono del área de notificación para
        restaurar la ventana
    -   Comportamiento opcional de **cerrar al área de notificación** al
        pulsar el botón X de la ventana
    -   Cierra la aplicación directamente desde el menú del área de
        notificación
-   🎨 **Interfaz y apariencia**
    -   Navegación principal permanente a la izquierda con **Fondos** y
        **Widgets** como áreas equivalentes, además de Configuración e
        Información
    -   Área dedicada de Widgets; la configuración de widgets queda
        separada de los ajustes generales
    -   Navegación de widgets ordenada alfabéticamente por su nombre
        localizado
    -   Vista previa común con **Guardar**, **Descartar** y **Restaurar
        valores predeterminados**
    -   Confirmación para cambios sin guardar; Descartar también
        restaura posiciones y tamaños previsualizados
    -   Área de fondos rediseñada con **Presentación** y
        **Visualización** en paralelo
    -   Ventana principal fija de 1260 × 800 píxeles lógicos; se permite
        minimizar, pero no redimensionar manualmente ni maximizar
    -   Interfaz de Configuración rediseñada
    -   Aplicación principal rediseñada para coincidir con la interfaz
        de Configuración
    -   Apariencia moderna y coherente en toda la aplicación
    -   Selección de temas Sistema, Oscuro y Claro
    -   El tema Sistema sigue automáticamente el tema de aplicaciones de
        Windows
    -   Opacidad de la ventana ajustable
    -   Recuerda la posición de la ventana
    -   Compatible con arrastrar y soltar
    -   Interfaz de Configuración reorganizada
    -   Los ajustes de widgets se ordenan por sus nombres localizados y
        comienzan contraídos
    -   Configuración siempre se abre en la pestaña **General**
    -   Ventana principal renovada con agrupación más clara y una
        jerarquía visual mejorada
    -   Listas desplegables oscuras y mejor legibilidad de los controles
        desactivados
    -   Orden de tabulación mejorado y espaciado uniforme
    -   Restablecimiento independiente de la apariencia
    -   Interfaz localizada

## 🎬 Fondos de vídeo

Wallpaper Control 2.1.0 añade un modo dedicado para vídeos locales
MP4/H.264 como fondo de escritorio.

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

## 🎮 Pausa a pantalla completa

Wallpaper Control puede reducir automáticamente la actividad en segundo
plano mientras haya una aplicación a pantalla completa.

-   Detecta aplicaciones a pantalla completa en todos los monitores
    conectados
-   Pausa los cambios automáticos y las animaciones de transición
-   Suspende las actualizaciones periódicas de los widgets
-   Posponer las comprobaciones automáticas de actualizaciones
-   Utiliza una detección de salida de pantalla completa más rápida y
    estabilizada y restaura los widgets al orden del escritorio al
    reanudar
-   Por ello, un breve Alt-Tab no reactiva inmediatamente la actividad
    pausada
-   Una presentación pausada manualmente permanece pausada al finalizar
    el modo de pantalla completa
-   La detección de pantalla completa está activada de forma
    predeterminada y puede desactivarse en Configuración

La captura del portapapeles y la vigilancia del correo continúan durante la pausa automática a pantalla completa. El portapapeles se puede pausar por separado y los avisos de correo aplazar hasta salir de pantalla completa.

## 🔄 Comprobación de actualizaciones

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

## 🕐 Widgets de escritorio

Wallpaper Control incluye widgets nativos que se integran directamente
con el escritorio de Windows.

Los widgets pueden colocarse y bloquearse de forma independiente. Sus
posiciones y ajustes se conservan entre sesiones.

Los cambios se muestran inmediatamente en una vista previa mientras se
configuran en el área dedicada de Widgets. Se aplican permanentemente al
guardar. Cancelar restaura el estado y la posición anteriores.

### 🧲 Ajuste magnético de widgets

- Alinear bordes y líneas centrales o mantener separaciones de 10 píxeles
- Ajuste horizontal y vertical independientes
- Tolerancia adaptada al DPI, histéresis y guías visuales
- Mantener **Alt** al arrastrar para desactivar temporalmente el ajuste
- Opción global para activarlo o desactivarlo en Configuración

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

### 🖥️ Monitor del sistema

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

### 🌦️ Tiempo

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

### 📅 Calendario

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

### 🌐 Web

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

Wallpaper Control **no lee ni almacena contraseñas de sitios web**. Las
credenciales y sesiones son gestionadas por el perfil WebView2. El
widget Web permanece integrado con Mostrar escritorio y el
comportamiento de pantalla completa.

### ℹ️ Información del fondo

El widget compacto Información del fondo puede mostrar el nombre del
fondo actual, su número de visualizaciones y el número total de fondos
disponibles. Una segunda fila opcional añade el promedio, las
visualizaciones totales y el récord. El tamaño de fuente se ajusta entre
**10--24 px**. Se pueden ocultar extensiones y varios sufijos separados
por comas únicamente en el nombre mostrado. Los nombres largos se
acortan automáticamente. Admite **Minimal**, **Clean** y **Glow**.

### 📦 Seguimiento de paquetes

Wallpaper Control 2.1.0 añade un widget de escritorio nativo para el
seguimiento de envíos.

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

Cuando está activo el modo **Fondo de vídeo**, los widgets **Información
del fondo** y **Siguiente fondo** se ocultan temporalmente porque
corresponden a fondos de imagen. Al volver al modo de presentación de
imágenes reaparecen automáticamente si están activados. Sus ajustes y
posiciones se conservan.

Cuando está activo el modo **Fondo de vídeo**, los widgets **Información del fondo** y **Siguiente fondo** se ocultan temporalmente porque corresponden a fondos de imagen. Al volver al modo de presentación de imágenes reaparecen automáticamente si están activados. Sus ajustes y posiciones se conservan.

Los envíos entregados pasan a la sección « Entregados » **a partir de la medianoche del día siguiente**. Los diagnósticos de actualización incluyen más detalles sobre las respuestas de Ship24 y los resultados guardados.

### 📺 Twitch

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

### 📝 Notas y recordatorios

El widget Notas y recordatorios permite gestionar localmente tareas y
recordatorios en el escritorio. Las entradas pueden incluir título,
descripción y fecha/hora opcionales, y pueden crearse, editarse,
completarse, eliminarse y reabrirse.

Elige sin repetición, diaria, mensual, anual o personalizada, con un número positivo de días, semanas, meses o años. Las fechas se calculan desde la referencia original para evitar desplazamientos por finales de mes y años bisiestos. Se conserva la hora local al cambiar el horario de verano/invierno y se rechazan intervalos inválidos y desbordamientos de fecha al guardar.

Las entradas recurrentes solo se muestran y cuentan desde su fecha de vencimiento. Las atrasadas permanecen visibles hasta completarlas; la siguiente fecha futura queda oculta hasta su vencimiento. Las tareas completadas hoy se agrupan con su hora en **Completadas hoy**. Se eliminan los sufijos y el icono de repetición diaria de las filas. El gestor y el editor admiten las nuevas opciones, con mejoras de contraste de casillas desactivadas en modo oscuro, diseño DPI y textos en los cinco idiomas.

Los recordatorios emergentes pueden activarse **al vencer** o **5 / 10
minutos antes**, también para tareas recurrentes. Aparecen sobre las
ventanas normales sin quitar el foco. Durante una aplicación a pantalla
completa, se aplazan hasta salir del modo de pantalla completa. Se
muestra el texto completo de la nota y el contenido largo puede
desplazarse.

Los recordatorios ofrecen **Completado**, **Cerrar** y la acción
contextual **Más tarde**. Si hay varias opciones, Más tarde abre un menú
de selección; si solo hay una, se aplica directamente. El estado de los
recordatorios y aplazamientos se conserva tras reiniciar.

El diseño compacto reduce el espacio necesario para las entradas cortas.
Los datos se guardan localmente como JSON con escritura atómica, copia
de seguridad y protección frente a archivos dañados. Las notas
existentes siguen siendo compatibles. Admite **Minimal**, **Clean** y
**Glow**.

### 🎮 PriceWatch

- Buscar juegos y añadirlos o quitarlos de una lista persistente; carátulas y desplazamiento de títulos largos.
- Detalles redimensionables con desarrollador, editor y fecha de lanzamiento; tamaño guardado y bloqueable.
- Establecer, editar o eliminar el precio objetivo por juego.
- Siete tiendas seleccionables: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store y EA Store**.
- Hasta tres ofertas válidas más baratas en el widget y todas las tiendas seleccionadas en los detalles; precios, descuentos, enlaces y filtro de ofertas inválidas o caducadas.
- Actualización manual con conservación de precios ante fallos; comprobaciones automáticas a las **08:00 y 20:00** mientras funcionen programa y widget, recuperando comprobaciones omitidas al iniciar si es necesario.
- Notificaciones Windows al alcanzar el precio objetivo, con supresión persistente de duplicados; vigilancia y avisos configurables por separado.
- Historial de **7, 30 y 90 días**, filtros de tiendas independientes del gráfico, curvas suavizadas, colores, leyenda, línea de precio objetivo y detalles de puntos mediante información emergente o teclado.
- Distinción entre precios históricos suministrados, observaciones locales y último precio registrado; almacenamiento adicional en SQLite y modo separado de datos de prueba sin conexión.
- Estilos **Minimal**, **Clean**, **Glow** y adaptación a distintos DPI.

### 📰 Fuentes RSS/Atom

- Fuentes RSS y Atom con imágenes y vista previa de artículos
- Gestión de varias fuentes; mostrar una fuente o todas juntas
- Vista de lista, destacar el primer elemento o mostrar solo títulos
- Filtros de día, semana, mes o todas las entradas
- Intervalos de actualización configurables y notificaciones opcionales por fuente, indicadas con una campana en la administración

### 🎵 Reproducción actual

- Carátula, título, artista, álbum y progreso de sesiones multimedia compatibles de Windows
- Anterior, reproducir/pausar y siguiente; selección automática o manual de fuente
- Control opcional del volumen del sistema mediante la rueda del ratón
- Mejor reconocimiento de carátulas y nombres legibles de aplicaciones en lugar de identificadores técnicos
- Vista estable al cambiar de pista; espera de cinco segundos antes de ocultarse si desaparece una sesión
- Con la ocultación sin sesión activada, los errores multimedia también desaparecen a los cinco segundos; una nueva sesión vuelve a mostrar el widget

### 📋 Portapapeles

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

### 🚀 Lanzador rápido

La sección de novedades de 2.8.0 describe los widgets independientes, las carpetas anidadas y los minilanzadores, los lanzamientos múltiples, el movimiento y la copia entre widgets y la conversión entre carpetas y widgets.

- Abrir programas, archivos, carpetas y URL con iconos automáticos
- Argumentos EXE opcionales; editar, eliminar y reordenar entradas
- Solo iconos o iconos con nombres, en 2–6 columnas
- Arrastrar y soltar desde el escritorio o menú Inicio, incluso con la posición bloqueada
- Los accesos directos de Windows importados se gestionan como copias independientes; los originales pueden eliminarse

- Detectar iconos web y guardarlos localmente para usarlos sin conexión; mostrar un globo si no hay icono disponible
- Elegir imágenes PNG, JPG, ICO o WEBP o restaurar el icono web; las imágenes propias se copian localmente y siguen disponibles si se mueve el original
- Ver los iconos al editar y usar nombres sugeridos sin sobrescribir nombres personalizados
- Un pequeño globo distingue los sitios web de las aplicaciones

### ✉️ Vigilancia del correo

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

### Siguiente fondo

El widget Siguiente fondo ofrece un botón compacto para pasar
inmediatamente al siguiente fondo.

Ofrece los estilos **Minimal**, **Clean** y **Glow**. Los cambios se
muestran inmediatamente en la vista previa y el estilo seleccionado se
recuerda entre sesiones. Las configuraciones existentes siguen usando de
forma predeterminada el aspecto **Minimal** anterior.

Puede colocarse y bloquearse independientemente de los demás widgets y
utiliza la misma lógica de cambio y transición que la aplicación
principal.

## 🔔 Notificaciones

Los sonidos de notificación se configuran **por separado para Twitch, seguimiento de paquetes, fuentes y notas y recordatorios**. Incluyen sonidos adicionales, el sonido predeterminado de Windows y Desactivado. Las notificaciones de Twitch mencionan directamente el canal, por ejemplo « Gronkh está en directo ».

Wallpaper Control utiliza un sistema de notificaciones compartido para
Notas y recordatorios, seguimiento de paquetes, fuentes y Twitch.

Cuando llegan varias notificaciones de Twitch o
de paquetes al mismo tiempo, se muestran una tras otra con la acción de
clic correspondiente. Las notificaciones en cola que dejan de ser útiles
caducan después de dos minutos.

## 📊 Estadísticas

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

Wallpaper Control conserva el archivo de estadísticas anterior como
copia de seguridad. Si el archivo principal no puede cargarse, puede
recurrir automáticamente a la copia mientras conserva los archivos
dañados para una posible recuperación. Las estadísticas se escriben
mediante archivos temporales únicos para reducir el riesgo de colisiones
o reemplazos incompletos.

Las estadísticas temporales y el seguimiento de recurrencia comienzan
cuando se inicializan por primera vez los datos correspondientes. Los
datos históricos anteriores no se reconstruyen.

El historial reciente depende de la sesión y se borra al cerrar
completamente Wallpaper Control.

## 🗑️ Descartar fondos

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

## 🕹️ Control externo

Wallpaper Control puede recibir comandos de aplicaciones externas,
scripts, accesos directos o herramientas de escritorio mientras está en
ejecución.

### Siguiente fondo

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

### Estado del widget Reloj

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

## 🩺 Diagnóstico

Wallpaper Control incluye un registro de diagnóstico ligero para errores
y fallos inesperados.

-   El **widget de seguimiento de paquetes** se conecta a Ship24 para
    los envíos compatibles. La clave API de Ship24 se protege para el
    usuario actual de Windows mediante DPAPI. Los envíos compatibles de
    Amazon Logistics DE/TBA se gestionan localmente y no utilizan
    solicitudes de Ship24.
-   El **widget de Twitch** se conecta directamente a Twitch para
    autenticar al usuario y obtener los canales seguidos que están en
    directo y sus imágenes de perfil. Los tokens OAuth se protegen para
    el usuario actual de Windows mediante DPAPI.

Los registros solo se crean cuando son necesarios y se guardan en:

``` text
%APPDATA%\WallpaperControl\Logs
```

El archivo de registro principal es:

``` text
wallpaper-control.log
```

El registro está pensado para la resolución de problemas y no requiere
configuración adicional durante el uso normal.

## 🌍 Idiomas

Wallpaper Control incluye actualmente:

-   🇩🇪 Alemán
-   🇬🇧 Inglés
-   🇫🇷 Francés
-   🇪🇸 Español
-   🇯🇵 Japonés

El idioma de la interfaz puede cambiarse directamente desde la
configuración.

Los textos y el formato de fecha de los widgets siguen el idioma
seleccionado.

## 💻 Requisitos

-   **Windows 11:** compatible y probado
-   **Windows 10:** se espera que sea compatible, actualmente no probado
-   Windows de 64 bits
-   No se requiere una instalación independiente de .NET

## 🚀 Instalación

El **método oficial de instalación** de Wallpaper Control es el
instalador Windows x64 incluido con cada versión.

1.  Descarga `WallpaperControl-2.0.2-Setup-x64.exe` desde la última
    versión de GitHub.
2.  Cierra completamente cualquier instancia existente de Wallpaper
    Control desde el área de notificación antes de instalar o
    actualizar.
3.  Ejecuta el instalador.
4.  Selecciona opcionalmente un acceso directo en el escritorio durante
    la instalación.
5.  Inicia Wallpaper Control desde el menú Inicio o el acceso directo
    del escritorio.

Wallpaper Control se instala para el usuario actual de Windows y **no
requiere privilegios de administrador**.

El instalador incluye el **runtime de .NET** necesario, por lo que no
hace falta instalar .NET por separado. Se crea automáticamente un acceso
directo en el menú Inicio y el del escritorio es opcional.

Al actualizar una instalación existente se conservan la configuración y
las estadísticas. Si el inicio automático ya estaba activado, su entrada
se actualiza para usar la ruta instalada.

La desinstalación elimina la aplicación y sus accesos directos, pero
conserva la configuración y las estadísticas para poder reutilizarlas en
una instalación posterior.

El instalador actualmente **no está firmado digitalmente**. Por ello,
Windows puede mostrar una advertencia de seguridad al ejecutarlo.

## 🔒 Privacidad

Los **textos** del portapapeles permanecen en RAM y se borran al desactivar el widget o salir. Las **capturas se guardan localmente**, con conservación opcional tras reiniciar (activada por defecto). Captura, duración y límite son configurables. Se respetan los indicadores de privacidad compatibles de Windows, pero no es posible identificar contraseñas de forma fiable.

El Lanzador rápido guarda destinos, accesos importados e iconos web localmente. Obtener iconos y nombres automáticos requiere solicitudes a los sitios introducidos; las imágenes propias se copian localmente. La vigilancia del correo se conecta a tu servidor IMAP, protege las contraseñas para el usuario de Windows y no modifica los mensajes del servidor. No crea un archivo local de correos.

Wallpaper Control almacena localmente en tu equipo la configuración, las estadísticas de fondos, las notas y los recordatorios.

No se requiere una cuenta de Wallpaper Control.

La mayoría de las funciones, incluida la gestión de fondos, la presentación, las transiciones, la detección de pantalla completa y las estadísticas, funcionan completamente de forma local.

Algunas funciones opcionales requieren conexión a Internet:

-   El **widget Tiempo** se conecta a Open-Meteo para obtener información meteorológica.
-   El **widget Calendario** se conecta a las direcciones iCalendar / ICS configuradas. Las direcciones ICS privadas se protegen para el usuario actual de Windows mediante DPAPI. El acceso al calendario es de solo lectura.
-   La **comprobación de actualizaciones** opcional se conecta a GitHub Releases. Las comprobaciones automáticas pueden desactivarse y Wallpaper Control nunca descarga ni instala actualizaciones automáticamente.
-   El **widget Web** se conecta al sitio configurado y utiliza un perfil persistente de Microsoft WebView2 para cookies y sesiones. Wallpaper Control no lee ni almacena contraseñas de sitios web.
-   El **widget de seguimiento de paquetes** se conecta a Ship24 para los envíos compatibles. La clave API de Ship24 se protege para el usuario actual de Windows mediante DPAPI. Los envíos compatibles de Amazon Logistics DE/TBA se gestionan localmente y no utilizan solicitudes de Ship24.
-   El **widget de Twitch** se conecta directamente a Twitch para autenticar al usuario y obtener los canales seguidos que están en directo y sus imágenes de perfil. Los tokens OAuth se protegen para el usuario actual de Windows mediante DPAPI.

Los registros de diagnóstico se almacenan localmente y solo se crean cuando son necesarios para resolver problemas.

## 🛠️ Desarrollado con

-   C#
-   .NET 10
-   Windows Forms
-   Microsoft WebView2
-   API nativas de Windows / integración COM
-   Open-Meteo
-   iCalendar / ICS

## 📄 Licencia

Copyright (c) 2026 Yasmin Mahr

Wallpaper Control es software libre y de código abierto bajo la **GNU
General Public License v3.0 (GPL-3.0)**.

Puedes usar, estudiar, modificar y redistribuir Wallpaper Control
libremente conforme a los términos de la GNU General Public License
v3.0.

Consulta el archivo `LICENSE` para ver el texto completo de la licencia.

------------------------------------------------------------------------

**Wallpaper Control**\
Un poco más de control sobre lo que Windows pone en tu escritorio. 🖼️
