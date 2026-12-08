# 🖼️ Wallpaper Control

> **Version 2.8.0 publiée :** [Version sur GitHub](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0).

🌐 **Langue :** [English](README.md) · [Deutsch](README.de.md) ·
[Français](README.fr.md) · [Español](README.es.md) ·
[日本語](README.ja.md)

**Wallpaper Control** est un utilitaire Windows léger permettant de
gérer et d'afficher des diaporamas de fonds d'écran avec une
planification précise, des transitions animées, des statistiques, des
widgets de bureau natifs et diverses fonctions pratiques.

Il enrichit la gestion standard des fonds d'écran de Windows grâce à son
propre moteur de diaporama synchronisé sur l'horloge, à des effets de
transition rendus directement sur le bureau et à des widgets de bureau
optionnels. Il s'intègre proprement au bureau Windows et restaure la
gestion native des fonds d'écran lorsque l'application se ferme.

**Version actuelle : v2.8.0 · Android Remote : v1.1.7**

[Windows x64 2.8.0](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe) · [SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/SHA256SUMS.txt) · [Manifeste](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/RELEASE-MANIFEST.json) · [Notes de version EN/DE](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0)

## ✨ Nouveautés de la version 2.8.0 — Lanceur rapide 2.0

- **Plusieurs widgets indépendants :** chacun possède son titre, sa position, sa taille, son contenu et son apparence. Masquez le titre ou affichez les icônes seules ou avec les noms.
- **Dossiers et sous-dossiers :** organisez programmes, raccourcis Windows, fichiers, dossiers et sites HTTP/HTTPS. Les mini-lanceurs s’ouvrent en cascade pour naviguer dans les dossiers imbriqués.
- **Lancements multiples :** exécutez plusieurs tâches dans l’ordre choisi, avec des délais individuels et, pour les exécutables directs, des arguments et un répertoire de travail facultatifs. Pour les nouvelles tâches, les programmes déjà en cours sont ignorés par défaut ; si leur état est inconnu, la cible est lancée.
- **Glisser-déposer entre lanceurs :** déplacez des éléments dans un widget, entre ses mini-lanceurs ou entre widgets indépendants. Glissez pour déplacer, maintenez **Ctrl** pour copier et appuyez sur **Échap** pour annuler. Ctrl peut être modifié pendant le déplacement ; les dossiers et lancements multiples sont copiés intégralement.
- **Conversion dans les deux sens :** transformez un dossier en widget indépendant ou déplacez un widget dans un autre lanceur sous forme de dossier.
- **Reprise protégée et restauration :** la configuration existante est reprise par le parcours de mise à niveau intégré, avec originaux protégés, sauvegardes et assistant de récupération. Vérifiez et confirmez la reprise si elle est demandée ; les données incertaines ne sont pas supprimées silencieusement.
- **Correction importante des statistiques :** les statistiques sont chargées avant que les composants de démarrage puissent les enregistrer. Les compteurs existants et les dates de début du suivi sont conservés ; l’historique déjà perdu n’est **pas** reconstitué.

**Avant la mise à niveau :** quittez l’application depuis son icône de notification et conservez une sauvegarde complète du profil. Les anciennes versions ne peuvent pas représenter sans perte les nouveaux dossiers, lancements multiples, widgets et points de récupération. Démarrer la version 2.7.0 ne constitue donc pas un retour arrière sans perte ; celui-ci exige une sauvegarde complète correspondante et une procédure distincte. Android Remote reste en version **1.1.7**, sans mise à jour Android nécessaire.

La version 2.8.0 est publiée et ses téléchargements ont été vérifiés indépendamment. L’installateur Windows est **non signé** ; les sommes SHA-256 ne remplacent pas une signature de l’éditeur. [Notes de version complètes en anglais et en allemand](docs/release-notes-2.8.0.md). Les téléchargements de la version 2.7.0 ci-dessous sont conservés à titre historique.

## Version précédente : 2.7.0

- **Petits mots :** laissez plusieurs messages indépendants sur du papier jaune beurre, avec un coin recourbé, une écriture manuscrite et des punaises de couleur attribuée au hasard.
- **Écrire depuis le bureau :** activez le widget de message dans **Widgets → Petit mot**, puis choisissez **Laisser un message …**. Le dialogue reprend Minimal, Clean ou Glow et le thème de l’application.
- **Lisible et durable :** retour à la ligne et réduction automatique jusqu’à une taille minimale lisible. Entrée épingle ; Maj+Entrée insère un saut de ligne. Messages, positions et couleurs restent enregistrés après redémarrage.
- **Commandes indépendantes :** déplacez chaque note, double-cliquez sur le papier pour la modifier ou cliquez sur sa punaise pour la retirer. Le maximum dépend de la zone de travail des moniteurs et de la mise à l’échelle Windows ; réduire cet espace ne supprime aucune note.
- Android Remote reste en version **1.1.7** ; le même APK déjà validé est inclus.

