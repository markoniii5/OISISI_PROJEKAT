# Sajam knjiga

Projekat iz predmeta **Osnovi informacionih sistema i softverskog inženjerstva**, školska 2026/2027.

Informacioni sistem uprave sajma knjiga – aplikacija namijenjena referentu sajma.
Aplikacija je pisana u jeziku C# (.NET 10) i sastoji se od zajedničkog `Core` sloja, konzolnog interfejsa (`SajamKnjiga.Cli`) i grafičkog korisničkog interfejsa (`SajamKnjiga.GUI` – WPF).

## Pokretanje

1. Otvoriti `SajamKnjiga.slnx` u Visual Studio 2026.
2. Za pokretanje aplikacije u konzoli: desni klik na **SajamKnjiga.Cli** → **Set as Startup Project**, zatim **F5**.
3. Za pokretanje grafičkog interfejsa (WPF): desni klik na **SajamKnjiga.GUI** → **Set as Startup Project**, zatim **F5**.

## Druga faza (WPF / GUI)

U drugom dijelu domaćeg zadatka fokus je bio na grafičkom interfejsu, povezivanju domenskih modela sa WPF prikazima:

- **Lokalizacija (`sr-RS` / `en-US`):** podrška za promjenu jezika preko `TranslationSource` i resursnih ključeva (uključujući naslov aplikacije, poruke i nazive tabova).
- **Glavni prozor (`MainWindow`):** tabovi za posjetioce, autore, knjige i izdavače, pretraga, sortiranje, paginacija, prečice na tastaturi, meni i statusna traka.

## Podaci

Podaci se čuvaju u folderu `Data` (odnosno u izlaznom folderu aplikacije koji `Storage<T>` koristi pri pokretanju) i automatski se učitavaju/čuvaju.
Svaki tip entiteta ima svoj fajl (`knjige.txt`, `zelje.txt`, `kupovine.txt`, `autori_knjige.txt`, `izdavaci_knjige.txt` itd.), a vrijednosti u jednom redu su odvojene znakom `|`.

## Podjela posla

### Student 1 – Marko Nikolić

- **Faza 1:** Modeli: `Posjetilac`, `Kupovina`, `Izdavac`; DAO i serijalizacija: `PosjetilacDAO`, `KupovinaDAO`, `IzdavacDAO`; funkcionalnosti: prikaz, dodavanje, izmjena i brisanje posjetilaca, lista želja i kupovine, pretraga i sortiranje posjetilaca, statusna i meni traka, postavljanje šefa izdavača, poređenje posjetilaca po knjigama.
- **Faza 2 (GUI/MVC):** `PosjetilacDTO`, `PosjetilacController`, `PosjetilacWindow`, tok kupovine/poništavanja kupovine i povezivanje sa `PosjetilacZeljaDAO`.

### Student 2 – Nikola Marčeta

- **Faza 1:** Modeli: `Adresa`, `Autor`, `Knjiga`, `AutorKnjiga`; serijalizacija i čuvanje podataka: `ISerializable`, `Serializer`, `Storage`; DAO: `AdresaDAO`, `AutorDAO`, `KnjigaDAO`, `AutorKnjigaDAO`; konzola: `ConsoleViewUtils`, `AdresaConsoleView`, `AutorConsoleView`, `KnjigaConsoleView`; glavni meni (`Program.cs`).
- **Faza 2 (GUI/MVC):** integracija i podrška u `MainWindow` (pretraga, sortiranje, paginacija, lokalizacija, otvaranje dijaloga za knjige/autore/izdavače i povezivanje delegata za razrješavanje autora i izdavača).