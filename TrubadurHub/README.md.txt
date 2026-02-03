# TrubadurHub

TrubadurHub är en fullstack webbapplikation byggd i **ASP.NET Core / Blazor Server**  
för en trubadur/musiker med:

- Publik webbplats (spelningar, nyheter, bokningsförfrågan, sociala länkar)
- Webbshop (kundkorg, beställning, lagerhantering)
- Adminläge (CRUD för gigs, produkter, nyheter, bokningar och ordrar)
- Realtidsuppdatering av lager via SignalR
- Filuppladdning (bilder / media)
- Identity-baserad autentisering och rollhantering

Projektet är byggt som ett **skol-/demoprojekt** – ingen riktig betalning sker.

---

## Teknikstack

- **.NET 8**
- **Blazor Server**
- **ASP.NET Core**
- **Entity Framework Core (SQLite)**
- **ASP.NET Identity**
- **SignalR**
- **Bootstrap + egen CSS**
- **SQLite-databas**

---

## Publika sidor

Den publika webbplatsen är tillgänglig utan inloggning och innehåller:

- Startsida
- Kalender med kommande spelningar
- Nyheter
- Bokningsförfrågan
- Webbshop
- Följ oss (sociala medier)

---

## Adminläge

Adminläget är skyddat med **ASP.NET Identity** och rollen **Admin**.

### Hur man hittar admin-inloggningen
För att inte störa den publika designen är admin-inloggningen **diskret placerad**:

- I navigationsmenyn (höger sida) finns en **liten punkt (•)**  
- Klicka på punkten för att komma till `/login`
- Endast användare med rollen **Admin** får tillgång till `/admin`
- Logga in med lösenord Passw0rd! och admin@local som användarnamn 

När man är inloggad som admin visas dessutom:
- Admin-länk i menyn
- Administrationssidor för produkter, gigs, bokningar, nyheter och ordrar

---

## Projektstruktur (översikt)

- `Pages/` – Publika Blazor-sidor
- `Pages/Admin/` – Admin-sidor (skyddade via `[Authorize]`)
- `Domain/` – Domänmodeller
- `Application/` – Interfaces och affärslogik
- `Infrastructure/` – Databas, repositories, Identity
- `wwwroot/` – CSS, bilder, uppladdade filer

---

## Noteringar

- CSS är skriven manuellt ovanpå Bootstrap för att skapa ett varmt,
  akustiskt “trubadur-tema”
- Projektet är avsett för utbildning och demonstration
- Vissa förbättringar (t.ex. CSS isolation, mer avancerad responsivitet)
  är identifierade som framtida utveckling
