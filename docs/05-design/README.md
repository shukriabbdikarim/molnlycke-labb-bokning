# 05 – Design, wireframes och prototyp

## 1. Designens syfte

Syftet med designen är att visa hur bokningssystemet
för laboratorier och instrument ska fungera innan
utvecklingen påbörjas.

Designen utgår från kundens behov, kundfrågorna,
use cases och user stories.

Systemet har tre användarroller:

- Forskare
- Labbchef
- Administratör

Gränssnittet är på svenska och har en enhetlig design
med tydliga menyer, knappar och statusmarkeringar.

## 2. Klickbar prototyp

Prototypen är framtagen i Figma och visar de planerade
användarflödena för samtliga tre roller.

[Öppna den klickbara prototypen i Figma](https://www.figma.com/proto/DxMLI0RTZGGgx5nqMOMzdP/Untitled?node-id=2-2&p=f&t=mPLiWuK26zJ5cXhm-0&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=2%3A2&show-proto-sidebar=1)

Prototypen visar systemets planerade funktioner.
Den är inte kopplad till någon databas eller backend.

## 3. Wireframes

### 3.1 Inloggning

Användaren loggar in och får tillgång till funktioner
utifrån sin användarroll.

User story: US-1.1.

![Inloggning](01-inloggning.png)

### 3.2 Instrumentöversikt

Forskaren kan se instrument, filtrera efter laboratorium
och se driftstatus samt utbildningsbehörighet.

User story: US-1.2.

![Instrumentöversikt](02-instrumentoversikt.png)

### 3.3 Instrumentdetaljer och bokning

Forskaren väljer instrument, datum och bokningstid.
Bokningen omfattas av kundens bokningsregler.

User story: US-1.3.

![Instrumentbokning](03-instrumentbokning.png)

### 3.4 Mina bokningar och notiser

Forskaren kan se egna bokningar, avboka framtida
bokningar och få information om berörda instrument.

User stories: US-1.4 och US-2.4.

![Mina bokningar](04-mina-bokningar.png)

### 3.5 Felanmälan

Forskaren kan rapportera fel på ett instrument
genom att ange en felbeskrivning.

User story: US-2.3.

![Felanmälan](05-felanmalan.png)

### 3.6 Labbchefens översikt och statistik

Labbchefen kan följa bokad tid, tillgänglig tid
och nyttjandegrad för instrument inom sina laboratorier.

User story: US-2.6.

![Statistik](06-statistik.png)

### 3.7 Utbildningsbehörigheter

Labbchefen kan registrera och återkalla forskarnas
utbildningsbehörigheter för enskilda instrument.

User stories: US-2.1 och US-2.2.

![Utbildningsbehörigheter](07-utbildningsbehorigheter.png)

### 3.8 Godkännanden och felhantering

Labbchefen kan godkänna eller avslå bokningar,
hantera felanmälningar och återställa instrumentens
driftstatus.

User stories: US-1.5 och US-2.5.

![Godkännanden och felhantering](08-godkannanden.png)

### 3.9 Administration

Administratören kan hantera laboratorier,
instrument, användare och användarroller.

User stories: US-3.1, US-3.2 och US-3.3.

![Administration](09-administration.png)

## 4. Planerade användarflöden

### Forskare

Inloggning → Instrumentöversikt → Instrumentdetaljer
→ Bokning → Mina bokningar.

Forskaren kan även navigera till felanmälan.

### Labbchef

Inloggning → Översikt och statistik
→ Utbildningsbehörigheter
→ Godkännanden och felhantering.

### Administratör

Inloggning → Administration
→ Hantera laboratorier, instrument och användare.

## 5. Designbeslut

- Samtliga tre roller har anpassad navigering.
- Instrumentens driftstatus visas tydligt.
- Utbildningsbehörigheter visas för respektive instrument.
- Bokningar och notiser samlas på en gemensam sida.
- Labbchefen har separata vyer för statistik,
  utbildningsbehörigheter och felhantering.
- Administrativa funktioner samlas i en administrationsvy.
- Endast fiktiva användare och testuppgifter används.
- Företagets riktiga logotyp används inte.

## 6. Verktyg

- Figma – design, wireframes och klickbar prototyp.
- Figma AI – stöd vid framtagning av designen.
- GitHub – dokumentation och versionshantering.

## 7. Relaterade dokument

- [Företaget](../01-foretaget.md)
- [Kundfrågor](../02-kundfragor.md)
- [Use cases](../03-use-cases.md)
- [User stories](../04-user-stories.md)
## 8. Kompletterande handritade skisser

Skisserna visar systemets övergripande layout
för forskare, labbchef och administratör.

![Handritade skisser](skisser.png)
