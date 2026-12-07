# Threadmill und VRTI für Plugins

Unter **Threadmill → VRTI verbinden** öffnet HydroLink den konfigurierten VRTI-WebSocket. VR Fitness und WindForce teilen sich dieselbe Verbindung. VRTI muss seine lokale WebSocket-API aktiviert haben (Standardport 47126).

## Aufruf aus einem Alexa-Plugin

Das Plugin referenziert HydroLink.Sdk und nutzt den Bus seines IPluginContext. Für eine Sprachaktion „Tempo auf zwei“ und eine separate Startabsicht:

```csharp
var status = Vrti.Execute(context.Bus, "SetTargetSpeed", 2.0);
// Erst bei einer eigenen Startabsicht:
Vrti.Execute(context.Bus, "Start");
// Bei einer Stoppabsicht:
Vrti.Execute(context.Bus, "Stop");
```

Der synchrone Aufruf gehört auf einen Hintergrundthread. Er liefert „vorgewählt“ oder „gesendet“. Bei fehlender Verbindung, unzulässigen Werten oder Sendefehlern wirft er InvalidOperationException. Ein erfolgreiches Senden bestätigt nur die Übergabe. Für die tatsächliche Bewegung das Ereignis TreadmillStateUpdated auswerten. Bewegungskommandos nach Timeout oder Verbindungswechsel nicht automatisch wiederholen.

Für korrelierte Antworten vor dem Aufruf `context.Bus.Subscribe("provider/VRTI/raw", ...)` registrieren und als viertes Argument eine eigene Guid übergeben. Im VRTI-Ereignis refId mit dieser Guid vergleichen. payload ist üblicherweise eine JSON-kodierte Zeichenfolge. Das Abonnement beim Beenden freigeben. Verbindungswechsel erscheinen auf `provider/VRTI/status` (connected/disconnected), der dekodierte Bandzustand auf `vrti/state`. Für den Anfangszustand GetTreadmillState anfordern.

| Befehl | Payload / Verhalten |
|---|---|
| Start / Stop (HydroLink) | Start nutzt Vorwahl oder explizite km/h. Stop sendet null km/h. |
| SetTargetSpeed | km/h, höchstens 6 und innerhalb von Gerätelimit und Benutzerlimit. Im Stillstand nur Vorwahl. Null stoppt. |
| SetSpeedLimit | km/h innerhalb der Gerätegrenzen, höchstens 6. |
| GetTreadmillState / GetAutoWalkSettings / GetStatistics | Ohne Argument. |
| ToggleAutoWalk / ToggleYawLock | true, false oder ohne Argument umschalten. |
| SetAutoWalkSpeedMultiplier | Faktor von 0 bis 2. |
| SetAutoWalkSpeedOffset | −1 bis +1. |
| SetAutoWalkSpeedOverride | 0 bis 1, null hebt den Override auf. |
| CenterYawLock | Ohne Argument. Aktive Richtungssperre und bekannte Headset-Richtung erforderlich. |
| SetInputMode | VRChatOSC oder XInput als String. |
| EventSubscribe / EventUnsubscribe | Array von Ereignisnamen. Abonnements gelten für die gemeinsame Verbindung. Die vier Basisereignisse bleiben aktiv. Zusätzliche Abonnements nach Wiederverbindung erneuern. |
| ResetStatistics | Setzt die aktuelle VRTI-Sitzungsstatistik zurück. |
| GetHistoricMonthlyStats / GetHistoricDailyStats / GetHistoricSessions | Objekt mit startTime (inklusive) und endTime (exklusive), jeweils Unix-Millisekunden. |

Die Vorwahl gehört zur Verbindung und wird von Oberfläche und Plugins geteilt. Nach erneutem Verbinden beginnt sie bei 1 km/h. HydroLink sendet beim Verbindungsaufbau ausschließlich Abonnement und Zustandsabfragen.

[VRTI-Befehlsreferenz](https://raphii.co/vrti/developer/websocket-api/command-reference/) · [VRTI-Ereignisse](https://raphii.co/vrti/developer/websocket-api/event-reference/)