**Validation de 2.7.0 :** 6 317 contrôles de régression bureau, 109 contrôles des petits mots, 102 contrôles Remote et 84 contrôles isolés de l’installateur réussis.

[Installateur Windows x64](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl-2.7.0-Setup-x64.exe) · [APK Android 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [Sommes SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/SHA256SUMS.txt) · [Notes de version](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.7.0)

**Installation Android :** Android 12 ou ultérieur, ARM64 ; l'interface de l'application est actuellement en allemand. Installez l'APK comme mise à jour, sans désinstallation. Sur le PC, ouvrez **Paramètres → Général → WallpaperControl Remote**, activez l'adaptateur du réseau privé et scannez le code QR. Ajoutez ensuite un widget depuis le sélecteur du téléphone. Android peut retarder les mises à jour en arrière-plan ; l'état est horodaté. Un toucher sur un état inconnu ou périmé tente uniquement l'activation, jamais une désactivation aveugle. [Guide de configuration (allemand)](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/REMOTE_PRODUCTION_GUIDE.md).

## 📱 WallpaperControl Remote pour Android

Serveur HTTPS intégré, désactivé par défaut, avec sélection explicite d’un adaptateur réseau physique privé et règle de pare-feu Windows facultative et limitée. Association par QR, comparaison des codes et confirmation sur le PC. Renommage des appareils, modification et révocation des droits ; droit distinct pour désactiver le mode Visiteur.

Interface sombre à cartes : mode Visiteur, pause/reprise, image suivante (pas de bouton Précédent), intervalle, ordre aléatoire, affichage et vidéo configurée. Synchronisation en direct avec le PC et les appareils, association conservée après redémarrage, reconnexion automatique après redémarrage du serveur ou interruption Wi-Fi. Découverte locale, aide à la saisie manuelle de l’adresse, diagnostic et licences.

### Widgets Android du mode Visiteur

Compact **1×1** et interrupteur **2×1**, indépendants. Un toucher active explicitement le mode même si le processus de l’application est arrêté. La désactivation exige un état actif récent confirmé, le droit et une confirmation dans un dialogue séparé ; droits et état du serveur sont revérifiés ensuite. Toutes les instances sont actualisées ensemble et affichent chargement, erreur, hors ligne et état périmé. Les commandes parallèles sont bloquées et les échecs hors ligne ne sont pas rejoués. Un message confirme l’activation et invite à toucher de nouveau pour désactiver. Le passage en arrière-plan conserve l’état sans prolonger sa validité. Correction du plantage du listener NSD à l’arrêt de la recherche ; petits formats et horodatages adaptés aux tailles Pixel.

### Sécurité et validation

Épinglage TLS SPKI pour HTTPS et WebSocket, authentification individuelle, stockage protégé par Windows DPAPI et Android SecureStorage/Keystore. Limites de requêtes, délais et déduplication ; aucune répétition automatique des commandes à exécution incertaine. APK signée avec clé de mise à jour permanente ; installateur Windows et APK publiés avec sommes SHA-256 individuelles et communes.

Validation de la version précédente 2.6.1 : **6 302 tests de régression bureau, 102 contrôles Remote, 15 contrôles de packaging Android et 84 contrôles de l’installateur** réussis. Tests réels sur Pixel : démarrage à froid, retour d’état des deux widgets et cycle complet d’activation/désactivation. Les cinq README, guides et rapports techniques ont été actualisés.

## ✨ Fonctionnalités

-   🛡️ **Mode Visiteur**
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

-   🖼️ **Contrôle du diaporama de fonds d'écran**
    -   Sélection du dossier de fonds d'écran
    -   Modification de l'intervalle du diaporama
    -   Activation ou désactivation de l'ordre aléatoire
    -   Passage immédiat au fond d'écran suivant
    -   Action **Fond d'écran suivant** mise en évidence pour un accès
        plus rapide
    -   Section dédiée au fond d'écran actuel avec actions rapides et
        info-bulle affichant le chemin complet
    -   Mise en pause et reprise du diaporama
    -   Pause automatique lorsqu'une application est en plein écran, y
        compris sur des moniteurs supplémentaires
    -   Les pauses manuelles du diaporama restent conservées
        indépendamment
    -   Épinglage du fond d'écran actuel
-   🎬 **Effets de transition des fonds d'écran**
    -   Transitions fluides rendues directement sur le bureau Windows
    -   Wipe avec direction sélectionnable : gauche, droite, haut, bas
        ou aléatoire
    -   Slide avec direction sélectionnable : gauche, droite, haut, bas
        ou aléatoire
    -   Fade
    -   Zoom avec variantes avant et arrière
    -   Split
    -   Curtain
    -   Le mode aléatoire choisit un effet différent à chaque changement
        de fond d'écran et varie également la direction ou le mode de
        zoom lorsque cela s'applique
    -   Durée de transition configurable
    -   Les icônes et outils du bureau restent visibles au-dessus de la
        couche de transition
-   🕐 **Widgets de bureau natifs**
    -   Widget Flux RSS/Atom avec aperçus et notifications par source
    -   Widget Lecture en cours pour contrôler les sessions multimédias Windows
    -   Widget Presse-papiers avec textes en RAM et historique local configurable des captures
    -   ✉️ Surveillance des e-mails IMAP avec règles et ouverture facultative dans une messagerie locale
    -   Lanceur rapide pour programmes, fichiers, dossiers et URL
    -   Widget Horloge avec 5 thèmes sélectionnables
    -   Widget de surveillance du système
    -   Widget Météo avec prévisions optionnelles sur 3 jours
    -   Widget Calendrier avec prise en charge d'iCalendar / ICS
    -   Widget compact d'informations sur le fond d'écran avec statistiques du fond actuel
    -   Widget Notes et rappels avec gestion locale et répétition quotidienne, mensuelle, annuelle ou personnalisée
    -   Widget PriceWatch pour les prix des jeux, alertes et historique
    -   Widget de suivi des colis avec prise en charge de Ship24, actualisation automatique, notifications d'état et gestion locale d'Amazon Logistics
    -   Widget Twitch affichant les chaînes suivies actuellement en direct, les images de profil, les catégories, le nombre de spectateurs, la durée du direct et des notifications facultatives
    -   Widget Web redimensionnable et repliable basé sur Microsoft WebView2
    -   Bouton optionnel Fond d'écran suivant
    -   Positionnement indépendant des widgets n'importe où sur le bureau
    -   Verrouillage indépendant de la position de chaque widget
    -   Mémorisation des positions et paramètres des widgets
    -   Aperçu en direct des widgets pendant la modification des paramètres
    -   Les widgets restent intégrés au bureau et ne demeurent pas au-dessus des fenêtres d'applications normales
-   🖥️ **Intégration Windows**
    -   Utilise les API natives de fonds d'écran de Windows tout en
        fournissant son propre moteur de planification et de transitions
    -   Planification du diaporama synchronisée sur l'horloge pour des
        changements précis
    -   Les changements manuels de fond d'écran ne réinitialisent pas la
        planification automatique
    -   Prise en charge de différents modes d'affichage
    -   Détection des changements de fond d'écran externes
    -   Ouverture des dossiers avec le gestionnaire de fichiers par
        défaut configuré
    -   Démarrage automatique optionnel avec Windows
    -   Restauration de la gestion native des fonds d'écran de Windows à
        la fermeture
    -   Une seule instance par utilisateur Windows
    -   Un nouveau lancement de Wallpaper Control ramène la fenêtre
        existante au premier plan
    -   Changement externe de fond d'écran via l'argument de ligne de
        commande `--next`
    -   Les commandes `--next` sont transmises de manière sécurisée à
        l'instance en cours de l'utilisateur Windows actuel
    -   Expose l'état d'activation du widget Horloge natif aux
        applications et scripts externes
-   📊 **Tableau de bord des statistiques**
    -   Statistiques persistantes des fonds d'écran, même après le
        redémarrage de l'application
    -   Suivi du nombre d'affichages et de la dernière date d'affichage
        de chaque fond d'écran
    -   Statistiques par période : aujourd'hui, hier, 7 derniers jours
        et 30 derniers jours
    -   Vues Top 10, Top 25 et statistiques complètes
    -   Indicateurs pour les fonds d'écran les plus affichés, les moins
        affichés et la moyenne des affichages
    -   Indicateur de régularité de la distribution
    -   Graphique Top 10 des fonds d'écran
    -   Temps moyen de réapparition des fonds d'écran
    -   Analyse des fonds d'écran rarement affichés
    -   Détection des fonds d'écran qui n'ont jamais été affichés
    -   Recherche et colonnes triables
    -   Miniatures des fonds d'écran et aperçu au survol
    -   Définition d'un fond d'écran directement depuis la fenêtre des
        statistiques
    -   Ouverture des fonds d'écran ou de leurs dossiers depuis le menu
        contextuel
    -   Suppression d'entrées individuelles ou réinitialisation de
        toutes les statistiques
    -   Sauvegarde et récupération automatiques si le fichier principal
        des statistiques ne peut pas être chargé
    -   Conservation des fichiers de statistiques endommagés en vue
        d'une éventuelle récupération
-   🗑️ **Écartement rapide des fonds d'écran**
    -   Déplacement des fonds d'écran indésirables vers un dossier
        `Aussortiert` en un clic
    -   L'écartement est temporairement désactivé pendant une transition
    -   Le fond d'écran suivant est entièrement affiché avant le
        déplacement du fond écarté
    -   Dossier global d'écartement optionnel
    -   Sous-dossiers optionnels pour les différentes collections de
        fonds d'écran
    -   Annulation du dernier écartement
-   📜 **Historique des fonds d'écran**
    -   Suivi des fonds d'écran récemment affichés pendant la session
        actuelle
    -   Ouverture directe des fonds d'écran dans la visionneuse d'images
        par défaut
    -   Aperçu au survol pour une identification rapide
-   ⌨️ **Raccourcis clavier globaux**
    -   Fond d'écran suivant
    -   Pause / Reprise
    -   Afficher le fond d'écran actuel dans le gestionnaire de fichiers
    -   Écarter le fond d'écran actuel
    -   Les raccourcis peuvent être personnalisés ou désactivés
    -   Détection des raccourcis attribués en double
    -   Avertissement lorsque Windows ne peut pas enregistrer un
        raccourci sélectionné
    -   Les raccourcis peuvent être échangés entre les actions sans
        conflit avec les attributions précédentes
    -   Les raccourcis inchangés restent enregistrés lorsque d'autres
        sont modifiés
    -   Raccourci d'écartement par défaut : `Ctrl+Alt+Shift+R`
-   🔔 **Prise en charge de la zone de notification**
    -   Wallpaper Control peut continuer à fonctionner dans la zone de
        notification
    -   Double-cliquez sur l'icône de la zone de notification pour
        restaurer la fenêtre
    -   Comportement optionnel **Fermer dans la zone de notification**
        lors d'un clic sur le bouton X de la fenêtre
    -   Fermeture directe de l'application depuis le menu de la zone de
        notification
-   🎨 **Interface et apparence**
    -   Navigation principale permanente à gauche avec **Fond d'écran**
        et **Widgets** comme sections de même niveau, plus Paramètres et
        À propos
    -   Espace Widgets dédié ; la configuration des widgets est séparée
        des paramètres généraux
    -   Navigation des widgets triée alphabétiquement selon leur nom
        localisé
    -   Aperçu commun avec **Enregistrer**, **Ignorer** et **Restaurer
        les valeurs par défaut**
    -   Confirmation pour les modifications non enregistrées ; Ignorer
        restaure aussi les positions et dimensions prévisualisées
    -   Espace Fond d'écran repensé avec **Diaporama** et **Affichage**
        côte à côte
    -   Fenêtre principale fixe de 1260 × 800 pixels logiques ;
        réduction autorisée, redimensionnement manuel et agrandissement
        désactivés
    -   Interface des paramètres repensée
    -   Application principale repensée pour correspondre à l'interface
        des paramètres
    -   Apparence moderne et cohérente dans toute l'application
    -   Sélection des thèmes Système, Sombre et Clair
    -   Le thème Système suit automatiquement le thème des applications
        Windows
    -   Opacité de la fenêtre réglable
    -   Mémorisation de la position de la fenêtre
    -   Prise en charge du glisser-déposer
    -   Interface des paramètres réorganisée
    -   Les paramètres des widgets sont triés selon leurs noms localisés
        et commencent repliés
    -   Les paramètres s'ouvrent toujours sur l'onglet **Général**
    -   Fenêtre principale actualisée avec des groupes plus clairs et
        une meilleure hiérarchie visuelle
    -   Listes déroulantes sombres et meilleure lisibilité des contrôles
        désactivés
    -   Ordre de tabulation au clavier amélioré et espacement cohérent
    -   Réinitialisation séparée de l'apparence
    -   Interface localisée

## 🎬 Fonds d'écran vidéo

Wallpaper Control 2.1.0 ajoute un mode dédié aux vidéos locales
MP4/H.264 utilisées comme fond d'écran.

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

## 🎮 Pause en plein écran

Wallpaper Control peut réduire automatiquement l'activité en
arrière-plan lorsqu'une application est en plein écran.

-   Détecte les applications en plein écran sur tous les moniteurs
    connectés
-   Met en pause les changements automatiques de fond d'écran et les
    animations de transition
-   Suspend les actualisations régulières des widgets de bureau
-   Reporte les vérifications automatiques de mises à jour
-   Utilise une détection de sortie du plein écran plus rapide et
    stabilisée et replace les widgets correctement dans l'ordre du
    bureau après la reprise
-   Un bref Alt-Tab ne relance donc pas immédiatement l'activité
    suspendue
-   Un diaporama mis en pause manuellement reste en pause à la fin du
    mode plein écran
-   La détection du plein écran est activée par défaut et peut être
    désactivée dans les paramètres

La collecte du presse-papiers et la surveillance des e-mails continuent pendant la pause automatique en plein écran. Le presse-papiers peut être suspendu séparément et les notifications e-mail différées jusqu’à la sortie du plein écran.

## 🔄 Vérification des mises à jour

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

## 🕐 Widgets de bureau

Wallpaper Control comprend des widgets natifs qui s'intègrent
directement au bureau Windows.

Les widgets peuvent être positionnés indépendamment et verrouillés.
Leurs positions et paramètres sont conservés entre les sessions.

Les modifications des widgets sont prévisualisées immédiatement dans
l'espace Widgets dédié pendant leur configuration. Elles sont appliquées
définitivement lors de l'enregistrement des paramètres. L'annulation
restaure l'état et la position précédents.

### 🧲 Alignement magnétique des widgets

- Alignement des bords et des axes centraux, ou espacement constant de 10 pixels
- Alignement horizontal et vertical indépendants
- Tolérance adaptée au DPI, hystérésis et guides visuels
- Maintenir **Alt** pendant le déplacement pour désactiver temporairement l’aimantation
- Activation ou désactivation globale dans les paramètres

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

### 🖥️ Moniteur système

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

### 🌦️ Météo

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

### 📅 Calendrier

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

### 🌐 Web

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

Wallpaper Control ne lit ni ne stocke **aucun mot de passe de site
Web**. Les identifiants et sessions sont gérés par le profil WebView2.
Le widget Web reste intégré à la gestion existante d'Afficher le bureau
et du plein écran.

### ℹ️ Informations sur le fond d'écran

Le widget compact Informations sur le fond d'écran peut afficher le nom
du fond actuel, son nombre d'affichages et le nombre total de fonds
disponibles. Une seconde ligne optionnelle ajoute la moyenne, le total
des affichages et le record. La taille de police est réglable de
**10--24 px**. Les extensions et plusieurs suffixes séparés par des
virgules peuvent être masqués uniquement dans le nom affiché. Les noms
longs sont automatiquement raccourcis. Le widget prend en charge
**Minimal**, **Clean** et **Glow**.

### 📦 Suivi des colis

Wallpaper Control 2.1.0 ajoute un widget de bureau natif pour le suivi
des envois.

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

Lorsque le mode **Fond d'écran vidéo** est actif, les widgets
**Informations sur le fond d'écran** et **Fond d'écran suivant** sont
temporairement masqués, car ils concernent les fonds d'écran fixes. Ils
réapparaissent automatiquement lors du retour au diaporama d'images
s'ils sont activés. Leurs paramètres et positions sont conservés.

Lorsque le mode **Fond d'écran vidéo** est actif, les widgets **Informations sur le fond d'écran** et **Fond d'écran suivant** sont temporairement masqués, car ils concernent les fonds d'écran fixes. Ils réapparaissent automatiquement lors du retour au diaporama d'images s'ils sont activés. Leurs paramètres et positions sont conservés.

Les colis livrés ne passent dans la rubrique « Livrés » **qu’à partir de minuit le lendemain**. Les diagnostics d’actualisation détaillent davantage les réponses Ship24 et les résultats enregistrés.

### 📺 Twitch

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

### 📝 Notes et rappels

Le widget Notes et rappels permet de gérer localement des tâches et
rappels directement sur le bureau. Les entrées peuvent contenir un
titre, une description ainsi qu'une date et une heure facultatives, et
peuvent être créées, modifiées, terminées, supprimées et rouvertes.

Choisissez aucune répétition, quotidienne, mensuelle, annuelle ou personnalisée, avec un nombre positif de jours, semaines, mois ou années. Les échéances sont calculées depuis la date de référence initiale pour éviter les décalages dus aux fins de mois et années bissextiles. L’heure locale est conservée lors des changements d’heure ; les intervalles invalides et dépassements de date sont refusés.

Les tâches récurrentes ne sont affichées et comptées qu’à partir de leur échéance. Les tâches en retard restent visibles jusqu’à leur achèvement ; la prochaine échéance future reste ensuite masquée. Les tâches terminées aujourd’hui sont regroupées avec leur heure dans **Terminées aujourd'hui**. Les suffixes et l’icône de répétition quotidienne sont supprimés des lignes. Le gestionnaire et l’éditeur prennent en charge ces options ; le contraste des cases désactivées en thème sombre, la disposition DPI et les textes des cinq langues sont améliorés.

Des rappels contextuels peuvent être déclenchés **à l'échéance** ou **5
/ 10 minutes avant**, y compris pour les tâches récurrentes. Ils
s'affichent au-dessus des fenêtres normales sans prendre le focus. En
plein écran, les rappels sont différés jusqu'à la fin du mode plein
écran. Le texte complet de la note est affiché et les contenus longs
peuvent défiler.

Les rappels proposent **Terminé**, **Fermer** et l'action contextuelle
**Plus tard**. Si plusieurs options sont disponibles, Plus tard ouvre un
menu de sélection ; s'il n'en reste qu'une, elle est appliquée
directement. L'état des rappels et des reports est conservé après un
redémarrage.

La présentation compacte réduit l'espace nécessaire aux entrées courtes.
Les données sont stockées localement en JSON avec écriture atomique,
sauvegarde et protection des fichiers endommagés. Les notes existantes
restent compatibles. Le widget prend en charge **Minimal**, **Clean** et
**Glow**.

### 🎮 PriceWatch

- Rechercher des jeux, les ajouter ou les retirer d’une liste persistante ; pochettes et défilement des titres longs.
- Détails redimensionnables avec développeur, éditeur et date de sortie ; taille mémorisée et verrouillable.
- Définir, modifier ou supprimer un prix cible par jeu.
- Sept boutiques sélectionnables : **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store et EA Store**.
- Jusqu’aux trois offres valides les moins chères dans le widget, toutes les boutiques sélectionnées dans les détails ; prix, remises, liens et exclusion des offres invalides ou expirées.
- Actualisation manuelle avec conservation des prix en cas d’échec ; contrôle automatique à **08:00 et 20:00** lorsque le programme et le widget fonctionnent, rattrapage au démarrage si nécessaire.
- Notifications Windows au prix cible, suppression persistante des doublons ; surveillance et notifications configurables séparément.
- Historique sur **7, 30 et 90 jours**, filtres de boutiques propres au graphique, courbes lissées, couleurs, légende, ligne de prix cible et détails des points par infobulle ou clavier.
- Distinction des prix historiques fournis, observations locales et dernier prix relevé ; stockage supplémentaire des observations dans SQLite et mode de test hors ligne séparé.
- Styles **Minimal**, **Clean**, **Glow** et adaptation DPI.

### 📰 Flux RSS/Atom

- Flux RSS et Atom avec images et aperçu des articles
- Gestion de plusieurs sources ; affichage d’un flux ou de tous les flux
- Vue en liste, premier article mis en avant ou titres uniquement
- Filtres : jour, semaine, mois ou toutes les entrées
- Intervalles d’actualisation réglables et notifications facultatives par flux, signalées par une cloche dans la gestion

### 🎵 Lecture en cours

- Pochette, titre, artiste, album et progression des sessions multimédias Windows compatibles
- Précédent, lecture/pause et suivant ; sélection automatique ou manuelle de la source
- Réglage facultatif du volume système avec la molette
- Meilleure détection des pochettes et noms d’applications lisibles au lieu d’identifiants techniques
- Affichage stable lors des changements de piste ; délai de cinq secondes avant masquage après disparition d’une session
- Si le masquage sans session est activé, les erreurs multimédias disparaissent aussi après cinq secondes ; une nouvelle session réaffiche le widget

### 📋 Presse-papiers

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

### 🚀 Lanceur rapide

Plusieurs widgets indépendants, dossiers imbriqués et mini-lanceurs, lancements multiples, déplacement/copie entre widgets et conversion dossier/widget : consultez les nouveautés de la version 2.8.0 ci-dessus.

- Lancer programmes, fichiers, dossiers et URL avec détection automatique des icônes
- Arguments EXE facultatifs ; modifier, supprimer et réorganiser les entrées
- Icônes seules ou accompagnées des noms, sur 2 à 6 colonnes
- Glisser-déposer depuis le bureau et le menu Démarrer, même si la position du widget est verrouillée
- Les raccourcis Windows importés sont gérés comme des copies distinctes ; les originaux peuvent être supprimés

- Découvrir les icônes des sites et les conserver localement pour une utilisation hors ligne ; afficher un globe si aucune icône n’est disponible
- Choisir une image PNG, JPG, ICO ou WEBP, ou rétablir l’icône du site ; l’image est copiée localement et reste disponible si l’original est déplacé
- Prévisualiser les icônes pendant la modification et utiliser les noms suggérés sans écraser les noms personnalisés
- Un petit globe distingue les sites web des applications

### ✉️ Surveillance des e-mails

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

### Fond d'écran suivant

Le widget Fond d'écran suivant fournit un bouton compact permettant de
passer immédiatement au fond d'écran suivant.

Il propose les styles **Minimal**, **Clean** et **Glow**. Les
changements sont immédiatement visibles dans l'aperçu en direct et le
style choisi est mémorisé entre les sessions. Les configurations
existantes continuent d'utiliser l'apparence **Minimal** par défaut.

Il peut être positionné et verrouillé indépendamment des autres widgets
et utilise la même logique de changement et de transition que
l'application principale.

## 🔔 Notifications

Les sons de notification sont réglables **séparément pour Twitch, le suivi des colis, les flux et les notes et rappels**. Des sons supplémentaires, le son Windows par défaut et l’option Désactivé sont proposés. Les notifications Twitch indiquent directement le nom de la chaîne, par exemple « Gronkh est en direct ».

Wallpaper Control utilise un système de notifications commun pour Notes
et rappels, le suivi des colis, les flux et Twitch.

Lorsque plusieurs notifications Twitch ou de colis
arrivent ensemble, elles sont affichées successivement avec l'action de
clic appropriée. Les notifications en attente devenues obsolètes
expirent après deux minutes.

## 📊 Statistiques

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

Wallpaper Control conserve le fichier de statistiques précédent comme
sauvegarde. Si le fichier principal ne peut pas être chargé,
l'application peut automatiquement utiliser la sauvegarde tout en
conservant les fichiers endommagés en vue d'une éventuelle récupération.
Les statistiques sont écrites via des fichiers temporaires uniques afin
de réduire le risque de collisions ou de remplacements incomplets.

Les statistiques temporelles et le suivi des réapparitions commencent
lors de la première initialisation des données correspondantes. Les
données historiques antérieures ne sont pas reconstruites.

L'historique récent des fonds d'écran reste lié à la session et est
effacé lorsque Wallpaper Control est complètement fermé.

## 🗑️ Écarter des fonds d'écran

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

## 🕹️ Contrôle externe

Wallpaper Control peut recevoir des commandes d'applications externes,
de scripts, de raccourcis ou d'outils de bureau pendant son
fonctionnement.

### Fond d'écran suivant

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

### État du widget Horloge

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

## 🩺 Diagnostic

Wallpaper Control comprend une journalisation légère destinée aux
erreurs et défaillances inattendues.

-   Le **widget de suivi des colis** se connecte à Ship24 pour les
    envois pris en charge. La clé API Ship24 est protégée pour
    l'utilisateur Windows actuel via DPAPI. Les envois Amazon Logistics
    DE/TBA pris en charge sont gérés localement et n'utilisent pas de
    requêtes Ship24.
-   Le **widget Twitch** se connecte directement à Twitch pour
    authentifier l'utilisateur et récupérer les chaînes suivies
    actuellement en direct ainsi que leurs images de profil. Les jetons
    OAuth sont protégés pour l'utilisateur Windows actuel via DPAPI.

Les journaux ne sont créés qu'en cas de besoin et sont stockés dans :

``` text
%APPDATA%\WallpaperControl\Logs
```

Le fichier journal principal est :

``` text
wallpaper-control.log
```

La journalisation est destinée au dépannage et ne nécessite aucune
configuration supplémentaire en utilisation normale.

## 🌍 Langues

Wallpaper Control comprend actuellement :

-   🇩🇪 Allemand
-   🇬🇧 Anglais
-   🇫🇷 Français
-   🇪🇸 Espagnol
-   🇯🇵 Japonais

La langue de l'interface peut être modifiée directement dans les
paramètres de l'application.

Les textes et le format des dates des widgets suivent la langue
sélectionnée.

## 💻 Configuration requise

-   **Windows 11 :** pris en charge et testé
-   **Windows 10 :** devrait être compatible, actuellement non testé
-   Windows 64 bits
-   Aucune installation séparée de .NET requise

## 🚀 Installation

La **méthode d'installation officielle** de Wallpaper Control est
l'installateur Windows x64 fourni avec chaque version.

1.  Téléchargez `WallpaperControl-2.0.2-Setup-x64.exe` depuis la
    dernière version GitHub.
2.  Fermez complètement toute instance existante de Wallpaper Control
    depuis la zone de notification avant l'installation ou la mise à
    niveau.
3.  Lancez l'installateur.
4.  Sélectionnez éventuellement un raccourci sur le Bureau pendant
    l'installation.
5.  Lancez Wallpaper Control depuis le menu Démarrer ou le raccourci du
    Bureau.

Wallpaper Control est installé pour l'utilisateur Windows actuel et **ne
nécessite pas de droits d'administrateur**.

L'installateur contient le **runtime .NET** requis, aucune installation
séparée de .NET n'est donc nécessaire. Un raccourci dans le menu
Démarrer est créé automatiquement, tandis que celui du Bureau est
optionnel.

Lors de la mise à niveau d'une installation existante, les paramètres et
statistiques sont conservés. Si le démarrage automatique était déjà
activé, son entrée est mise à jour avec le chemin de l'application
installée.

La désinstallation supprime l'application et ses raccourcis tout en
conservant les paramètres et statistiques de l'utilisateur pour une
réutilisation ultérieure.

L'installateur n'est actuellement **pas signé numériquement**. Windows
peut donc afficher un avertissement de sécurité lors de son lancement.

## 🔒 Confidentialité

Les **textes** du presse-papiers restent en RAM et sont effacés à la désactivation ou à la fermeture. Les **captures sont enregistrées localement**, avec conservation facultative après redémarrage (activée par défaut). Capture, durée et nombre sont configurables. Les indicateurs de confidentialité Windows pris en charge sont respectés, mais les mots de passe ne peuvent pas être identifiés de façon fiable.

Le Lanceur rapide conserve localement les cibles, raccourcis importés et icônes web. La découverte des icônes et noms nécessite des requêtes aux sites saisis ; les images personnalisées sont copiées localement. La surveillance des e-mails se connecte à votre serveur IMAP, protège les mots de passe pour l’utilisateur Windows et ne modifie pas les messages du serveur. Elle ne crée pas d’archive locale des e-mails.

Wallpaper Control stocke localement sur votre ordinateur ses paramètres, les statistiques de fonds d'écran, les notes et les rappels.

Aucun compte Wallpaper Control n'est requis.

La plupart des fonctions, notamment la gestion des fonds d'écran, le diaporama, les transitions, la détection du plein écran et les statistiques, fonctionnent entièrement en local.

Certaines fonctions optionnelles nécessitent une connexion Internet :

-   Le **widget Météo** se connecte à Open-Meteo pour récupérer les informations météorologiques.
-   Le **widget Calendrier** se connecte aux adresses iCalendar / ICS configurées. Les adresses ICS privées sont protégées pour l'utilisateur Windows actuel via DPAPI. L'accès au calendrier est en lecture seule.
-   La **vérification des mises à jour** optionnelle se connecte à GitHub Releases. Les vérifications automatiques peuvent être désactivées et Wallpaper Control ne télécharge ni n'installe jamais de mise à jour automatiquement.
-   Le **widget Web** se connecte au site configuré et utilise un profil Microsoft WebView2 persistant pour les cookies et les sessions. Wallpaper Control ne lit ni ne stocke les mots de passe des sites.
-   Le **widget de suivi des colis** se connecte à Ship24 pour les envois pris en charge. La clé API Ship24 est protégée pour l'utilisateur Windows actuel via DPAPI. Les envois Amazon Logistics DE/TBA pris en charge sont gérés localement et n'utilisent pas de requêtes Ship24.
-   Le **widget Twitch** se connecte directement à Twitch pour authentifier l'utilisateur et récupérer les chaînes suivies actuellement en direct ainsi que leurs images de profil. Les jetons OAuth sont protégés pour l'utilisateur Windows actuel via DPAPI.

Les journaux de diagnostic sont stockés localement et ne sont créés qu'en cas de besoin pour le dépannage.

## 🛠️ Développé avec

-   C#
-   .NET 10
-   Windows Forms
-   Microsoft WebView2
-   API Windows natives / intégration COM
-   Open-Meteo
-   iCalendar / ICS

## 📄 Licence

Copyright (c) 2026 Yasmin Mahr

Wallpaper Control est un logiciel libre et open source distribué sous la
**GNU General Public License v3.0 (GPL-3.0)**.

Vous êtes libre d'utiliser, d'étudier, de modifier et de redistribuer
Wallpaper Control selon les termes de la GNU General Public License
v3.0.

Consultez le fichier `LICENSE` pour le texte complet de la licence.

------------------------------------------------------------------------

**Wallpaper Control**\
Un peu plus de contrôle sur ce que Windows affiche sur votre bureau. 🖼️
