# 05 – Design, wireframes och prototyp

## 1. Designens syfte

Syftet med designen är att visa hur bokningssystemet för laboratorier och instrument ska fungera innan utvecklingen påbörjas.

Designen utgår från kundens behov, kundfrågorna, use cases och user stories.

Systemet har tre användarroller:

- Forskare
- Labbchef
- Administratör

Gränssnittet är på svenska och har en enhetlig design med tydliga menyer, knappar och statusmarkeringar.

Endast forskare får skapa instrumentbokningar. Labbchefen ansvarar för godkännanden, utbildningsbehörigheter, driftstatus och statistik. Administratören ansvarar för systemets administrativa funktioner.

## 2. Klickbar prototyp

Prototypen är framtagen i Figma och visar de planerade användarflödena för samtliga tre roller.

[Öppna den klickbara prototypen i Figma](https://www.figma.com/proto/DxMLI0RTZGGgx5nqMOMzdP/Untitled?node-id=2-2&p=f&t=mPLiWuK26zJ5cXhm-0&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=2%3A2&show-proto-sidebar=1)

Prototypen visar systemets planerade funktioner. Den är inte kopplad till någon databas eller backend.

Bokningskalendern använder en fast demoperiod från den 16 december till den 30 december 2026 för att illustrera kundens regel om högst två veckors framförhållning.

I den färdiga applikationen ska bokningsperioden beräknas dynamiskt utifrån aktuell tidpunkt.

## 3. Wireframes

### 3.1 Inloggning

Användaren loggar in och får tillgång till funktioner utifrån sin användarroll.

User story: US-1.1.

![Inloggning](01-inloggning.png)

### 3.2 Instrumentöversikt

Forskaren kan se instrument, filtrera efter laboratorium och se driftstatus samt utbildningsbehörighet.

Det ska framgå tydligt vilka instrument forskaren får boka och vilka instrument som är ur drift.

User story: US-1.2.

![Instrumentöversikt](02-instrumentoversikt.png)

### 3.3 Instrumentdetaljer och bokning

Forskaren väljer instrument, datum och bokningstid. Bokningen omfattas av kundens bokningsregler.

Följande regler gäller:

- Endast forskare får skapa bokningar.
- Forskaren måste ha utbildningsbehörighet för instrumentet.
- Instrumentet måste vara i drift.
- Bokningar anges i hela timmar.
- En bokning får vara högst fyra timmar.
- Bokningar får göras högst 14 dagar framåt.
- Överlappande bokningar på samma instrument är inte tillåtna.
- Vissa instrument kräver labbchefens godkännande.
- Bokningsbara tider är måndag till fredag kl. 08.00–17.00 enligt det tekniska antagandet.

Prototypens demoperiod är den 16–30 december 2026. Datum utanför denna period visas inte som valbara.

User story: US-1.3.

![Instrumentbokning](03-instrumentbokning.png)

### 3.4 Mina bokningar och notiser

Forskaren kan se egna bokningar, avboka framtida bokningar och få information om berörda instrument.

När ett instrument sätts ur drift ska berörda framtida bokningar markeras och forskaren ska få en notis.

User stories: US-1.4 och US-2.4.

![Mina bokningar](04-mina-bokningar.png)

### 3.5 Felanmälan

Forskaren kan rapportera fel på ett instrument genom att ange en felbeskrivning.

När en felanmälan registreras ska instrumentet direkt sättas ur drift och nya bokningar blockeras.

User story: US-2.3.

![Felanmälan](05-felanmalan.png)

### 3.6 Labbchefens översikt och statistik

Labbchefen kan följa bokad tid, schemalagd kapacitet och nyttjandegrad för instrument inom sina tilldelade laboratorier.

Den schemalagda kapaciteten utgår från vardagar kl. 08.00–17.00, vilket motsvarar 45 timmar per instrument och normal vecka.

Nyttjandegraden beräknas genom att dividera bokade timmar med schemalagda timmar och multiplicera med 100.

Driftstopp dras inte av från den schemalagda kapaciteten i första versionen. Instrument som är ur drift är däremot spärrade för nya bokningar.

Prototypens statistik visar fiktiva exempelvärden och inte uppmätta resultat från den färdiga applikationen.

Labbchefen får inte skapa egna instrumentbokningar.

User story: US-2.6.

![Statistik](06-statistik.png)

### 3.7 Utbildningsbehörigheter

Labbchefen kan registrera och återkalla forskarnas utbildningsbehörigheter för enskilda instrument inom sina ansvariga laboratorier.

Systemet ska spara information om vem som genomförde ändringen och när.

User stories: US-2.1 och US-2.2.

![Utbildningsbehörigheter](07-utbildningsbehorigheter.png)

### 3.8 Godkännanden och felhantering

Labbchefen kan godkänna eller avslå bokningar, hantera felanmälningar och återställa instrumentens driftstatus inom sina ansvariga laboratorier.

Labbchefen hanterar forskarnas bokningsförfrågningar men får inte själv skapa instrumentbokningar.

User stories: US-1.5 och US-2.5.

![Godkännanden och felhantering](08-godkannanden.png)

### 3.9 Administration

Administratören kan enligt den planerade designen hantera laboratorier, instrument, användare och användarroller.

Dessa administrativa funktioner prioriteras som Should.

Grundläggande laboratorier, instrument, användarkonton, roller och laboratorietilldelningar kan tillhandahållas genom seed-data i första versionen.

Administratören får inte skapa instrumentbokningar.

User stories: US-3.1, US-3.2 och US-3.3.

![Administration](09-administration.png)

## 4. Planerade användarflöden

### Forskare

Inloggning → Instrumentöversikt → Instrumentdetaljer → Bokning → Mina bokningar.

Forskaren kan även navigera till felanmälan.

### Labbchef

Inloggning → Översikt och statistik → Utbildningsbehörigheter → Godkännanden och felhantering.

Labbchefen har ingen funktion för att skapa egna instrumentbokningar.

### Administratör

Inloggning → Administration → Hantera laboratorier, instrument och användare.

Administrationsfunktionerna är planerade som Should. Rollbaserad åtkomstkontroll är däremot ett obligatoriskt krav i första versionen.

## 5. Designbeslut

- Samtliga tre roller har anpassad navigering.
- Endast forskare får skapa instrumentbokningar.
- Labbchefer och administratörer får inte skapa bokningar.
- Instrumentens driftstatus visas tydligt.
- Utbildningsbehörigheter visas för respektive instrument.
- Bokningar och notiser samlas på en gemensam sida.
- Bokningskalendern begränsas till högst 14 dagar framåt.
- Bokningsbara tider är vardagar kl. 08.00–17.00.
- Labbchefen har separata vyer för statistik, utbildningsbehörigheter och felhantering.
- Nyttjandegraden beräknas utifrån schemalagd kapacitet på normalt 45 timmar per instrument och vecka.
- Administrativa funktioner samlas i en administrationsvy och prioriteras som Should.
- Behörigheter ska kontrolleras i backend och inte enbart genom att dölja funktioner i gränssnittet.
- Endast fiktiva användare och testuppgifter används.
- Företagets riktiga logotyp används inte.

## 6. Verktyg

- Figma – design, wireframes och klickbar prototyp.
- Figma AI – stöd vid framtagning och uppdatering av designen.
- GitHub – dokumentation och versionshantering.

## 7. Relaterade dokument

- [Företaget](../01-foretaget.md)
- [Kundfrågor](../02-kundfragor.md)
- [Use cases](../03-use-cases.md)
- [User stories](../04-user-stories.md)
- [Teknisk planering](../06-teknisk-plan.md)
- [AI-logg](../ai-logg.md)

## 8. Kompletterande handritade skisser

Skisserna visar systemets ursprungliga övergripande layout för forskare, labbchef och administratör.

Skisserna togs fram under den inledande designfasen. Efter lärarens återkoppling har bokningsbehörigheterna förtydligats.

Om en tidigare skiss visar en bokningsknapp för labbchefen gäller inte denna funktion i den uppdaterade lösningen. Endast forskare får skapa instrumentbokningar.

Den uppdaterade prototypen och behörighetsmatrisen i den tekniska planen visar vilka behörigheter som gäller vid utvecklingen av systemet.

![Handritade skisser](skisser.png)

## 9. Justeringar efter återkoppling på Del A

Efter lärarens återkoppling har följande ändringar genomförts i designplaneringen och prototypen:

- Bokningsfunktionen har begränsats till forskarrollen.
- Bokningskalendern har uppdaterats för att illustrera gränsen på 14 dagar.
- Bokningsbara tider har förtydligats till vardagar kl. 08.00–17.00.
- Labbchefens statistikvy har anpassats till den schemalagda kapaciteten på 45 timmar per instrument och vecka.
- Administrativa funktioner har omprioriterats till Should i dokumentationen.
- Skärmdumparna för instrumentbokning och statistik har uppdaterats.

Ändringarna syftar till att säkerställa att designen, user stories och den tekniska planeringen överensstämmer inför utvecklingen av Del B.
