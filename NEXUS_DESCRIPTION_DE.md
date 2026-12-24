Wandering Horde Sandbox

[heading][color=#e8892a]Kurzbeschreibung[/color][/heading]

[quote]Ergänzt vier Sandbox-Optionen für Wanderhorden: an oder aus, Größe, Stärke und Häufigkeit. Sie stehen im Bereich Welt direkt vor den Blutmond-Optionen.[/quote]

[line]

[heading][color=#e8892a]Was macht die Mod?[/color][/heading]

7 Days to Die hat für den Blutmond eigene Sandbox-Einstellungen, Wanderhorden sind dagegen fest im Spielcode. Sie kommen oder sie kommen nicht, immer in derselben Größe und immer mit derselben Mischung. Eine normale Wanderhorde hat 2 bis 11 Zombies.

Wandering Horde Sandbox ergänzt im Sandbox-Menü unter [b]Welt[/b] vier Optionen für Wanderhorden, direkt vor den Blutmond-Optionen. Mit den Standardwerten verhält sich das Spiel wie ohne die Mod.

[line]

[heading][color=#e8892a]Funktionen[/color][/heading]

[list]
[*][b]Wanderhorden:[/b] Ja oder Nein
[*][b]Größe:[/b] 100, 150, 200, 300, 400, 500, 750 oder 1000 Prozent - 100 Prozent ist Vanilla mit 2 bis 11 Zombies
[*][b]Stärke:[/b] Leicht, Normal, Stark, Sehr stark oder Extrem - Normal ist Vanilla
[*][b]Häufigkeit:[/b] 50, 100, 200, 300 oder 400 Prozent - 100 Prozent ist Vanilla, etwa alle 12 bis 24 Spielstunden
[*]Der Vanilla-Wert ist bei jeder Option mit [b](Standard)[/b] gekennzeichnet
[*]Die Werte werden in eigenen Voreinstellungen und im Sandbox-Code gespeichert
[*]Texte auf Deutsch und Englisch
[/list]

[line]

[heading][color=#e8892a]So wirkt die Stärke[/color][/heading]

Normal ist die Vanilla-Horde. Die drei höheren Stufen mischen verwilderte, verstrahlte und Elite-Zombies dazu, und ihr Anteil wächst mit deiner Spielstufe: am Anfang kommen wenige, später immer mehr.

Anteil harter Zombies in der Horde, als Beispiel:

[code]
Spielstufe    Stark    Sehr stark    Extrem
10            0 %      0 %           9 %
50            3 %      34 %          74 %
100           40 %     78 %          86 %
[/code]

[list]
[*][b]Leicht[/b] nutzt nur die frühen Hordenstufen
[*]Dein eingestellter maximaler Gegnertyp gilt weiterhin - die Stärke-Option ergänzt Zombie-Varianten, sie hebt die Gegnertyp-Grenze nicht an
[*]Reine Tierhorden (Hunde, Wölfe, Geier, Bären) bekommen keine härteren Varianten
[/list]

[line]

[heading][color=#e8892a]Bedienung[/color][/heading]

Die Mod arbeitet über die Sandbox-Optionen, im Spiel ist nichts zu drücken.

[list=1]
[*]Neue Welt anlegen und die Sandbox-Optionen öffnen.
[*]Den Bereich [b]Welt[/b] öffnen. Die vier Wanderhorden-Optionen stehen direkt über den Blutmond-Optionen.
[*]Werte einstellen und bei Bedarf in einer eigenen Voreinstellung speichern. Die Werte werden mit dem Sandbox-Code der Welt gespeichert und mit ihr wieder geladen.
[/list]

Stehen die Wanderhorden auf [b]Nein[/b], sind die anderen drei Optionen im Menü gesperrt.

[b]Hinweis:[/b] [b]Nein[/b] schaltet nur die automatischen Horden ab. Der Konsolenbefehl [b]spawnwandering h[/b] geht weiter und startet eine Horde, dann in Normalgröße.

[line]

[heading][color=#e8892a]Installation[/color][/heading]

[list=1]
[*]Archiv herunterladen und entpacken.
[*]Den vollständigen Ordner [b]WanderingHordeSandbox[/b] in den Ordner [b]Mods[/b] der 7-Days-to-Die-Installation kopieren.
[*]Easy Anti-Cheat ausschalten.
[*]Das Spiel vollständig neu starten.
[/list]

Der Pfad sollte danach etwa so aussehen:

[code]7 Days To Die/Mods/WanderingHordeSandbox/ModInfo.xml[/code]

[line]

[heading][color=#e8892a]Anforderungen[/color][/heading]

[list]
[*]7 Days to Die V3.5 (b16). Andere Spielversionen sind nicht getestet
[*]Easy Anti-Cheat muss ausgeschaltet sein
[*]Es ist kein zusätzlicher Download nötig
[*]Harmony bringt das Spiel selbst mit, in [b]Mods/0_TFP_Harmony[/b]. Dieses Paket enthält [b]keine[/b] Harmony-DLL, sie darf nicht von Hand ergänzt werden
[/list]

[line]

[heading][color=#e8892a]Mehrspieler[/color][/heading]

Die Mod arbeitet auf dem Server beziehungsweise beim Host des Spiels und muss dort installiert sein. Wer die Optionen im Menü einstellen will, braucht sie zusätzlich auf dem eigenen Rechner. Ob Mitspieler ohne die Mod problemlos beitreten können, ist nicht getestet.

[line]

[heading][color=#e8892a]Kompatibilität[/color][/heading]

Blutmond-Horden werden von dieser Mod nicht verändert.

Mods, die die Größe der Wanderhorden selbst ändern, zum Beispiel [b]Bigger Hordes[/b], multiplizieren sich mit der Größen-Option. Nutze von beiden nur eine, wenn du vorhersagbare Hordengrößen willst. Eine allgemeine Kompatibilität mit allen Spawn- oder Overhaul-Mods ist nicht garantiert.

[line]

[heading][color=#e8892a]Bekannte Einschränkungen[/color][/heading]

[list]
[*][b]Spielstufe 50, 100, 150 und so weiter:[/b] Bei genau diesen Werten kommt keine Wanderhorde. Das ist Vanilla-Verhalten und keine Folge der Mod
[*][b]Limit lebender Zombies:[/b] Ist das Limit gleichzeitig lebender Zombies erreicht (normal 64), kommt der Rest der Horde nach, sobald wieder Platz ist
[*][b]Beute:[/b] Größere Horden bringen mehr Beute, weil die Vanilla-Beutechance weiterhin bei jedem dritten Wanderhorden-Zombie greift
[*][b]Tiere:[/b] Reine Tierhorden behalten ihre Vanilla-Stärke
[*][b]Nicht getestet:[/b] Mitspieler ohne die Mod sowie Spielversionen außer V3.5
[/list]

[line]

[heading][color=#e8892a]Deinstallation[/color][/heading]

Spiel beenden und den Ordner [b]WanderingHordeSandbox[/b] aus dem Ordner [b]Mods[/b] löschen. Gespeicherte Voreinstellungen bleiben nutzbar, die Wanderhorden laufen wieder wie in Vanilla. Getestet ist das mit gespeicherter Voreinstellung und neuer Welt; eine bestehende Welt nach dem Entfernen der Mod weiterzuspielen ist nicht getestet. Sichere wie immer vorher deinen Spielstand.

[line]

[heading][color=#e8892a]Fehlerberichte (Bug reports)[/color][/heading]

Bitte melde Probleme über den Reiter [b]Bugs[/b] auf dieser Modseite und gib diese Angaben mit an:

[list]
[*]Deine Version und Build-Nummer von 7 Days to Die
[*]Deine Version von Wandering Horde Sandbox
[*]Einzelspieler oder Mehrspieler, mit Host-, Server- oder Client-Rolle
[*]Die vier eingestellten Optionswerte
[*]Nachvollziehbare Schritte und was du erwartet hast
[*]Weitere installierte Spawn-, Horden- oder Overhaul-Mods
[*]Wenn möglich ein Screenshot der Sandbox-Optionen und der Horde
[*]Die passende Stelle aus dem Client- oder Server-Log
[/list]

[line]

[heading][color=#e8892a]Credits[/color][/heading]

Entwickelt von [b]Eltern vs Zombies[/b]

[url=https://www.youtube.com/@ElternVSZombies]Eltern vs Zombies auf YouTube[/url]

Wandering Horde Sandbox nutzt Harmony, um die Optionen ins Sandbox-Menü einzutragen; Harmony liefert 7 Days to Die selbst mit. Die Zombie-Outfits im Horden-Screenshot stammen aus der separaten Mod Colorful Vanilla Zombies.

[line]

[heading][color=#e8892a]Berechtigungen[/color][/heading]

Du darfst diese Mod verändern und als Bestandteil anderer Projekte, zum Beispiel Overhauls, verwenden, wenn [b]Eltern vs Zombies[/b] als ursprünglicher Autor genannt wird.

Quellcode: [url=https://github.com/hewal-dev/WanderingHordeSandbox]github.com/hewal-dev/WanderingHordeSandbox[/url]
