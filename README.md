
# EasyRest – Dokumentation

##  Projektübersicht

„EasyRest“ ist ein Kassensystem für Restaurants, mit dem Kellner Bestellungen pro Tisch aufnehmen, speichern und verwalten können.  
Das System wurde in C# (WPF) entwickelt und nutzt das MVVM zur klaren Trennung von Logik und Oberfläche.

##  Ziel des Projekts

Das Ziel von EasyRest ist es, den Bestellprozess im Restaurant zu vereinfachen:

- Jeder Tisch kann separat verwaltet werden.  
- Artikel sind nach Kategorien und Unterkategorien sortiert.  
- Offene Bestellungen bleiben auch beim Tischwechsel gespeichert.  
- Es kann jederzeit eine Rechnung erstellt werden.  
- Jeder Tisch kann gespeichert und gelöscht werden.

## Projektstruktur

WPF-EasyRest
│
├── 📁 Helpers
│ └── RelayCommand.cs
│
├── 📁 Models
│ ├── Artikel.cs
│ ├── BestellManager.cs
│ ├── Kategorie.cs
│ ├── Tisch.cs
│ └── Unterkategorie.cs
│
├── 📁 View
│ ├── MainWindow.xaml
│ ├── MainWindow.xaml.cs
│ ├── TischplanWindow.xaml
│ └── TischplanWindow.xaml.cs
│
├── 📁 ViewModels
│ ├── MainViewModel.cs
│ ├── TischplanViewModel.cs
│ └── ViewModelBase.cs
│
├── 📁 Properties
│ └── PublishProfiles
│ └── FolderProfile.pubxml
│
├── App.xaml
├── App.xaml.cs
├── ArtikelList.txt
├── AssemblyInfo.cs
└── README.md


##  Technische Umsetzung

###  Sprache

- C# / .NET 9
- WPF (Windows Presentation Foundation) für die Benutzeroberfläche

##  Hauptfunktionen

###  1.Tischverwaltung

- Jeder Tisch hat eine eigene Bestellung.
- Wechsel zwischen Tischen lädt automatisch die jeweilige Bestellung.
- Wenn der Tisch geschlossen wird, wird automatisch eine Sicherungsdatei erstellt(Rechnung).

###  2.Artikelverwaltung

- Artikel werden aus der Datei `ArtikelList.txt` geladen.
- Struktur: Kategorien → Unterkategorien → Artikel.
- Klick auf Artikel fügt ihn zur Bestellung hinzu.

###  3.Preisberechnung

- Netto, MwSt (19 %) und Gesamtpreis werden automatisch berechnet.
- Änderungen (Menge erhöhen, Artikel entfernen) werden live aktualisiert.

###  4.Rechnungs/ Bestellung funktion

  - Bestellung – speichert aktuelle Bestellung (bleibt offen) speichert im ordner Bestellung, 
	sendet die bestellung zu einem Drucker in die Küche oder Bar die später hinzugefügt werden Können.
  - Tisch Abrechnen – erstellt eine Datei im Ordner 'Rechnungen' für den Kunde und schließt den Tisch.


###  5.Benutzeroberfläche

- Übersichtliche Struktur mit Buttons, Kategorien und Scrollbereich.
- Rechte Seite zeigt aktuelle Bestellung mit Preisen.
- Vier Hauptbuttons:
	- Tischplan
	- Tisch Stornieren
	- Bestellung Senden
	- Tisch Abrechnen

## Datei: ArtikelList.txt (Beispiel)

```text
"Vorspeisen"
"Salate"
1001 Gemischter_Salat 5,90 €
1002 Rindercarpaccio 8,90 €

"Hauptgerichte"
"Fleischgerichte"
2001 Schweineschnitzel 12,90 €
2002 Rindersteak 18,90 €
```

Diese Datei ist die Basis für alle Artikel, Kategorien und Unterkategorien im System.

## Beispiel Rechnung
```
╔════════════════════════════════════════╗
║           EasyRest Rechnung            ║
╚════════════════════════════════════════╝
Tisch: 3
Datum: 13.10.2025 20:17
------------------------------------------
Artikel                      Menge   Preis
------------------------------------------
Rindercarpaccio               1     8,90 €
Schweineschnitzel             2    25,80 €
------------------------------------------
Netto:                             29,33 €
MwSt (19%):                         5,57 €
Gesamt:                            34,90 €
------------------------------------------
Vielen Dank für Ihren Besuch!
```

## Beispiel Bestellung
```
╔════════════════════════════════════════╗
║          EasyRest Bestellung           ║
╚════════════════════════════════════════╝
Tisch: 3     Datum: 13.10.2025 20:17
------------------------------------------
Artikel                      Menge   Preis
------------------------------------------
Rindercarpaccio               1     8,90 €
Wasser 0,50L                  2     5,80 €
------------------------------------------
Gesamt:                            34,90 €
------------------------------------------
Drucker: Küche - 1/ Bar - 2
```

## Datenhaltung
Das Programm nutzt keine Datenbank, sondern arbeitet:
- Mit temporären Objekten im Speicher
- Mit automatischen Textdateien(Rechnungen / Bestellungen)
- Mit Sammlungen (Dictionary<int, Bestellung>) zur Tischverwaltung

## Fehlerbehandlung
- Falls `ArtikelList.txt` fehlt, wird automatisch ein Beispielartikel geladen.
- Meldungsboxen (`MessageBox`) informieren den Benutzer über alle Aktionen.

##  Fazit
Das Projekt *EasyRest* zeigt ein funktionsfähiges, praxisnahes Kassensystem mit:
- Strukturierter Codebasis (MVVM)
- Echtzeitberechnung von Preisen
- Multi-Tisch-Speicherung
- Benutzerfreundlicher WPF-Oberfläche

##  Ersteller
Mario Mendes  
Projekt: EasyRest – Kassensystem für Restaurants 
Entwickelt in: C# (WPF) 
Datum: Oktober 2025
