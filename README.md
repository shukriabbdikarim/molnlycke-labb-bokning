# Mölnlycke – Labb och instrumentbokning

## Projektbeskrivning

Detta projekt är en fiktiv lösning för Mölnlycke Health Care
med syfte att förbättra bokningen och hanteringen av
laboratorieinstrument.

Systemet ska ersätta den manuella bokningsprocessen
och minska risken för dubbelbokningar, obehöriga
bokningar och användning av trasiga instrument.

Lösningen ska även ge labbchefer bättre överblick
över instrumentens nyttjandegrad.

## Användarroller

### Forskare

- Visa och filtrera instrument.
- Boka instrument med giltig utbildningsbehörighet.
- Visa och avboka egna bokningar.
- Felanmäla instrument och ta emot notiser.

### Labbchef

- Registrera och återkalla utbildningsbehörigheter.
- Godkänna och avslå bokningar.
- Hantera felanmälningar och driftstatus.
- Följa instrumentens nyttjandegrad.

### Administratör

- Hantera laboratorier och instrument.
- Hantera användare och användarroller.
- Tilldela laboratorier till labbchefer.

## Del A – Planering och design

| Dokument | Innehåll |
|---|---|
| [01 – Företaget](docs/01-foretaget.md) | Företagsbeskrivning, intressenter, personas, problemformulering och avgränsningar. |
| [02 – Kundfrågor](docs/02-kundfragor.md) | Kundfrågor, svar och påverkan på lösningen. |
| [03 – Use cases](docs/03-use-cases.md) | Use case-diagram och användningsfall. |
| [04 – User stories](docs/04-user-stories.md) | 14 user stories och fyra missbruksberättelser med acceptanskriterier. |
| [05 – Design](docs/05-design/README.md) | Handritade skisser, nio wireframes och klickbar prototyp. |
| [06 – Teknisk planering](docs/06-teknisk-plan.md) | ER-diagram, arkitektur, API-endpoints, behörighetsmatris och mätvärden. |
| [AI-logg](docs/ai-logg.md) | Arbetsprocess och användning av AI. |

## Klickbar prototyp

