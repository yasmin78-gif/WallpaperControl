# WallpaperControl

**WallpaperControl est une application Windows gratuite et open source** : fonds d’écran fixes ou vidéo, transitions animées, mode Visiteur, widgets personnalisables, organisation des programmes, informations, notifications et productivité. Une application Android facultative commande le PC sur le réseau local.

**Site officiel :** [https://wallpapercontrol.nightmahr.de/](https://wallpapercontrol.nightmahr.de/)

[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [日本語](README.ja.md)

<a id="downloads"></a>

## Versions actuelles et téléchargements

**Windows : 2.8.2 · Android Remote : 1.1.7**

[Version GitHub](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2) · [Installateur Windows x64](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe) · [APK Android 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [Sommes SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt) · [Manifeste](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json) · [Notes de version](docs/release-notes-2.8.2.md)

L’installateur Windows est **non signé** : Windows peut afficher un avertissement d’éditeur ou SmartScreen. Les sommes SHA-256 vérifient l’intégrité, sans remplacer une signature de l’éditeur. Android 1.1.7 est inchangé ; son APK reste hébergé dans la version précédente, car aucune nouvelle compilation Android n’est nécessaire.

<a id="new"></a>

## Nouveautés de 2.8.2

- [Notes](#notes) : **Intervalle après validation** pour les répétitions personnalisées par jour, semaine, mois ou année. La prochaine échéance part du jour réel où vous cochez la note ; le calendrier fixe reste le choix par défaut.
- [Lanceur rapide](#launcher) : ajout, déplacement, création de dossiers et conversion dossier/widget accélérés en réduisant les validations redondantes. Sauvegardes complètes, contrôles d’intégrité et protection de récupération conservés.
- Préparation du lanceur plus rapide avant la fenêtre principale. Les délais réels dépendent du profil et du système.
- Les cinq README et les liens de téléchargement sont à jour pour 2.8.2 ; Android Remote reste en 1.1.7.

<a id="contents"></a>

## Sommaire

- [Versions actuelles et téléchargements](#downloads)
- [Nouveautés de 2.8.2](#new)
- [Diaporama et transitions](#wallpaper)
- [Fonds d’écran vidéo](#video)
- [Mode Visiteur](#visitor)
- [Widgets de bureau](#widgets)
- [Lanceur rapide 2.0](#launcher)
- [Android Remote](#android)
- [Statistiques](#statistics)
- [Intégration Windows et raccourcis](#windows)
- [Notifications](#notifications)
- [Configuration requise](#requirements)
- [Installation et mise à niveau](#install)
- [Protection des données et restauration du lanceur](#recovery)
- [Confidentialité](#privacy)
- [Langues](#languages)
- [Développement et documentation](#development)
- [Licence](#license)

<a id="wallpaper"></a>

## Diaporama et transitions

Choisissez un dossier d’images local, l’intervalle, l’ordre aléatoire et le mode d’affichage Windows. Le diaporama suit une programmation alignée sur l’horloge ; changer manuellement d’image ne la réinitialise pas. Mettez en pause/reprenez ou épinglez le fond actuel. Ouvrez l’image ou son dossier avec l’application ou le gestionnaire de fichiers par défaut. Les changements externes sont détectés.

Les transitions s’affichent derrière les icônes : balayage, glissement, fondu, zoom, séparation, rideau ou aléatoire. Réglez la durée et les directions ou le zoom avant/arrière applicables. Le mode aléatoire sélectionne l’effet et ses variantes à chaque changement. Les images peuvent être centrées, répétées, étirées, ajustées, remplies ou étendues sur plusieurs écrans. Historique et exclusion : [Intégration Windows](#windows).

<a id="fullscreen"></a>

### Pause en plein écran

Wallpaper Control peut réduire automatiquement l'activité en
arrière-plan lorsqu'une application est en plein écran.

-   Détecte les applications en plein écran sur tous les moniteurs
    connectés
-   Met en pause les changements automatiques de fond d'écran et les
    animations de transition
-   Suspend les actualisations régulières des widgets de bureau
-   Reporte les vérifications automatiques de mises à jour
-   Utilise une détection de sortie du plein écran stabilisée et replace les widgets correctement dans l'ordre du
    bureau après la reprise
-   Un bref Alt-Tab ne relance donc pas immédiatement l'activité
    suspendue
-   Un diaporama mis en pause manuellement reste en pause à la fin du
    mode plein écran
-   La détection du plein écran est activée par défaut et peut être
    désactivée dans les paramètres

La collecte du presse-papiers et la surveillance des e-mails continuent pendant la pause automatique en plein écran. Le presse-papiers peut être suspendu séparément et les notifications e-mail différées jusqu’à la sortie du plein écran.

<a id="video"></a>

## Fonds d’écran vidéo

Utilisez une vidéo locale MP4/H.264 comme fond de bureau.

-   **libmpv avec D3D11** est le moteur Standard et offre des boucles
    presque transparentes
-   **Media Foundation / MFPlay** reste disponible comme moteur de
    Compatibilité
-   Affichage Fill plein écran sans déformation
-   Lecture en boucle avec son optionnel et volume réglable
-   Pause/reprise manuelle et pause automatique en plein écran
-   La vidéo est affichée derrière les icônes et widgets et prend en
    charge **Afficher le bureau** / **Win+D**
-   Récupération limitée après perte de la connexion au bureau, y
    compris après un redémarrage d'Explorer
-   Choisir Diaporama d'images ou Fond d'écran vidéo active
    immédiatement le mode
-   Une nouvelle vidéo démarre immédiatement et la vidéo actuelle peut
    être redémarrée
-   Le mode vidéo enregistré est restauré automatiquement au démarrage
-   Sans vidéo valide, le fond d'image sûr reste actif
-   Le runtime Standard est vérifié strictement ; s'il manque ou est
    endommagé, le moteur de Compatibilité est utilisé de façon visible
    sans modifier la préférence

Le moteur Standard utilise le runtime minimal libmpv fourni. Ses
bibliothèques natives sont installées séparément de l'exécutable
single-file.

En mode vidéo, les widgets d’information sur le fond et de passage au fond suivant sont masqués temporairement, car ils concernent les images. Les widgets activés réapparaissent au retour au diaporama ; réglages et positions sont conservés.

<a id="visitor"></a>

## Mode Visiteur

Choisissez une image, une vidéo MP4 ou un dossier de médias réservé aux visiteurs. Le mode Visiteur empêche le diaporama normal de remplacer ce contenu et propose son propre widget d’activation.

-   Choisir une image, une vidéo MP4 ou un dossier de médias distinct
-   Commander le diaporama visiteurs : pause/reprise, intervalle, ordre aléatoire, épinglage et actions Suivant/Précédent
-   Conserver le widget de passage au fond suivant lorsqu’il est activé et qu’un dossier visiteurs est utilisé
-   Utiliser les réglages existants d’affichage et de transition sans modifier l’état normal à restaurer
-   Garder le rejet d’images et l’historique normal des fonds indisponibles en mode Visiteur
-   Copier l’image normale actuelle uniquement si un dossier visiteurs existant est configuré ; conserver les originaux et numéroter les fichiers en cas de conflit de nom
-   Empêcher les changements habituels et la planification de remplacer les médias visiteurs
-   Conserver le mode actif après le redémarrage de l’application
-   Restaurer l’état de lecture normal précédent à la désactivation, selon les données disponibles
-   Conserver la dernière image sûre ou une image vidéo comme fond Windows à la fermeture
-   Enregistrer un instantané vidéo toutes les 15 secondes ; un arrêt forcé conserve le dernier instantané réussi
-   Utiliser un raccourci configurable et un widget de bureau personnalisable
-   Masquer le titre du widget pour afficher uniquement un interrupteur compact

<a id="widgets"></a>

## Widgets de bureau

Activez et configurez les widgets dans **Widgets**. Ils font partie du bureau, disposent d’un placement/verrouillage indépendant et conservent leurs réglages. Beaucoup proposent Minimal, Clean et Glow.

L’apparence est prévisualisée immédiatement. **Enregistrer** la confirme ; **Abandonner** rétablit l’apparence, la position et la taille non confirmées. **Réinitialiser** réinitialise les réglages affichés. **Les opérations sur les données ont leurs propres règles :** création, activation, suppression, ordre, déplacements de dossiers et conversions du lanceur sont enregistrés dès leur réussite. Le bouton Abandonner externe ne les annule pas. Les autres gestionnaires enregistrent également leurs actions explicites sur les données. L’apparence du lanceur reste une prévisualisation propre au widget jusqu’à l’enregistrement.

| Widget — lien vers la description |
|---|
| [Power-Widget](#power) |
| [Horloge](#clock) |
| [Système](#system) |
| [Météo](#weather) |
| [Calendrier](#calendar) |
| [Site web](#web) |
| [Info du fond d’écran](#wallpaper-info) |
| [Suivi des colis](#packages) |
| [Twitch](#twitch) |
| [Notes et rappels](#notes) |
| [Petit mot](#pinned-notes) |
| [PriceWatch](#pricewatch) |
| [Flux](#feeds) |
| [Lecture en cours](#now-playing) |
| [Presse-papiers](#clipboard) |
| [Lanceur rapide](#launcher) |
| [Veille des e-mails](#email) |
| [Fond suivant](#next-wallpaper) |
| [Mode visiteurs](#visitor) |

<a id="power"></a>

### Power-Widget

Créez des instances indépendantes dans **Widgets → Power-Widget**. Chaque bouton exécute une seule action : **Arrêter, Mettre en veille, Veille prolongée, Redémarrer, Verrouiller l’ordinateur ou Fermer la session**. Ajoutez, dupliquez, activez/désactivez et supprimez les boutons. Titre/visibilité, position/verrouillage, tailles du bouton/de l’icône, couleurs, style et opacité du fond jusqu’à 0 % sont individuels. L’aperçu suit Enregistrer/Abandonner ; configurer ou déplacer n’exécute aucune action.

La confirmation, active par défaut, nomme l’action et propose Annuler par défaut. Un verrou commun rejette les clics répétés entre instances. Disponibilité, droits et stratégies sont vérifiés ; la veille prolongée indisponible n’est pas activée et aucune autre action n’est substituée. Arrêt/redémarrage/fermeture de session ne forcent pas les autres programmes à quitter. Les confirmations/erreurs restent dans la zone de travail du moniteur. Titre masqué : une infobulle localisée indique l’action réelle, même si une autre application est active ; titre visible : pas d’infobulle supplémentaire.

<a id="snapping"></a>

### Alignement magnétique

- Alignement des bords et des axes centraux, ou espacement constant de 10 pixels
- Alignement horizontal et vertical indépendants
- Tolérance adaptée au DPI, hystérésis et guides visuels
- Maintenir **Alt** pendant le déplacement pour désactiver temporairement l’aimantation
- Activation ou désactivation globale dans les paramètres

<a id="clock"></a>

### Horloge

L'horloge de bureau propose :

-   Affichage des heures et minutes
-   Secondes optionnelles
-   Format de date localisé
-   Taille réglable
-   5 thèmes visuels sélectionnables
-   Positionnement libre
-   Verrouillage optionnel de la position

L'horloge utilise automatiquement la langue sélectionnée dans Wallpaper
Control.

<a id="system"></a>

### Système

Le widget Système offre directement sur le bureau un aperçu des
principales informations matérielles et système.

Il peut afficher :

-   Utilisation du CPU
-   Température du CPU
-   Utilisation de la RAM
-   Utilisation du GPU
-   Température du GPU
-   Utilisation de la VRAM
-   Activité réseau en téléchargement
-   Activité réseau en envoi
-   Utilisation des lecteurs

Le widget comprend des barres graphiques compactes et propose les styles
**Minimal**, **Clean** et **Glow**.

La surveillance matérielle fonctionne de manière asynchrone afin que les
mises à jour des capteurs n'affectent ni les transitions ni la
réactivité de l'application principale.

Plusieurs lecteurs locaux sélectionnés peuvent être affichés séparément. Le seuil d’alerte d’espace libre est réglable (10 % par défaut) et l’indicateur devient rouge en dessous de ce seuil.

<a id="weather"></a>

### Météo

Le widget Météo affiche les informations météorologiques actuelles
directement sur le bureau.

Il peut afficher :

-   Température actuelle
-   Température ressentie
-   Conditions météorologiques actuelles
-   Humidité
-   Précipitations
-   Vitesse du vent
-   Prévisions optionnelles sur 3 jours

Les données météorologiques sont fournies par **Open-Meteo** et ne
nécessitent aucune clé API.

Le lieu peut être configuré dans les paramètres et les informations
météo peuvent être actualisées automatiquement à des intervalles
sélectionnables.

Le widget Météo propose les styles **Minimal**, **Clean** et **Glow** et
peut être positionné et verrouillé indépendamment.

<a id="calendar"></a>

### Calendrier

Le widget Calendrier offre un aperçu compact des rendez-vous à venir
directement sur le bureau.

Les données sont chargées à partir de flux **iCalendar / ICS** en
lecture seule.

Fonctionnalités :

-   Gestion individuelle des sources de calendrier avec nom, couleur,
    type et état d'activation propres
-   Prise en charge de plusieurs sources de calendrier ICS
-   Migration automatique des sources existantes vers le nouveau format
-   Les événements utilisent la couleur attribuée à leur source de
    calendrier
-   Rendez-vous avec horaire
-   Événements sur toute la journée
-   Événements récurrents
-   Événements sur plusieurs jours
-   Les événements sur plusieurs jours sont affichés pour chaque journée
    concernée
-   Plusieurs rendez-vous le même jour sont regroupés
-   Affiche les prochains jours contenant réellement des rendez-vous
-   Les jours vides sont ignorés
-   Affichage optionnel du lieu de l'événement
-   Dimensionnement automatique du widget selon les rendez-vous affichés
-   Hauteur maximale du widget configurable
-   Contenu du calendrier défilable lorsque la hauteur maximale
    configurée est atteinte
-   Défilement à la molette, barre de défilement déplaçable et
    défilement par page
-   En-tête et pied de page fixes pendant le défilement
-   Intervalle d'actualisation configurable
-   Styles **Minimal**, **Clean** et **Glow**
-   Positionnement et verrouillage indépendants

Les adresses ICS privées sont stockées sous forme chiffrée à l'aide de
la **Windows Data Protection API (DPAPI)** pour l'utilisateur Windows
actuel.

Les URL de calendriers privés sont masquées par défaut dans les
paramètres et peuvent être affichées explicitement pour être consultées
ou modifiées.

Wallpaper Control lit uniquement les flux de calendrier et ne modifie
aucune donnée.

#### 🎌 Calendriers de jours fériés

Des sources ICS distinctes peuvent être configurées comme calendriers de
jours fériés.

Les jours fériés sont mis en évidence visuellement et placés
automatiquement avant les rendez-vous normaux du même jour, afin de
faciliter leur identification.

Plusieurs sources de calendriers normaux et de jours fériés peuvent être
combinées dans le même widget Calendrier.

Les actualisations du calendrier résistent aux défaillances temporaires
des flux. Les événements déjà chargés restent visibles lorsqu'une source
devient indisponible, tandis que les flux disponibles continuent d'être
actualisés. Wallpaper Control indique lorsque les données mises en cache
peuvent être obsolètes et supprime l'avertissement dès que toutes les
sources configurées ont été actualisées avec succès. Les événements en
cache sont conservés pendant la session actuelle.

<a id="web"></a>

### Site web

Le widget Web intègre directement sur le bureau un site configuré grâce
à **Microsoft WebView2**.

-   Adresse HTTP/HTTPS et nom d'affichage configurés uniquement depuis
    l'espace Widgets
-   Zoom réglable et interaction avec le site optionnelle
-   Profil de navigateur persistant pour les cookies et sessions
-   Redimensionnement libre depuis tous les bords et coins et
    déplacement via l'en-tête personnalisé
-   Repli en barre de titre compacte et restauration de la taille
    précédente sans rechargement inutile
-   Rechargement manuel de la page affichée
-   Mémorisation de la position, de la taille déployée et de l'état
    replié
-   **Verrouiller position/taille** et **Autoriser l'interaction avec le
    site** sont indépendants
-   États de chargement/erreur localisés ; fenêtres contextuelles et
    téléchargements bloqués

WebView2 conserve cookies et sessions dans un profil de navigateur persistant ; des identifiants peuvent également y rester. WallpaperControl ne fournit pas son propre coffre de mots de passe. Le widget prend en charge Afficher le bureau et la gestion du plein écran.

<a id="wallpaper-info"></a>

### Info du fond d’écran

Le widget compact Informations sur le fond d'écran peut afficher le nom
du fond actuel, son nombre d'affichages et le nombre total de fonds
disponibles. Une seconde ligne optionnelle ajoute la moyenne, le total
des affichages et le record. La taille de police est réglable de
**10--24 px**. Les extensions et plusieurs suffixes séparés par des
virgules peuvent être masqués uniquement dans le nom affiché. Les noms
longs sont automatiquement raccourcis. Le widget prend en charge
**Minimal**, **Clean** et **Glow**.

<a id="packages"></a>

### Suivi des colis

-   Suivi via **Ship24**
-   Ajout, renommage, modification et suppression des envois
-   État détaillé, historique des événements et estimation de livraison
    disponible
-   Actualisation manuelle et automatique toutes les **15, 30, 60 ou 120
    minutes**
-   Respect du plein écran, de la suspension/reprise et des envois déjà
    livrés
-   Protection contre les actualisations simultanées et les requêtes
    répétées inutiles
-   Erreurs claires pour les identifiants, le quota, les limites de
    requêtes et le réseau
-   Configuration Ship24 avec test de connexion ; la clé API est
    chiffrée pour l'utilisateur Windows actuel
-   La dernière actualisation correspond à la dernière requête réussie
    même si l'état n'a pas changé
-   Données locales avec sauvegarde et récupération en cas de corruption
-   Position, verrouillage et hauteur maximale configurables, avec
    **Minimal**, **Clean** et **Glow**

#### Colis livrés et notifications

Les colis livrés sont regroupés dans une section repliable **Livré**
afin que les envois actifs restent immédiatement visibles. Les éléments
livrés sont conservés et peuvent toujours être développés si nécessaire.

Des notifications facultatives peuvent signaler les changements d'état.
Un clic sur une notification de colis ouvre les détails de l'envoi
correspondant.

#### Amazon Logistics

Les numéros Amazon Logistics **DE** et **TBA** pris en charge sont
reconnus localement et ne consomment pas de requêtes Ship24. Les détails
en direct restent disponibles sur Amazon. Ces envois peuvent être
marqués manuellement comme livrés et ce marquage peut être annulé.

Un colis livré rejoint le groupe des colis livrés après minuit au début du jour suivant ; il y reste consultable.

<a id="twitch"></a>

### Twitch

Le widget Twitch affiche les chaînes que vous suivez et qui sont
actuellement en direct.

-   Connexion du compte Twitch directement depuis Wallpaper Control
-   Affichage de l'image de profil, du nom de la chaîne, de la
    catégorie, du nombre de spectateurs et de la durée actuelle du
    direct
-   Un clic sur une chaîne l'ouvre dans le navigateur par défaut
-   Intervalle d'actualisation de **1, 5, 10 ou 15 minutes**
-   Actualisations alignées sur les minutes pleines, avec une
    vérification immédiate au démarrage
-   États distincts pour le chargement, l'absence de connexion et
    l'absence de chaînes en direct
-   Notification facultative lorsqu'une chaîne suivie passe en direct
-   Les directs déjà actifs au démarrage ne déclenchent pas de
    notification et les doublons sont évités
-   Les images de profil sont mises en cache en mémoire avec une image
    de remplacement si nécessaire
-   Hauteur maximale configurable avec défilement
-   Prend en charge les styles **Minimal**, **Clean** et **Glow**

L'authentification Twitch utilise le flux public par code d'appareil et
ne demande que l'autorisation nécessaire pour lire les chaînes suivies.

<a id="notes"></a>

### Notes et rappels

Dans **Répétition → Personnalisée**, choisissez **Dates fixes depuis la date de début** (choix existant par défaut) ou **Intervalle après validation**. La seconde option calcule la prochaine échéance depuis le jour réel de validation : sept jours, note cochée le 10 décembre → 17 décembre. Une validation anticipée ou tardive utilise ce jour réel ; l’heure choisie est conservée. La première échéance reste la date définie. Une note non terminée reste en retard ; une fois cochée, elle disparaît jusqu’à la prochaine échéance. Modifications et redémarrages conservent la date calculée.

Le nouveau mode nécessite la version 5 du document de notes. Les anciennes applications refusent ce format au lieu de le convertir silencieusement en calendrier fixe. Conservez une sauvegarde complète avant mise à jour ou retour à une ancienne version. Sans le nouveau mode, la version existante du document est conservée.

Créez, modifiez, terminez, rouvrez ou supprimez des tâches avec titre, description et date/heure facultative. Répétition : aucune, quotidienne, mensuelle, annuelle ou intervalle positif en jours, semaines, mois ou années. Pour les dates fixes, le calcul conserve la référence initiale pour éviter une dérive aux fins de mois et années bissextiles ; dates/intervalles invalides refusés.

Les tâches récurrentes apparaissent à échéance, les tâches en retard restent jusqu’à leur achèvement. Celui-ci programme la prochaine occurrence future. Les tâches terminées aujourd’hui sont regroupées avec leur heure. Les rappels s’affichent à l’échéance ou 5/10 minutes avant, sans prendre le focus ; le plein écran les diffère. Terminer, Fermer et Plus tard/report sont disponibles ; états de rappel/report conservés au redémarrage. Le contenu défile sous un en-tête fixe, avec hauteur maximale réglable. Les données JSON locales disposent de sauvegardes et d’une protection des fichiers endommagés. Ce gestionnaire est distinct du [Petit mot](#pinned-notes).

<a id="pinned-notes"></a>

### Petit mot

Activez la création de messages dans **Widgets → Petit mot**, puis **Laisser un message …**. Plusieurs notes indépendantes imitent du papier manuscrit à coin replié avec une punaise de couleur aléatoire. Déplacez chaque note ; double-cliquez sur le papier pour la modifier, cliquez sur la punaise pour la retirer. Entrée enregistre/épingle ; Maj+Entrée insère un saut de ligne. Le texte revient à la ligne et rétrécit jusqu’à un minimum lisible ; un texte trop long est refusé plutôt que coupé. Messages, positions et couleurs persistent. La capacité dépend des zones de travail et du DPI Windows ; moins d’espace ne supprime pas les notes existantes. Ce sont des messages persistants, sans échéance.

<a id="pricewatch"></a>

### PriceWatch

- Rechercher des jeux, les ajouter ou les retirer d’une liste persistante ; pochettes et défilement des titres longs.
- Détails redimensionnables avec développeur, éditeur et date de sortie ; taille mémorisée et verrouillable.
- Définir, modifier ou supprimer un prix cible par jeu.
- Sept boutiques sélectionnables : **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store et EA Store**.
- Jusqu’aux trois offres valides les moins chères dans le widget, toutes les boutiques sélectionnées dans les détails ; prix, remises, liens et exclusion des offres invalides ou expirées.
- Actualisation manuelle avec conservation des prix en cas d’échec ; contrôle automatique à **08:00 et 20:00** lorsque le programme et le widget fonctionnent, rattrapage au démarrage si nécessaire.
- Notifications Windows au prix cible, suppression persistante des doublons ; surveillance et notifications configurables séparément.
- Historique sur **7, 30 et 90 jours**, filtres de boutiques propres au graphique, courbes lissées, couleurs, légende, ligne de prix cible et détails des points par infobulle ou clavier.
- Distinction des prix historiques fournis, observations locales et dernier prix relevé ; stockage supplémentaire des observations dans SQLite.
- Styles **Minimal**, **Clean**, **Glow** et adaptation DPI.

<a id="feeds"></a>

### Flux

- Flux RSS et Atom avec images et aperçu des articles
- Gestion de plusieurs sources ; affichage d’un flux ou de tous les flux
- Vue en liste, premier article mis en avant ou titres uniquement
- Filtres : jour, semaine, mois ou toutes les entrées
- Intervalles d’actualisation réglables et notifications facultatives par flux, signalées par une cloche dans la gestion

<a id="now-playing"></a>

### Lecture en cours

- Pochette, titre, artiste, album et progression des sessions multimédias Windows compatibles
- Précédent, lecture/pause et suivant ; sélection automatique ou manuelle de la source
- Réglage facultatif du volume système avec la molette
- Détection des pochettes et noms d’applications lisibles au lieu d’identifiants techniques
- Affichage stable lors des changements de piste ; délai de cinq secondes avant masquage après disparition d’une session
- Si le masquage sans session est activé, les erreurs multimédias disparaissent aussi après cinq secondes ; une nouvelle session réaffiche le widget

<a id="clipboard"></a>

### Presse-papiers

- Conserver 5, 10, 20 ou 50 textes **uniquement en RAM** ; l’historique de texte est effacé à la désactivation ou à la fermeture
- Capturer les images compatibles du presse-papiers, notamment les captures avec Impr. écran ou Win + Maj + S
- Afficher des miniatures proportionnelles avec les textes ; cliquer pour recopier l’original sans collage automatique
- Recopier sans changer la position dans l’historique ; afficher le texte complet, supprimer un élément ou tout effacer
- Enregistrer les captures localement en PNG sans perte, indépendamment de leur source
- Choisir 10, 20 ou 50 captures et une durée de 1 heure, 24 heures, 7 jours ou jusqu’à suppression manuelle
- Capture et conservation après redémarrage activées par défaut : **20 images pendant 24 heures** ; les deux options peuvent être désactivées
- Nettoyage automatique des captures expirées ou excédentaires ; la suppression d’une capture efface aussi son fichier
- La pause manuelle arrête textes et images, sans récupération rétroactive à la reprise
- La collecte continue pendant la pause automatique en plein écran ; le widget reste utilisable lorsque d’autres dialogues sont ouverts
- Respect des indicateurs de confidentialité Windows pris en charge, sans détection fiable des mots de passe

<a id="email"></a>

### Veille des e-mails

Activez le widget, configurez un compte IMAP, ajoutez des règles et enregistrez. Le test de connexion permet de vérifier les paramètres avant la surveillance.

- Connexion sécurisée TLS (habituellement port 993) ou STARTTLS (port 143) ; les ports standard suivent le choix de sécurité, les ports personnalisés sont conservés
- Filtrer par adresse complète, domaine exact d’expéditeur (avec ou sans `@`) et/ou texte dans l’objet ; les sous-domaines sont exclus des règles de domaine
- Les conditions d’expéditeur et d’objet d’une règle doivent toutes deux correspondre ; toute règle active correspondante peut déclencher une notification
- Afficher expéditeur, objet, heure de réception et aperçu facultatif en texte brut, avec défilement
- Garder les notifications jusqu’à leur fermeture ou les masquer automatiquement ; les différer en plein écran sans interrompre la surveillance
- Choisir Magical, Premium, Fanfare ou aucun son et écouter un **aperçu**
- Sélectionner une messagerie de bureau détectée, avec indication du logiciel par défaut de Windows, ou choisir un autre exécutable
- **Ouvrir la boîte de réception** active si possible une fenêtre existante ou lance le logiciel ; sans logiciel sélectionné, une adresse HTTPS de webmail facultative peut être utilisée
- Aucune adresse web n’est obligatoire ; laisser les deux cibles vides masque le lien
- Connexion par mot de passe/mot de passe d’application ; OAuth et la surveillance de plusieurs comptes ne sont pas inclus

L’accès est en lecture seule : aucun message n’est marqué comme lu, déplacé ou supprimé. Utilisez le nom de serveur officiel du fournisseur et un certificat valide. Les identifiants sont protégés pour votre utilisateur Windows ; aucune archive locale des e-mails n’est créée.

<a id="next-wallpaper"></a>

### Fond suivant

Le widget Fond d'écran suivant fournit un bouton compact permettant de
passer immédiatement au fond d'écran suivant.

Il propose les styles **Minimal**, **Clean** et **Glow**. Les
changements sont immédiatement visibles dans l'aperçu en direct et le
style choisi est mémorisé entre les sessions. Le style par défaut est **Minimal**.

Il peut être positionné et verrouillé indépendamment des autres widgets
et utilise la même logique de changement et de transition que
l'application principale.

<a id="launcher"></a>

## Lanceur rapide 2.0

La version 2.8.2 réduit les validations de sauvegarde/récupération répétées au sein d’une inspection, ce qui accélère les modifications structurelles et la préparation du lanceur au démarrage. Enregistrement immédiat confirmé, sauvegardes complètes avec ressources, contrôles d’intégrité et points de récupération indépendants sont conservés. Le schéma du lanceur ne change pas. Les délais dépendent du profil, du stockage et de la charge du système.

### Cibles et importation

Lancez programmes, raccourcis Windows, fichiers, dossiers et sites HTTP/HTTPS. Les programmes directs acceptent arguments et répertoire de travail facultatifs ; les raccourcis conservent leurs paramètres intégrés. Importez depuis le bureau, l’Explorateur ou le menu Démarrer par glisser-déposer. Modifiez, dupliquez, supprimez et réorganisez les entrées.

### Widgets indépendants et apparence

Créez, activez/désactivez, renommez, dupliquez et supprimez des lanceurs dans la gestion des widgets. Désactiver masque sans supprimer les entrées. Chaque widget possède titre, position, dimensions, apparence et verrouillage. Masquez le titre, affichez seulement les icônes ou aussi les noms ; tailles d’icônes 24/32/48/64. Disposition automatique et dimensions indépendantes sont possibles. Le réglage reste **2–6 colonnes** ; un widget étroit peut en afficher moins, avec défilement si nécessaire. L’ancienne limite de 100 entrées ne s’applique plus au document 2.0 actif, mais les validations et budgets de ressources restent en vigueur : pas de capacité illimitée. La suppression de tout le widget et de ses entrées demande une confirmation portant son nom ; les autres widgets restent intacts.

### Dossiers et mini-lanceurs

Créez des dossiers imbriqués explicitement ou maintenez un lanceur simple sur le centre d’un autre pour les regrouper ; le bord sert à réordonner. Les dossiers ouvrent une cascade de mini-fenêtres reliées ; revenez au parent et glissez entre niveaux. Modifiez, dupliquez ou supprimez un dossier, en conservant éventuellement son contenu dans le parent. **Seul un dossier réduit de deux entrées à une par une suppression ou un déplacement réel est dissous**, en remontant l’entrée restante. Les dossiers vides ou déjà à une entrée ne sont pas dissous au chargement, à l’ajout ou à la copie.

Chaque mini-lanceur se déploie depuis son icône de dossier et y revient en environ 180 ms, avec zoom/fondu et effet d’entonnoir souple, y compris aux niveaux imbriqués. Un changement termine la fermeture précédente avant d’ouvrir le dernier choix ; Échap ou un clic extérieur annule l’ouverture en attente. Le focus de la fenêtre principale est préservé. L’ouverture au survol pendant un glisser-déposer reste immédiate ; le réglage Windows des animations de menus est respecté.

### Lancements multiples

Un clic exécute une liste ordonnée de façon asynchrone, sans bloquer l’interface. Ajoutez des cibles par glisser-déposer ; modifiez, dupliquez, retirez ou réordonnez les tâches dans l’éditeur. Chaque tâche peut attendre après son traitement, sauf la dernière ; échecs et sauts utilisent aussi ce délai si la séquence continue. Continuer après erreur est le défaut ; arrêter sur erreur est facultatif. Progression, infobulles et bilan indiquent les tâches lancées, ignorées, échouées ou non exécutées. Des clics répétés ne lancent pas deux fois la même séquence ; des séquences indépendantes peuvent fonctionner simultanément. Les modifications valent pour l’exécution suivante. Supprimer le widget propriétaire ou quitter annule les lancements/attentes restants, **sans arrêter les programmes déjà lancés**.

Ignorer les programmes en cours est activé pour les nouvelles tâches. Le contrôle fiable se limite aux chemins d’exécutables directs ; arguments/profils ne sont pas comparés et l’identité des processus des raccourcis n’est pas déduite. Si l’état est inaccessible/inconnu, la cible est lancée.

### Glisser-déposer et conversions

Déplacez dans un widget, entre dossiers/mini-lanceurs ou entre widgets indépendants. Sans touche : déplacer ; **Ctrl** : copier ; **Échap** : annuler. Changez Ctrl pendant le geste ; le retour visuel distingue les modes. Les dossiers imbriqués et lancements multiples sont copiés intégralement avec des identités indépendantes ; les ressources immuables d’icônes/raccourcis peuvent être partagées. Le déplacement sortant entre widgets et la conversion d’un propriétaire occupé sont bloqués pendant sa séquence ; une copie est une autre opération et ne doit pas l’arrêter.

Transformez un dossier en lanceur indépendant ou déplacez un lanceur dans un autre sous forme de dossier. Contenu et apparence pertinente sont conservés ; la position cible peut être adaptée. Les dossiers/widgets vides ou à une entrée sont des conversions valides, sans aplatissement automatique. La source n’est retirée qu’après réussite.

### Icônes et noms

Les icônes de programme sont détectées automatiquement. Celles des sites sont téléchargées et mises en cache localement, avec une icône de remplacement si nécessaire. Choisissez PNG, JPG, ICO ou WEBP ; images et raccourcis importés deviennent des copies locales gérées. Prévisualisez les icônes et acceptez éventuellement les noms suggérés sans écraser vos propres noms. Les icônes/noms automatiques utilisent le réseau ; voir [Confidentialité](#privacy).

<a id="android"></a>

## Android Remote

WallpaperControl Remote **1.1.7** nécessite Android 12+ ARM64 ; son interface est actuellement allemande. Installez l’APK en mise à jour sans désinstallation pour conserver l’association.

Sur le PC, activez WallpaperControl Remote dans les réglages généraux et choisissez un adaptateur physique privé ; le serveur HTTPS local est désactivé par défaut. Associez par QR, comparez les codes et confirmez sur le PC. Une règle de pare-feu Windows limitée est facultative. Renommez/révoquez les appareils et leurs droits, dont le droit distinct de désactiver le mode Visiteur.

Commandez mode Visiteur, pause/reprise, image suivante, intervalle, aléatoire, affichage et vidéo configurée. L’état est synchronisé ; association et reconnexion résistent aux interruptions réseau/hôte. Recherche locale, aide à l’adresse manuelle, diagnostic et licences sont inclus. Les widgets Android 1×1 et 2×1 activent le mode Visiteur ; désactiver exige état récent, droit et confirmation. États hors ligne/inconnus/périmés visibles ; pas de rejeu aveugle des échecs.

Épinglage du certificat TLS et accès propres à chaque appareil protègent la liaison. Secrets Windows sous DPAPI, identifiants Android sous SecureStorage/Keystore. Il s’agit du réseau local, pas d’un bureau distant dans le cloud.

<a id="statistics"></a>

## Statistiques

Wallpaper Control conserve des statistiques persistantes sur les fonds
d'écran affichés par son diaporama.

Le tableau de bord des statistiques peut afficher :

-   Nombre total d'affichages pour chaque fond d'écran
-   Date du dernier affichage de chaque fond d'écran
-   Part des affichages et classement de popularité
-   Statistiques pour aujourd'hui, hier, les 7 derniers jours et les 30
    derniers jours
-   Fonds d'écran les plus et les moins affichés
-   Nombre moyen d'affichages
-   Régularité de la distribution
-   Temps moyen de réapparition
-   Graphique Top 10
-   Fonds d'écran jamais affichés ou non affichés depuis longtemps

Les statistiques sont stockées localement et conservées après le
redémarrage de l'application.

Les statistiques sont chargées avant les composants qui peuvent les enregistrer au démarrage. Les dates initiales de suivi sont conservées, sans inventer des périodes antérieures. Une sauvegarde valide peut remplacer une lecture principale endommagée, avec avertissement sur les comptes récents éventuellement absents. Les originaux endommagés sont protégés. Si aucune source n’est lisible/valide, les statistiques restent indisponibles et les écritures sont bloquées au lieu d’enregistrer un état vide. Les échecs de sauvegarde sont signalés ; des changements récents peuvent rester en mémoire. Suppression individuelle/réinitialisation avec confirmation. L’historique perdu n’est pas reconstitué automatiquement ; aucune récupération universelle n’est garantie.

<a id="windows"></a>

## Intégration Windows et raccourcis

La fenêtre sépare fond d’écran, widgets, paramètres et informations sur l’application. Choisissez thème système, clair ou sombre, opacité et position mémorisée. Taille fixe adaptée au DPI, avec réduction. Le fonctionnement dans la zone de notification laisse l’application active ; la fermeture vers cette zone fait que X masque seulement. Double-clic sur l’icône pour restaurer, Quitter pour arrêter complètement.

Démarrage Windows facultatif et gestionnaire de fichiers par défaut sont pris en charge. Une instance principale par utilisateur Windows. À la sortie, la gestion native du fond d’écran est rétablie.

Les raccourcis globaux commandent fond suivant, pause/reprise, ouverture de l’emplacement du fichier et exclusion. Ils sont personnalisables/désactivables ; doublons et refus Windows sont signalés. Exclusion par défaut : Ctrl+Alt+Maj+R. L’historique récent est limité à la session, permet ouverture et aperçu et s’efface à la sortie complète.

Redémarrer, arrêter ou fermer la session Windows ne passe plus par la fermeture asynchrone ordinaire vers la zone de notification, qui pouvait opposer un veto involontaire. Une annulation laisse WallpaperControl en fonctionnement. Une fin de session confirmée sauvegarde position/statistiques et termine les opérations des lanceurs/médias, sans valider les réglages non enregistrés ni afficher de dialogue statistique bloquant. D’autres programmes peuvent encore empêcher l’arrêt ; une fin forcée ou une panne matérielle ne garantit pas la conservation de tout état.

<a id="reject-history"></a>

### Écarter des fonds d’écran

Le fond d'écran actuel ne vous plaît pas ?

Wallpaper Control passe d'abord au fond d'écran suivant et attend la fin
du changement avant de déplacer l'image indésirable dans un dossier
`Aussortiert`. L'écartement est temporairement désactivé lorsqu'une
transition est déjà en cours afin d'éviter que l'image affichée ne soit
déplacée avant la fin de la transition.

La destination peut se trouver dans le dossier de fonds d'écran actuel
ou être configurée comme dossier global d'écartement.

Vous avez écarté la mauvaise image par erreur ? La dernière action peut
être annulée pendant la session actuelle.

<a id="external-control"></a>

### Contrôle externe

Wallpaper Control peut recevoir des commandes d'applications externes,
de scripts, de raccourcis ou d'outils de bureau pendant son
fonctionnement.

#### Fond d'écran suivant

La commande suivante est prise en charge :

``` text
WallpaperControl.exe --next
```

Cette commande envoie une requête à l'instance Wallpaper Control en
cours et passe immédiatement au fond d'écran suivant.

Wallpaper Control fonctionne en une seule instance pour l'utilisateur
Windows actuel. Un nouveau lancement normal ramène la fenêtre principale
existante au premier plan. Les communications de commandes telles que
`--next` sont limitées à l'utilisateur actuel, et les requêtes mal
formées, trop volumineuses ou bloquées sont rejetées sans empêcher les
commandes suivantes.

Les requêtes externes utilisent la même gestion du diaporama, de la
planification et des transitions que les changements déclenchés
directement dans Wallpaper Control.

Cela permet d'intégrer Wallpaper Control à des scripts personnalisés,
lanceurs, outils d'automatisation ou autres applications de bureau sans
ouvrir la fenêtre principale.

#### État du widget Horloge

Les applications externes peuvent déterminer si l'horloge native de
Wallpaper Control est activée en lisant :

``` text
HKEY_CURRENT_USER\Software\WallpaperControl
```

Valeur du Registre :

``` text
ClockWidgetEnabled
```

Valeurs :

``` text
0 = Widget Horloge natif désactivé
1 = Widget Horloge natif activé
```

Cela permet aux applications externes ou outils de bureau d'adapter leur
comportement selon que l'horloge native de Wallpaper Control est activée
ou non.

La valeur du Registre représente le paramètre enregistré du widget. Les
modifications d'aperçu effectuées lorsque la fenêtre des paramètres est
ouverte ne sont appliquées définitivement qu'après enregistrement.

<a id="updates"></a>

### Recherche de mises à jour

Wallpaper Control peut rechercher de nouvelles versions dans GitHub
Releases tout en laissant à l'utilisateur le contrôle des mises à jour.

-   Vérification manuelle disponible dans les paramètres
-   Vérification automatique optionnelle à chaque démarrage de Wallpaper
    Control
-   Tant que l'application reste ouverte, les vérifications automatiques
    se répètent toutes les 24 heures
-   Des boîtes de dialogue dédiées affichent la version installée et la
    dernière version disponible
-   La page de la version peut être ouverte directement lorsqu'une
    nouvelle version est disponible
-   Les vérifications automatiques peuvent être désactivées dans les
    paramètres
-   Wallpaper Control **ne télécharge ni n'installe jamais les mises à
    jour automatiquement**

Si la version installée est déjà à jour, les vérifications automatiques
restent silencieuses. Les vérifications manuelles donnent toujours un
retour.

<a id="notifications"></a>

## Notifications

Les sons de notification sont réglables **séparément pour Twitch, le suivi des colis, les flux et les notes et rappels**. Des sons supplémentaires, le son Windows par défaut et l’option Désactivé sont proposés. Les notifications Twitch indiquent directement le nom de la chaîne, par exemple « Gronkh est en direct ».

Wallpaper Control utilise un système de notifications commun pour Notes
et rappels, le suivi des colis, les flux et Twitch.

Lorsque plusieurs notifications Twitch ou de colis
arrivent ensemble, elles sont affichées successivement avec l'action de
clic appropriée. Les notifications en attente devenues obsolètes
expirent après deux minutes.

<a id="requirements"></a>

## Configuration requise

- **Windows x64 :** minimum de l’installateur Windows 10 version 1809 (build 17763). Windows 11 testé ; compatibilité Windows 10 visée mais non testée personnellement pour cette version. Pas de garantie universelle matériel/moniteurs/DPI.
- .NET 10 inclus, sans installation séparée de sa runtime.
- Le widget Web nécessite Microsoft Edge WebView2 Runtime ; une absence est signalée. Elle est distincte de .NET.
- Le moteur vidéo Standard utilise la runtime native fournie et figée ; pilotes, codecs et matériel influencent vidéo et capteurs.
- Installation pour l’utilisateur actuel sans droits administrateur. Certains capteurs ou la configuration facultative du pare-feu peuvent exiger des droits supplémentaires.
- Android Remote : Android 12+ (API 31), ARM64, PC accessible sur le réseau local.

<a id="install"></a>

## Installation et mise à niveau

1. Téléchargez l’**installateur Windows x64 de la version actuelle** ci-dessus ; comparez éventuellement SHA-256.
2. Quittez toutes les copies depuis la zone de notification. X peut ne faire que masquer.
3. Lancez l’installation pour votre utilisateur ; raccourci bureau facultatif.
4. Démarrez depuis le menu Démarrer ou le raccourci. Lancement en fin d’installation facultatif et décoché par défaut.

Dossier : `%LOCALAPPDATA%\Programs\Wallpaper Control`. L’identité stable de l’installateur conserve la continuité des mises à niveau. Réglages/statistiques sont conservés ; un démarrage automatique activé est redirigé vers l’EXE installé, une entrée absente/vide reste désactivée. Les nouveaux utilisateurs l’activent dans l’application. La désinstallation enlève programme/raccourcis et uniquement son propre démarrage automatique, mais conserve réglages/statistiques. Les dossiers portables restent intacts. Sauvegardez le profil complet avant une mise à niveau ; voir [Restauration](#recovery).

<a id="recovery"></a>

## Protection des données et restauration du lanceur

Les données 2.0 saines s’ouvrent sans remigration. La reprise des anciennes données demande examen/confirmation et conserve originaux protégés et sauvegardes locales. Les structures sont enregistrées immédiatement après confirmation du succès par l’application. Ne supprimez ni preuves de récupération ni ressources gérées pour contourner un avertissement.

L’assistant diagnostique les incohérences et propose des points vérifiés adaptés, s’ils existent. Examinez l’état cible et confirmez explicitement ; les preuves inconnues/étrangères restent bloquées. Conservez une sauvegarde complète des réglages, ressources et fichiers de récupération. Aucune absence absolue de perte ni récupération universelle n’est promise.

Les anciennes versions ne représentent pas toujours dossiers, lancements multiples, widgets indépendants et points de récupération. Démarrer un ancien EXE **n’est pas un retour sans perte**. Il faut une sauvegarde complète correspondante et une procédure distincte ; des modifications ultérieures peuvent être perdues. Ne mélangez pas anciens programmes et nouvelles données et ne les réinitialisez pas automatiquement.

<a id="privacy"></a>

## Confidentialité

Aucun compte central WallpaperControl n’est nécessaire pour les fonctions locales. Les services facultatifs ont leurs propres conditions d’accès. Les données appartiennent à l’utilisateur Windows actuel ; stockage local ne signifie **ni chiffrement intégral, ni absence de réseau**.

- **Réglages et contenu :** Registre/dossiers applicatifs contiennent widgets, cibles du lanceur, icônes/raccourcis, sauvegardes, petits mots, notes/rappels, statistiques, suivi/prix et historique de notifications. Les sauvegardes peuvent être sensibles. Petits mots et tâches ont des stockages distincts.
- **Presse-papiers :** texte en RAM uniquement ; captures PNG locales avec durée/conservation réglables. Capture et conservation au redémarrage actives par défaut (20 images, 24 heures). Indicateurs de confidentialité Windows pris en compte si disponibles ; mots de passe non détectables avec fiabilité. Supprimer une capture enlève son fichier.
- **PriceWatch :** requêtes authentifiées vers `https://api.nightmahr.de/`, avec IsThereAnyDeal comme source déclarée. Titres recherchés, identifiants de jeux et choix de boutiques/historique y sont envoyés ; illustrations depuis les hôtes retournés. Le bureau n’interroge pas directement les sept boutiques pour leurs prix. Identifiants protégés pour l’utilisateur Windows ; observations/historique locaux, notamment SQLite.
- **Flux :** requêtes vers URL RSS/Atom et hôtes d’images d’articles. Vignettes en mémoire, historique de notifications local. Un widget local ne rend pas les articles privés.
- **Météo :** Open-Meteo reçoit la localisation configurée/recherchée, sans clé API.
- **Calendrier :** lecture des URL ICS configurées ; adresses privées protégées par DPAPI, événements pouvant rester en cache de session. Les fournisseurs reçoivent les requêtes.
- **Twitch :** autorisation OAuth/appareil, API et images Twitch pour les chaînes suivies en direct. Jetons protégés pour l’utilisateur ; déconnectez/révoquez si nécessaire.
- **Colis :** Ship24 reçoit les demandes prises en charge et l’identifiant API configuré/protégé. Les numéros Amazon Logistics DE/TBA reconnus sont classés localement, sans Ship24 ; ouvrir les détails en direct contacte Amazon dans le navigateur.
- **Web :** WebView2 contacte site et ressources tierces et conserve cookies/sessions dans un profil local persistant. Ne supposez pas l’anonymat ni l’absence d’identifiants. L’application n’implémente pas son propre coffre de mots de passe. Popups, téléchargements et demandes d’autorisations bloqués.
- **Mises à jour et lanceur :** recherche facultative sur GitHub, sans téléchargement/installation automatique. Icônes et noms automatiques contactent les sites saisis et les hôtes d’images candidats ; images importées copiées localement.
- **E-mails :** connexion IMAP avec mot de passe/mot de passe d’application protégé pour l’utilisateur. Affichage/notifications des correspondances, sans modifier les messages du serveur ni créer d’archive locale de courriels. Règles et points de synchronisation locaux. Pas d’OAuth ni de comptes multiples annoncés.
- **Android Remote :** serveur HTTPS activé explicitement, découverte locale et appareils associés échangent commandes/état. DPAPI Windows et SecureStorage/Keystore Android protègent les secrets stockés ; réseau et pare-feu restent à configurer avec soin.
- **Diagnostic :** journaux/exports locaux peuvent contenir chemins, état technique et erreurs malgré des masquages ciblés. Vérifiez avant partage ; aucun envoi public automatique n’est impliqué.

- **Power-Widget :** configuration locale ; l’action Windows choisie passe par le processus d’exécution/confirmation. Configuration et aperçu ne déclenchent aucune action système.

<a id="languages"></a>

## Langues

Interface et widgets : **allemand, anglais, français, espagnol et japonais**. Choisissez la langue dans les paramètres ; textes et dates la suivent lorsqu’ils le permettent. L’application Android 1.1.7 reste en allemand.

<a id="development"></a>

## Développement et documentation

C# / .NET 10 / Windows Forms, Windows/COM natif et WebView2. Code source et contributions sont bienvenus.

- [Tests et analyseurs](TESTING.md), [outil de régression](WallpaperControl.RegressionTests/README.md).
- [Construction de l’installateur et tests isolés](installer/README.md).
- [Exigences/preuves du lanceur](docs/QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [architecture](docs/QUICKLAUNCHER_20_ARCHITECTURE.md), [validation de version](docs/RELEASE_2_8_1_REPORT.md).
- [Historique](CHANGELOG.md), [notes de version](docs/release-notes-2.8.2.md), [audit des README](docs/README_2_8_0_AUDIT_REPORT.md). Les rapports historiques gardent leur portée initiale et ne définissent pas les fonctions actuelles.

<a id="diagnostics"></a>

### Diagnostic

Journaux dans `%APPDATA%\WallpaperControl\Logs` (`wallpaper-control.log`, avec rotation). Les diagnostics du fond d’écran peuvent être exportés depuis l’application pour dépanner. Ils peuvent contenir des chemins personnels ; vérifiez avant partage. La journalisation ne remplace pas un examen de confidentialité.

<a id="license"></a>

## Licence

Copyright © 2026 Yasmin Mahr. Gratuit et open source sous **GNU GPL v3.0 uniquement** ; voir [LICENSE](LICENSE). Bibliothèques tierces et runtime vidéo possèdent leurs propres licences, mentions et sources correspondantes incluses.
