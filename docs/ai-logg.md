# AI-logg – Mölnlycke Health Care

## Användning av AI

Under arbetet med Del A har jag använt ChatGPT och Figma AI som hjälpmedel vid planering, dokumentation och tekniska frågor.

## Kundfrågor

Jag tog fram mina tio kundfrågor med stöd av ChatGPT för formulering och struktur. Jag skickade frågorna till kunden och använde sedan kundens svar som grund för planeringen av systemet.

## Dokumentation

- **01 – Företaget:** ChatGPT gav textförslag till företagsbeskrivningen, personas och problemformuleringen.
- **02 – Kundfrågor:** Jag fick hjälp med att strukturera frågorna och formulera hur kundens svar påverkar systemet.
- **03 – Use cases:** Jag fick hjälp med textutkast, användarflöden och diagrammets struktur.
- **04 – User stories:** ChatGPT gav förslag på formuleringar, acceptanskriterier och missbruksberättelser utifrån kundens krav.
- **05 – Design:** Jag fick stöd med planeringen av vilka vyer och funktioner prototypen behövde innehålla.
- **06 – Teknisk plan:** Jag fick textförslag och vägledning kring databasmodell, arkitektur, API-endpoints och behörigheter.

## Figma AI

Jag använde Figma AI för att generera prototypens gränssnitt utifrån systemets krav och de tre användarrollerna. Jag testade därefter de klickbara användarflödena och tog skärmdumpar till dokumentationen.

## Viktigaste promptarna

Exempel på sammanfattade instruktioner som jag använde:

- Hjälp mig att strukturera dokumentationen enligt uppgiftsbeskrivningen.
- Hjälp mig formulera kundfrågor utifrån företagets behov.
- Ge förslag på use cases och acceptanskriterier utifrån kundens svar.
- Förklara hur databasmodellen och behörigheterna kan struktureras.
- Skapa en klickbar prototyp för ett bokningssystem med tre olika användarroller.
- Visa steg för steg hur jag arbetar med GitHub Project, issues och pull requests.

## Mitt eget arbete

Jag har själv arbetat praktiskt i GitHub med dokumentationen, issues, epics, branches, pull requests och projektvyer. Jag har även testat prototypen, kontrollerat bilder och länkar samt gått igenom kundens svar.

Jag arbetar vidare med att ändra prioriteringar, bokningsbehörigheter och tekniska antaganden utifrån lärarens återkoppling.

## Reflektion

AI har hjälpt mig att strukturera arbetet och förstå olika tekniska delar. Jag ansvarar för innehållet i min inlämning och för att kunna förklara de funktioner och tekniska beslut som projektet innehåller.

AI-användningen under Del B kommer att dokumenteras löpande.

## Justeringar efter lärarens återkoppling – 16 december 2026

Jag har arbetat vidare med dokumentationen och prototypen utifrån lärarens återkoppling.

ChatGPT användes som stöd vid uppdatering av kundfrågor, prioriteringar och teknisk planering.

Figma AI användes för att uppdatera bokningskalendern, bokningsbehörigheterna och statistikvyn. ChatGPT användes även för att korrigera texten i den ursprungliga handritade skissen genom bildredigering.

Jag har kontrollerat de uppdaterade vyerna i Figma, tagit nya skärmdumpar och uppdaterat dokumentationen, ärendena och prioriteringarna i GitHub.

## Del B - US-1.1 Inloggning (17 december 2026)

Jag använde ChatGPT för stegvis vägledning, kodförslag och felsökning av .NET-installationen, inloggningen, databasen, React och testerna.

Min utgångspunkt var att följa kundkraven och den tekniska planen från Del A.

Jag körde kommandona lokalt, kontrollerade byggresultaten och testade inloggningen för de tre rollerna i både API:et och webbläsaren. Jag kontrollerade också att obehöriga anrop och upprepade inloggningsförsök nekades.

Resultat: 7 godkända enhetstestfall, 7 godkända integrationstestfall och inga lintfel.

## Del B – US-1.3 Boka instrument

Under arbetet med instrumentbokningen använde jag AI som stöd för kodförslag, stegvis vägledning och testfall.

Jag körde och verifierade koden lokalt samt kontrollerade funktionaliteten mot acceptanskriterierna.

Resultat: 16 godkända enhetstestfall, 20 godkända integrationstestfall och inga lintfel.

## Del B – US-1.4 Visa och avboka egna bokningar

AI användes som stöd för kodförslag, felsökning och testfall.

