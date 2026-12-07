# VRC HydroLink

**Unified VRChat OSC, fitness, haptics and hardware bridge.**

Native Windows-App mit WPF und .NET 8. **Der Quellstand 0.17.9 ist eine Entwicklungsvorschau. Vollständige Funktionsgleichheit mit den Originaltools ist noch nicht erreicht.** Alle offenen Originalfunktionen bleiben Ziel der Migration: [Funktionsvergleich](docs/FEATURE-PARITY.md).

## Projekt und Entwicklungsstand

HydroLink führt VR Fitness und VRC WindForce als unabhängig steuerbare Module in einer gemeinsamen Windows-Anwendung weiter. Die bisherigen Einzel-Repositories bleiben als historische Referenzen erhalten. Integration bedeutet noch keine vollständige Funktionsgleichheit oder abgeschlossene Hardware-Abnahme; Details stehen im [Funktionsvergleich](docs/FEATURE-PARITY.md).

Stand 6. November 2026: [Windows 0.17.0](https://github.com/Hydroman-dot/VRC-HydroLink/releases/tag/v0.17.0) ergänzt den eigenständig steuerbaren OSC Router unter OSC Hub und den wiederholten Abgleich der Haptik-Menüfreigabe. Unity-Wizard 0.16.5 bleibt die passende aktuelle Toolkit-Version. Das Unity-Wizard-Paket hat die eigenständige Version 0.16.5. Die folgende Beschreibung bezieht sich auf den aktuellen Quellcode.

## KI-Hinweis / AI disclosure

Dieses Projekt wird mit Unterstützung künstlicher Intelligenz entwickelt und dokumentiert. Der Hinweis beschreibt die Entstehung des Projekts und bedeutet nicht, dass die Anwendung selbst KI-Funktionen verwendet.

This project is developed and documented with assistance from artificial intelligence. This disclosure concerns the development process; it does not imply that the application itself uses AI features.

## Avatar-Toolkit und Haptics

- [Unity-Paket herunterladen](packages/HydroLink-Wizard-0.17.1.unitypackage)
- [Einrichtung und mehrere Avatare](docs/AVATAR-TOOLKIT.md)
- [Unity-Quellcode und Prefabs](unity/Assets/VRC%20HydroLink%20Avatar%20Toolkit)

Jeden Avatar einmal im Unity-Wizard einrichten und übergeben. HydroLink speichert die Profile getrennt nach Upload-ID und wählt beim Avatarwechsel automatisch das passende Profil. Am PC das Toy freigeben, anschließend im Radialmenü **Haptik einschalten**. **Haptik-Staerken** und **Manuell** besitzen separate Regler; das manuelle Untermenü hat einen eigenen Einschalter.

Enthalten sind zehn Desktop-Toy-Profile. Unity-Paket 0.17.1 ergänzt Spinel mit Vibration und Hubgeschwindigkeit:

| Toy | Regler, soweit vom Gerät/Backend gemeldet |
| --- | --- |
| Max 2 | Vibration, Pump |
| Ridge | Vibration, Rotation, Richtung |
| Solace Pro | Bewegungsgeschwindigkeit, Hubbereich, Position, Fahrzeit |
| Dolce | Zwei getrennte Vibrationsmotoren |
| Gemini | Zwei getrennte Vibrationsmotoren |
| Nora | Vibration, Rotation, Richtung |
| Gravity | Vibration, Hubgeschwindigkeit |
| Lush Mini | Vibration |
| Gush 2 | Vibration, Oszillation |

Im Radialmenü liegen die eingerichteten Toys gemeinsam unter **HydroLink**. Jedes Toy besitzt eigene SPS-Stärken, einen manuellen Modus und Stop. Nicht gemeldete Gerätefunktionen bleiben deaktiviert; Herstellerprogramme und LED-Farben sind nicht angebunden. Physische Geräte sind noch nicht abschließend getestet. Avatar- und SPS-Dateien anderer Anbieter sind nicht enthalten; die benötigten Pakete separat installieren.

Windows-App aus Quellcode bauen: `./build.ps1 -Publish`. GitHub Actions stellt nach erfolgreichem Lauf ein Windows-ZIP als Build-Artefakt bereit.

## Starten

Das portable ZIP entpacken und `VRC HydroLink.exe` öffnen. Windows x64; keine separate Python- oder .NET-Installation nötig. Jedes Tool hat eine eigene Seite mit Start/Stop. „Alles stoppen“ auf der Module-Seite stoppt alle HydroLink-Komponenten. Gemeinsam genutzte Quellen laufen weiter, bis ihr letztes Tool gestoppt wird.

### Eigenes Dashboard

„Karte hinzufügen“ → Titel, Topic, Einheit, Darstellung und Breite wählen. Verfügbar sind Wert, Text, Balken (0–100) und ein kurzer Live-Verlauf. Auch eigene Plugin-Topics sind möglich. Im Bearbeitungsmodus Karten am Titel ziehen oder mit Pfeilen verschieben. Rechtsklick öffnet Bearbeiten/Entfernen. Layouts bleiben gespeichert und können als JSON importiert/exportiert werden. Es werden bis zu 60 Karten unterstützt. Alte Messwerte sind gedimmt und mit ihrem Alter gekennzeichnet; Live-Verläufe sind keine dauerhafte Historie.

### Programme automatisch starten

Unter **Einstellungen → Programme** für VRTI, FitOSC, VRCOSC oder Intiface eine EXE auswählen, bei Bedarf Argumente eintragen und „Bei Bedarf automatisch starten“ aktivieren. VRTI kann auch über seine Steam-URI starten. Danach speichern. HydroLink startet das Programm erst, wenn eine aktivierte Quelle es benötigt. Bereits laufende EXEs werden über ihren Pfad erkannt; ein Steam-Start wird pro HydroLink-Lauf nur einmal angefordert. Externe Programme werden beim Stoppen eines Tools nicht beendet.

Optional „Ausgewählte Module mit HydroLink starten“ aktivieren; die Auswahl erfolgt auf **Module**. Das ist kein Windows-/SteamVR-Autostarteintrag.

### Unabhängige Tools

- **VR Fitness:** eigene Puls-/Bewegungsquelle, Live-Metriken, Health-Status, Sessions als CSV/JSON mit Notiz.
- **Sessions:** neue und originale VR-Fitness-CSV-Dateien öffnen, Statistiken und Diagramme ansehen, Textbericht exportieren oder über den Windows-Druckdialog als PDF ausgeben.
- **WindForce:** eigene Quellenwahl unabhängig von Fitness, manuelle Steuerung, Pause, Quellenpriorität, Kalibrierung, Ausklang, Geräte- und Fanwerte. Bewegungs-/Pulsquelle und Regeln direkt auf WindForce wählen, mit ↑/↓ priorisieren und „Speichern und anwenden“ drücken. Dabei wird nur WindForce neu gestartet; andere Tools laufen weiter. Die Regel `Direct OSC` ist aus Kompatibilitätsgründen standardmäßig aktiv; andere Regeln ausdrücklich aktivieren. Für FitOSC Walking gilt die eigene normalisierte 0–1-Regel, für VRTI AutoWalk km/h.
- **OSC Hub:** Live-Parameterliste mit Suche, OSCQuery-Werten sowie getrennten Empfangs-/Sendewerten, Dashboard-Übernahme und Zuordnungen pro Avatar.
- **Haptics:** eigene Reiter für die zehn Toy-Profile, automatische SPS-Plug-/Socket-Erkennung, getrennte SPS- und manuelle Radialregler, Hauptschalter und Stop pro Toy sowie automatische Einrichtung für mehrere Avatare.

Verbindungseinstellungen werden beim Erzeugen des Hosts übernommen. Für Änderungen derzeit **Alles stoppen**, speichern, Tools erneut starten. Externe Dienste verbinden sich bei Unterbrechungen erneut.

### Fitness-Profil und Session-Daten

Unter **Einstellungen** ist „Profil, automatische Sessions, Ziele und Health-Synchronisierung“ direkt aufgeklappt. Ein Button auf **VR Fitness** führt dorthin. Dort stehen Datenordner, Alters-/Gewichtsprofil, Keytel-Kalorienschätzung, Signalbereinigung, Wochenziele und automatische Aufzeichnung zur Verfügung. Die Option SteamVR-Ende verhindert automatische Aufzeichnung, solange SteamVR nicht läuft. Nach einem manuellen Stop wartet die automatische Aufzeichnung zunächst auf Ruhe.

**Tool starten** aktiviert die Datenquellen, aber allein noch keine Aufzeichnung. Für gespeicherte Daten **Session aufzeichnen** drücken oder unter Einstellungen automatische Sessions einschalten. VR Fitness zeigt Aufzeichnungsstatus, Messpunktzahl, Dateipfad und Schreibfehler an. Die Laufband-Zeit erscheint als **h:mm:ss**, zum Beispiel **1:35:00**; CSV-Dateien speichern weiterhin Sekunden. Die Session-Liste aktualisiert sich beim Öffnen und nach dem Speichern.

Fehlen ältere Aufzeichnungen, unter Einstellungen den bisherigen VR-Fitness-Datenordner auswählen. Bereits vorhandene CSV-Dateien können dort ausgewertet werden; ohne laufende Aufzeichnung fehlende Messwerte lassen sich nicht nachträglich rekonstruieren.

Bei aktiviertem Companion werden beendete Sessions im Datenordner unter `health-queue` vorgemerkt. Übertragung erfolgt an dessen `/session`-Schnittstelle; nur ein bestätigter Empfang entfernt den Warteschlangeneintrag. Schritte und Kalorien sind einzeln auswählbar. CSV und Auswertung bleiben erhalten. Unter **Sessions** lassen sich Daten als ZIP sichern und in einen separaten Importordner zurückholen. Wochenziele berücksichtigen vorhandene Summary-Dateien; gleichnamige Sicherungskopien werden nicht doppelt gezählt.

## OSCQuery als Standard

OSC in VRChat einschalten. HydroLink sucht `_oscjson._tcp` über mDNS und liest `OSC_IP`/`OSC_PORT` aus `?HOST_INFO`. Der HTTP-Port wird nicht als UDP-Port verwendet. Es gibt keinen stillen Rückfall auf 9000. Ohne gefundenes Ziel pausiert die Ausgabe. Manuelle Ziele sind ausdrücklich auswählbar.

Seit 0.14.5 lässt HydroLink UDP 9001 für VRCOSC frei und reserviert immer einen eigenen freien lokalen UDP-Empfangsport und veröffentlicht ihn mit seiner OSCQuery-Schnittstelle. VRChat kann es neben anderen OSC-Anwendungen finden. Das aktuelle Ziel wird regelmäßig geprüft. Die Firewall muss mDNS/OSCQuery zulassen. Diese Vorschau richtet sich an VRChat auf demselben Windows-PC.

## Voreinstellungen und Daten

VRTI: `ws://127.0.0.1:47126`, VRCOSC HeartRate: `ws://127.0.0.1:36210`, FitOSC: `ws://127.0.0.1:6547/`, Intiface: `ws://127.0.0.1:12345`. WindForce: Befehle UDP 4210, Discovery 4211; leere Geräte-IP verwendet das erste gefundene ESP32-Gerät. Cloudprovider benötigen gültige Zugangsdaten.

Einstellungen liegen unter `%LOCALAPPDATA%\VRC HydroLink`. Sessions werden im unter **Einstellungen** gewählten Datenordner gespeichert; standardmäßig ist dies dessen Unterordner `sessions`. Tokens und Pairing-Code sind mit Windows DPAPI für das aktuelle Benutzerkonto verschlüsselt. Für Layout-Export werden keine Zugangsdaten exportiert. Beim Öffnen alter CSVs bleiben Originaldateien unverändert; neue Notizen werden in einer eigenen `.hydrolink-note.txt`-Datei gespeichert.

## Prüfstand

Für Windows 0.16.6 sind 297 automatisierte App-Prüfungen, 14 separate MQTT-Prüfungen und 10 Updater-Prüfungen lokal bestanden. Alle neun Unity-Toy-Prefabs wurden im Editor validiert. Ausgiebige Hardware-Praxistests und der vollständige OSC-Netzwerktest stehen weiterhin aus.

## Dokumentation

- [OSC-Explorer, Zuordnungen und Haptics einrichten](docs/OSC-HAPTICS.md)

- [Funktionsvergleich und offene Originalfunktionen](docs/FEATURE-PARITY.md)
- [Build-Anleitung](docs/BUILD.md)
- [Plugin-SDK](docs/PLUGIN-SDK.md)
- [Architektur und Migration](docs/MIGRATION.md)
- [Prüfstand](docs/VERIFICATION.md)
- [Lizenzen](THIRD-PARTY-NOTICES.md)

Repository: `Hydroman-dot/VRC-HydroLink`. Entwicklungsvorschau; kein signierter Installer. Inno-Setup-Definition und CI-Workflow sind enthalten. .NET 8 wird nach Microsofts Supportplan bis 10. November 2026 unterstützt; vor einer späteren stabilen Veröffentlichung auf ein unterstütztes LTS aktualisieren.

Solace Pro besitzt einen eigenen App-Reiter und ein Unity-Prefab: [Funktionsumfang und Gerätevoraussetzungen](docs/SOLACE-PRO.md).

## Updates

Seit 0.14.1 prüft HydroLink beim Start auf eine neue öffentliche Version und fragt vor der Installation nach Zustimmung. Der portable Windows-Updater prüft die SHA256-Prüfsumme und pflegt eine einzelne Desktop-Verknüpfung; 0.14.2 korrigiert deren Erstellung auf OneDrive-Desktops. Er aktualisiert keine Unity-Projekte. Einrichtung und Rückkehr zur vorherigen Version: [Updater-Anleitung](docs/UPDATER.md). Release-Entwürfe sind noch nicht öffentlich verfügbar.

### Oberfläche und Home Assistant (0.15.0)

Verbindungen, OSCQuery, Programme und Plugins sind Unterreiter in **Einstellungen**. Allgemein & Fitness enthält Aufzeichnung, Profil, Datenordner und Modul-Anzeige. Dashboard und Fitness-/Session-Karten zeigen Zeitwerte als **h:mm:ss**, auch über 24 Stunden. Rohdaten und CSV bleiben in Sekunden; ungewöhnlich hohe Quellzähler werden nicht ohne gesicherte Einheit umgerechnet.

**Einstellungen → Home Assistant**: MQTT mit automatischen Live-Sensoren, Wiederverbindung und dauerhaftem Session-Sendepuffer mit Empfangsbestätigung. Die VR-Fitness-v1-Session-Schnittstelle wird verwendet; deren Empfänger muss in Home Assistant vorhanden sein. [Einrichtung und Protokoll](docs/HOME-ASSISTANT.md). Standardmäßig aus; mit lokalem Test-Broker geprüft, echter HA-Praxistest steht aus.

### Bluetooth-Puls (0.16.0, H9Z-Praxistest ausstehend)

Direkte Windows-BLE-Pulsquelle unter **Einstellungen → Bluetooth-Puls**, vorbereitet für Coospo H9Z. Eigene Geräteauswahl, Wiederverbindung und alle neun VRCOSC-Pulsparameter einschließlich Legacy-Ziffern, Glättung, Mittelwert, Normalisierung und Beat-Modi. Standardmäßig nicht aktiviert; kein automatischer Unity-Import. [Einrichtung, Parameter und Testgrenzen](docs/BLUETOOTH-HEARTRATE.md). Windows 10 ab Version 2004 / Windows 11 erforderlich.

### Threadmill

Unter **Threadmill → VRTI verbinden** kannst du das Laufband steuern. Bei stehendem Band wählt „Tempo übernehmen“ die Geschwindigkeit vor. „Start“ setzt das Band in Bewegung. Das Höchsttempo beträgt 6 km/h. Plugins verwenden dieselben Befehle. [Schnittstelle für VRTI und Alexa-Plugins](docs/VRTI-PLUGIN-API.md)

### VRTI-Zeiteinheit (0.16.4)

Die aktive Zeit wird beim Empfang von Millisekunden in Sekunden umgerechnet: `730364761` ergibt **202:52:44**. Unter **Einstellungen → Verbindungen** ist die Einheit auswählbar, weil die öffentliche VRTI-Dokumentation Sekunden beschreibt. Für die beobachtete Installation ist „VRTI liefert die aktive Zeit in Millisekunden“ voreingestellt. Historische CSVs werden nicht verändert; ihre alten Gesamtzeit-Spalten können noch um Faktor 1000 zu groß sein. Unabhängig gemessene Session-Dauer bleibt davon getrennt.

[Lizenz- und Herkunftsinventar](docs/LICENSE-AUDIT.md) · [Praxistestliste](docs/ACCEPTANCE-CHECKLIST.md)

### Eigenes Heartrate-Modul (0.16.4)
Puls und Avatar-Ausgabe lassen sich im Reiter **Heartrate** unabhängig von VR Fitness starten und stoppen. Unter **Module** kann Heartrate für den gemeinsamen Start ausgewählt werden; nach dem Update einmal aktivieren. Fitness und WindForce verwenden weiterhin ihre eingestellte Pulsquelle und teilen dieselbe Sensorverbindung. Das Stoppen von Fitness beendet die Avatar-Pulsausgabe nicht mehr.

### Module automatisch starten
Unter **Module** die gewünschten Module markieren. **Ausgewählte Module beim Öffnen von HydroLink starten** ein- oder ausschalten und **Einstellungen speichern** drücken. Ohne diesen Schalter startet HydroLink die Module erst auf Knopfdruck. Gemeinsam benötigte Quellen werden automatisch mitgestartet. Die separate Toy-Freigabe bleibt erforderlich.

### Fitness-Berichte
Unter **Sessions** eine Aufnahme auswählen. Die Auswertung zeigt Kennzahlenkarten und Puls-/Tempo-Graphen mit Zeitachsen; technische Rohwerte bleiben aufklappbar. **Bericht drucken / PDF** enthält beide Graphen und die aktuelle Session-Notiz. Fehlende Messwerte bleiben als Lücken sichtbar. Die CSV-Dateien werden nicht verändert.

## Lizenz und Herkunft

Der eigene HydroLink-Code steht unter der [MIT-Lizenz](LICENSE). Drittanbieter behalten ihre jeweiligen Lizenzen; insbesondere ist nicht jeder ausgelieferte Bestandteil MIT-lizenziert. Siehe [Drittanbieterhinweise](THIRD-PARTY-NOTICES.md), [Lizenzprüfung und offene Punkte](docs/LICENSE-AUDIT.md) und [Icon-Herkunft](docs/ASSET-PROVENANCE.md).

## Rückmeldungen und offene Abnahme

Im bisherigen Praxiseinsatz wurden VR Fitness/Aufzeichnungen, Coospo H9Z sowie das Zusammenspiel im Dauerbetrieb positiv zurückgemeldet. Das ersetzt keine vollständige Abnahme aller Fehler- und Wiederverbindungsfälle. Offen bleiben insbesondere Geräteprüfungen aller Toy-Profile, Update-Abfrage mit neuerer Version und die vollständige MQTT-Session-Bestätigung. Die [Praxistestliste](docs/ACCEPTANCE-CHECKLIST.md) trennt diese Rückmeldungen von noch ausstehenden Einzelprüfungen.

### Gush 2 — Quellstand 0.16.5

Eigenes Haptics-Profil mit Vibration und Oszillation; automatische Modellzuordnung, SPS, manuelle Regler und Stop. 294 App-, 14 MQTT- und 10 Updater-Prüfungen lokal bestanden. Windows-Paket veröffentlicht; inzwischen durch 0.16.6 ergänzt. Unity-Paket 0.16.5 exportiert, alle neun Prefabs im Editor validiert, keine Kompilierungsfehler. Echter Gerätetest offen. [Details](docs/GUSH-2.md).

### Pulsoid — Quellstand 0.16.6

Gemeinsame konfigurierbare VRCOSC-Parameter unter Einstellungen → Puls & Avatar. Begrenzte Empfangswartezeit, Wiederverbindung mit gestaffelter Pause und einstellbare Gültigkeitsdauer von Pulsoid-Messwerten. [Einrichtung und Testgrenzen](docs/PULSOID.md). Gush 2 wurde vom Projektinhaber als funktionierend zurückgemeldet; das ist keine vollständige Kanal-/Ausfallabnahme.

### Bluetooth-Puls — 0.16.7

Unter Einstellungen → Puls & Avatar stehen Verbindungsstatus und aktuelle bpm getrennt von der Sensorsuche. Alte Messungen werden ausdrücklich als nicht aktuell markiert. Nach fünf Sekunden ohne Daten wird fehlendes Signal angezeigt; nach 30 Sekunden erfolgt eine Wiederverbindung. Die Wartezeit beginnt erst nach dem Abonnieren der Messungen. Der Verbindungsaufbau ist auf 45 Sekunden begrenzt und beim Modulstopp abbrechbar. Der Praxistest mit dem H9Z (Hautkontakt, Sensor aus/an, Bluetooth aus/an, Wiederverbindung) steht für diese Korrektur noch aus.

### Manuelle Haptics — 0.16.8

Alle Toy-Reiter sind auch ohne Unity-Prefab sichtbar. „Manuell ohne VRChat starten“ aktiviert den Gerätetest direkt über Intiface, ohne Avatar-Abgleich oder OSC-Kontaktfreigabe. Ein Verlust der OSC-Erkennung beendet diesen eigenständigen Test nicht. Toy stoppen und Geräteverbindungsverlust bleiben wirksam. SPS-Aktivierung prüft weiterhin das Unity-Profil. Regler verwenden 1-%-Tastenschritte, 5-%-Seitenschritte und direkte Positionierung beim Klicken statt der ungeeigneten Standardschritte im Bereich 0–1. Hardwaretest der neuen Bedienung steht aus.

### OSC Router — 0.17.0

Eigenes Modul unter **OSC Hub → OSC Router**: Start/Stopp/Neustart, Autostart-Auswahl, feste IPv4-/UDP-Endpunkte, Mehrfachverteilung, Filter, Umrechnung, Profil-/Avatarregeln und Diagnoseverlauf. Gemeinsame OSC-Verbindung bleibt bei anderen aktiven Modulen erhalten. OSCQuery-Parameterfehler stoppen nicht mehr allein die Haptik. [Einrichtung, Grenzen und Tests](docs/OSC-ROUTER.md). Intiface und Unity-Wizard 0.16.5 bleiben erhalten.

Die Menüfreigabe wird nach Toy-Aktivierung wiederholt über frische OSCQuery-Werte abgeglichen. Ein anfängliches „aus“ beendet die Abfrage nicht mehr. Live-OSC-Ausschalten hat Vorrang vor alten HTTP-Antworten; ein später verlorenes Einschalten kann nach einer kurzen Sperrfrist und zwei frischen Bestätigungen erkannt werden. Stop, Avatarwechsel und Geräteverlust geben keine Ausgabe automatisch wieder frei. Der Toy-Reiter zeigt Quelle und Zeitpunkt der letzten erkannten Menüfreigabe.

### Spinel — Windows 0.17.1

Zehntes Desktop-Toy-Profil: Vibration, Hubgeschwindigkeit, manueller Betrieb ohne VRChat, Stop und gemeldeter Akkustand. Die Heizung und separate Turbo-Freigabe sind im aktuellen Intiface-/Buttplug-Profil nicht verfügbar. Unity-Wizard und Unity-Paket 0.17.1 enthalten jetzt das Spinel-Prefab mit getrennten SPS- und manuellen Reglern unter dem gemeinsamen HydroLink-Menü. Alle zehn Prefabs wurden im Unity-Editor validiert; Hardware- und Avatar-Build-Test stehen aus. [Funktionen, Quellen und Grenzen](docs/SPINEL.md). Die BPM-Anzeige in der Modulübersicht steht jetzt bei Heartrate statt VR Fitness.

### Plugin-Verwaltung — Windows 0.17.2

Mehrere Plugins gleichzeitig: einzeln freigeben, starten, stoppen, neu starten und mit der App starten. Eigene Seiten unter Einstellungen → Plugins. Dauerhafte Installation unabhängig vom Windows-App-Update, GitHub-Updateprüfung beim Start, bestätigte Installation mit Prüfsumme und Rückkehr zur vorherigen Version nach Neustart. Plugins nutzen den gemeinsamen OSC Hub. Kein OpenShock/PiShock-Plugin enthalten. [Bedienung, Paketformat und Grenzen](docs/PLUGINS.md).

### Plugins bei App-Updates behalten — 0.17.3

App-Updates übernehmen jetzt auch alte Plugins neben der EXE einschließlich ihrer lokalen Einstellungen. Verwaltete Plugins und gespeicherte Freigabe-/Autostart-Auswahl bleiben bestehen. Eine Startprüfung sichert den Übergang von älteren Updatern ab. Bei Dateikonflikten wird nicht überschrieben. [Details](docs/PLUGINS.md#app-updates-ab-0173).

### Plugin-Reiter und OSC-Diagnose — 0.17.4

Eigener Hauptreiter Plugins mit Verwaltung und einem Unterreiter je Plugin. Ansichten bleiben beim Aktualisieren der Liste erhalten. Typisierte Plugin-OSC-Eingänge werden vor der OSCQuery-Anmeldung registriert, einschließlich Kompatibilität für Hydro Haptic ESB 1.0.0 und dessen angepasste Parameternamen. Eine Empfangsanzeige zählt tatsächlich an das Plugin zugestellte Liveparameter; Abfragewerte werden nicht als Live-Signale ausgegeben. [Details](docs/PLUGINS.md#osc-eingänge-und-empfangsanzeige-ab-0174).

### OSC-Wiederanlauf und durchgehende Aufzeichnung — 0.17.5

- Ein geschlossener UDP-Zielport (z. B. beim Beenden von VRChat) darf den gemeinsamen OSC-Empfänger nicht beenden. Windows-UDP-Resetmeldungen werden unterdrückt; entsprechende vorübergehende Empfangsfehler werden abgefangen.
- Automatische Fitness-Aufzeichnungen starten mit dem Fitness-Modul, unabhängig von Laufbandbewegung. Die bisherige Fünf-Minuten-Ruheabschaltung entfällt auch für manuelle Sessions. Beendet wird manuell, beim Stoppen des Fitness-Moduls/der App oder optional mit SteamVR. Nach manuellem Stop erfolgt bis zum nächsten Modulstart kein automatischer Neustart.
- Die Beobachtung, dass VRCFT nach Avatarwechsel neu gestartet werden muss, bleibt gesondert zu prüfen. Dieser Fix behauptet keine Behebung eines VRCFT- oder VRChat-internen Fehlers.

### Plugins per GitHub-Link — 0.17.6

Unter **Plugins → Verwaltung** einen öffentlichen Repository-Link (`https://github.com/Anbieter/Repository`) einfügen und **Von GitHub herunterladen und installieren** wählen. HydroLink lädt das neueste stabile Release, prüft SHA-256 und Paketidentität und installiert es nach Bestätigung. Neue Plugins bleiben zunächst deaktiviert.

Das Release muss genau ein Paket `plugin.id-VERSION.zip` plus `plugin.id-VERSION.zip.sha256` enthalten. Das Paket benötigt ein kompatibles `plugin.json` im Hauptordner; dessen ID, Version und GitHubRepository müssen zum Release passen. Beliebige Quellcode-Repositories und private Repositories werden nicht unterstützt.

Für so installierte Plugins sind automatische Updates zunächst eingeschaltet. Pro Plugin lässt sich **Updates automatisch herunterladen** ausschalten. Bei aktivierter Startprüfung werden Updates vorbereitet; laufende Plugins bleiben unverändert, die neue Version gilt nach HydroLink-Neustart. Die vorherige Version bleibt für Rollback erhalten. Bestehende Plugins erhalten automatische Downloads erst, wenn der Schalter für sie aktiviert wird. SHA-256 prüft die Übertragung, nicht die Vertrauenswürdigkeit des Anbieters.

### SPS-Zuordnung pro Avatar und Toy (0.17.8)

Unter **Haptics** im jeweiligen Toy-Reiter **SPS-Quellen zuordnen** öffnen. Pro Toy sind alle Plugs und Sockets, ausgewählte Quellen oder keine SPS-Quelle wählbar. Das vorhandene Unity-Paket bleibt kompatibel.