[Öppna prototypen i Figma](https://www.figma.com/proto/DxMLI0RTZGGgx5nqMOMzdP/Untitled?node-id=2-2&p=f&t=mPLiWuK26zJ5cXhm-0&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=2%3A2&show-proto-sidebar=1)

Prototypen visar huvudflödena för forskare,
labbchef och administratör.

## GitHub Project

[Öppna GitHub Project](https://github.com/users/shukriabbdikarim/projects/2)

Projektet innehåller:

- Tre epics.
- 14 user stories.
- Fyra missbruksberättelser.
- Acceptanskriterier och MoSCoW-prioritering.
- Projektfält och automatiseringar.
- Milestones för Del A och Del B.

### Projektvyer

- Board – arbetsuppgifter grupperade efter status.
- Table – arbetsuppgifter grupperade efter epic.
- Roadmap – tidsplanering utifrån iteration.
- Must – prioriterade user stories.

### Tidsplanering

Projektets iteration har anpassats efter
kompletteringstillfällets inlämningsperiod.

Iteration 1: 14–20 december 2026.

Deadline för Del A och Del B: 20 december 2026.

## Planerad teknisk lösning

- Frontend: React och TypeScript.
- Backend: ASP.NET Core Web API, .NET 10.
- Databas: Entity Framework Core och SQLite.
- Autentisering: JWT.
- Versionshantering: Git och GitHub.
- Automatiserad byggning och testning: GitHub Actions.
- Planerad containerhantering: Docker och Docker Compose.

## Del B – Bygga och leverera

Implementering, testning och driftsättning
genomförs under Del B.

README kompletteras med instruktioner för lokal
körning, testkonton, testresultat, mätvärden,
demonstration och länk till den driftsatta applikationen.

## Avgränsningar

Projektet är ett utbildningsprojekt baserat på ett
fiktivt kundcase. Ingen verklig patientinformation,
hälsodata eller annan känslig verksamhetsdata används.

## Del B – Uppmätta verksamhetsmått

Mätperiod: 14–20 december 2026.
Laboratorium: Materiallabb.
Datakälla: lokalt körd applikation med fiktiva testbokningar.

### Mätvärde 1 – Bokningar som påverkas av driftstopp

En framtida aktiv bokning av Mikroskop påverkades av den registrerade felanmälan. Bokningen markerades som berörd, en notis skapades och nya bokningar blockerades under driftstoppet.

Uppmätt resultat: 1 unik berörd bokning under vald vecka.

### Mätvärde 2 – Nyttjandegrad

| Instrument | Bokade timmar | Schemalagda timmar | Nyttjandegrad |
|---|---:|---:|---:|
| Centrifug | 1 | 45 | 2,22 % |
| Laboratorievåg | 0 | 45 | 0 % |
| Mikroskop | 2 | 45 | 4,44 % |

Manuell kontroll för Mikroskop: 2 / 45 x 100 = 4,44 %.
Resultatet överensstämmer med statistikvyn.

Mätningen avser fiktiv testdata och bekräftad bokad tid, inte faktisk användning. Resultaten visar systemets funktionalitet, inte en uppmätt förbättring av kundens verkliga verksamhet.

## Del B – Slutleverans

### Driftsatt applikation

- Labbportalen: https://molnlycke-labb-bokning-production.up.railway.app/
- Hälsokontroll: https://molnlycke-labb-bokning-production.up.railway.app/health

Applikationen är driftsatt på Railway med HTTPS, Docker och en beständig SQLite-volym.

### Demokonton

| Roll | E-post |
|---|---|
| Forskare – Anna | forskare@labb.example |
| Forskare – Erik | forskare2@labb.example |
| Labbchef | labbchef@labb.example |
| Administratör | admin@labb.example |

Gemensamt demolösenord: `Demo!Labb2026`

Kontona och verksamhetsinformationen är fiktiva och avsedda för demonstration.

### Lokal körning med Docker

Förutsättning: Docker Desktop med Docker Compose.

Kör följande i PowerShell från projektets rot för att skapa en lokal JWT-nyckel om en .env-fil inte redan finns:

```powershell
if (-not (Test-Path .env)) {
    $bytes = New-Object byte[] 64
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    $rng.Dispose()
    "JWT_KEY=$([Convert]::ToBase64String($bytes))" | Set-Content -Encoding ASCII .env
}
docker compose up --build -d
```

Öppna http://localhost:8080.

Stoppa applikationen med:

```powershell
docker compose down
```

Databasen bevaras i Docker-volymen. Lokal databas och Railway-databas är separata.

### Tester och kvalitetssäkring

- 81 godkända automatiserade tester.
- 20 enhetstester och 61 integrationstester.
- Frontend kontrollerad med lint och produktionsbygge.
- Docker-bygge och inloggning verifierade.
- Lokal databaslagring verifierad efter återskapande av container.

Kör tester lokalt med:

```powershell
dotnet test
npm --prefix frontend ci
npm --prefix frontend run lint
npm --prefix frontend run build
```

### CI/CD

GitHub Actions bygger och testar backend och frontend.
Ett separat deploy-jobb är konfigurerat för driftsättning till Railway efter godkända tester vid ändringar på main.

Driftsättningsnyckeln lagras som en GitHub Actions-secret.

### Leveransomfattning

- Samtliga 11 Must-user stories implementerade.
- Should US3.2 för instrumentadministration implementerad.
- US3.1 och US3.3 kvarstår som möjliga vidareutvecklingar.

### Dokumentation

- [Teknisk plan](docs/06-teknisk-plan.md)
- [Säkerhetsgranskning](docs/sakerhetsgranskning.md)
- [AI-logg](docs/ai-logg.md)

### Begränsningar

Systemet är en demonstrationsapplikation med fiktiva uppgifter.
Railways tillgänglighet beror på aktuell plan och tillgängliga krediter.
SQLite används med en instans och beständig volym.
Railway-containern körs med root-behörighet för volymåtkomst, vilket bör förbättras inför verklig produktionsdrift.

## Slutreflektion

- [Reflektion över Del B](docs/reflektion.md)

## Verifiering av CI/CD

- GitHub Actions: körning #28, Pull Request #58.
- Build-and-test: godkänt.
- Deploy: godkänt.
- Total körtid: 1 minut och 53 sekunder.
- Railway: driftsättning via CLI verifierad 2026-12-17.
- Beständig databaslagring verifierad 2026-12-18 genom att tidigare mikroskopbokning fanns kvar.
- Automatisk driftsättning hanteras av GitHub Actions.