Jag verifierade bokningshistoriken och avbokningsfunktionen i webbläsaren samt körde automatiska tester av bokningsregler och behörigheter.

Resultat: 39 godkända automatiska testfall och inga lintfel.

## Del B – US-1.5 Godkänna och avslå bokningar

AI användes som stöd för kodförslag, felsökning av databasfrågor och testfall.

Jag verifierade godkännande och avslag i webbläsaren samt körde automatiska tester av bokningskrav och laboratoriebehörigheter.

Resultat: 46 godkända automatiska testfall och inga lintfel.

## Del B – US-2.1 Tilldela utbildningsbehörighet

AI användes som stöd för kodförslag och testfall.

Jag verifierade registreringen i webbläsaren och kontrollerade att utbildningsbehörigheten endast gäller det valda instrumentet. Registrerande användare och tidpunkt sparas.

Resultat: 50 godkända automatiska testfall och inga lintfel.

## Del B – US-2.2 Återkalla utbildningsbehörighet

AI användes som stöd för kodförslag, felsökning och testfall.

Jag verifierade återkallning av utbildningsbehörighet och kontrollerade i webbläsaren att forskaren inte längre kunde boka instrumentet. Historik, ansvarig användare och tidpunkt behålls.

Resultat: 54 godkända automatiska testfall och inga lintfel.

## Del B – US-2.3 Felanmälan

AI användes som stöd för kodförslag, databasmodellering och testfall.

Jag verifierade felanmälan och automatisk ändring av driftstatus i webbläsaren. Jag kontrollerade även att berörda bokningar markerades utan att raderas eller automatiskt avbokas.

Resultat: 60 godkända automatiska testfall och inga lintfel.

## Del B – US-2.4 Notifikationer

AI användes som stöd för kodförslag och testfall.

Jag verifierade att notiser visas vid inloggning, att de går att markera som lästa och att forskaren kan navigera till sina berörda bokningar. Automatiska tester verifierade ägarskap och manuell hantering av bokningar.

Resultat: 64 godkända automatiska testfall och inga lintfel.

## Del B – US-2.5 Hantera instrumentens driftstatus

AI användes som stöd för kodförslag och testfall.

Jag verifierade labbchefens felhantering och återställning av instrument i webbläsaren samt kontrollerade att forskaren återfick bokningsbehörighet. Automatiska tester verifierade driftstopp och laboratoriebehörigheter.

Resultat: 69 godkända automatiska testfall och inga lintfel.

## Del B – US-2.6 Statistik

AI användes som stöd för kodförslag, beräkningar och testfall.

Jag verifierade statistikvyn med sparade bokningar i den lokala testdatabasen och jämförde nyttjandegraden med manuella beräkningar.

Resultat: 77 godkända automatiska testfall och inga lintfel.

## 2026-12-17 – US-3.2 Hantera instrument
- AI användes som stöd för kodförslag, administration av instrument och integrationstester.
- Registrering, redigering och urbruktagning verifierades manuellt i webbläsaren.
- Samtliga 81 automatiserade tester godkändes.
- Frontend byggdes utan fel eller lintvarningar.

## 2026-12-17 – US-3.2 Hantera instrument
- AI användes som stöd för kodförslag, administration av instrument och integrationstester.
- Registrering, redigering och urbruktagning verifierades manuellt i webbläsaren.
- Samtliga 81 automatiserade tester godkändes.
- Frontend byggdes utan fel eller lintvarningar.

## 2026-12-17 – Docker och containerisering
- AI användes som stöd för Dockerfile, Docker Compose och konfiguration.
- Frontend och backend byggdes tillsammans i en container.
- Inloggning och instrumentöversikt verifierades manuellt.
- Databasen verifierades genom att en bokning fanns kvar efter att containern återskapades.
- JWT-nyckeln lagras utanför versionshanteringen.

## 2026-12-17 – Slutleverans

AI-verktyg: ChatGPT.

AI användes för kodförslag, PowerShell-kommandon, konfigurering av Docker och Railway, förslag till CI/CD-konfiguration samt stöd med säkerhetsgranskning och dokumentation.

Jag genomförde kommandona i projektmiljön, konfigurerade Railway och GitHub samt kontrollerade resultaten genom automatiserade tester, API-anrop och applikationen i webbläsaren.

Hemliga nycklar hanterades separat från källkoden. Exponerade token behövde ersättas med nya.

Den automatiska driftsättningen via GitHub Actions konfigurerades inför slutleveransen och ska verifieras efter sammanslagning till main.
