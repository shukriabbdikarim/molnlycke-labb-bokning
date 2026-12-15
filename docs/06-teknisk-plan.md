# 06 – Teknisk planering

## 1. Syfte

Den tekniska planeringen beskriver hur bokningssystemet
för laboratorier och instrument ska byggas.

Lösningen utgår från kundens behov, use cases,
user stories och den klickbara prototypen i Figma.

Systemet ska säkerställa att instrument endast bokas
av behöriga forskare, förhindra dubbelbokningar och
ge labbchefer bättre kontroll över utrustningens
driftstatus och nyttjandegrad.

## 2. Domänmodell och ER-diagram

![ER-diagram](er-diagram.png)

### 2.1 Beskrivning av entiteter

| Entitet | Beskrivning |
|---|---|
| User | Användare, konto och användarroll. |
| Laboratory | Registrerade laboratorier. |
| LabAssignment | Kopplar labbchefer till ansvariga laboratorier. |
| Instrument | Instrument, driftstatus och godkännandekrav. |
| Booking | Bokningar, tider, status och bokningshistorik. |
| Training | Utbildningsbehörighet för en forskare och ett instrument. |
| FaultReport | Felanmälningar och information om åtgärdade fel. |
| Notification | Notiser till forskare om berörda bokningar. |
| Availability | Instrumentens planerade bokningsbara tider. |

### 2.2 Relationer

- Ett laboratorium kan innehålla flera instrument.
- Ett instrument tillhör ett laboratorium.
- En forskare kan ha flera bokningar.
- Ett instrument kan ha flera bokningar vid olika tider.
- En forskare kan ha utbildningsbehörighet för flera instrument.
- Ett instrument kan ha flera utbildade forskare.
- En labbchef kan ansvara för flera laboratorier.
- Ett instrument kan ha flera felanmälningar.
- En bokning kan generera flera notiser.
- Ett instrument kan ha flera bokningsbara tidsintervall.

Historiska bokningar och utbildningsregistreringar
ska bevaras även när instrument tas ur bruk.

## 3. Arkitektur

Systemet byggs som en klient-server-lösning med
separat frontend, backend och databas.

![Arkitekturdiagram](arkitektur-diagram.png)

### 3.1 Frontend

Frontend utvecklas med React och TypeScript.

Frontend ansvarar för:

- Inloggningssida.
- Rollanpassad navigering.
- Visning och filtrering av instrument.
- Bokningsformulär.
- Bokningshistorik och notiser.
- Felanmälningar.
- Labbchefens funktioner.
- Administrativa funktioner.
- Laddningstillstånd och felmeddelanden.

Frontend kommunicerar med backend genom HTTP-anrop
och JSON.

### 3.2 Backend

Backend utvecklas med ASP.NET Core Web API
och .NET 10.

Backend delas upp i följande lager:

#### Domain

Innehåller:

- Domänentiteter.
- Bokningsstatus.
- Instrumentstatus.
- Användarroller.
- Grundläggande affärsregler.

#### Application

Innehåller:

- Användningsfall och affärslogik.
- DTO:er.
- Validering.
- Gränssnitt för dataåtkomst.
- Kontroll av bokningsregler och behörigheter.

#### Infrastructure

Innehåller:

- Entity Framework Core.
- DbContext.
- Databasmigreringar.
- Dataåtkomst.
- Hantering av autentisering och lösenord.
- Fiktiv testdata.

#### Web API

Innehåller:

- Controllers och API-endpoints.
- Autentisering.
- Auktorisering.
- HTTP-statuskoder.
- Central felhantering.

### 3.3 Databas

Databasen hanteras med Entity Framework Core.

SQLite används som ett enkelt alternativ för
lokal utveckling och testning.

Vid driftsättning används beständig datalagring
så att information inte försvinner vid omstart.

Databasen ska innehålla:

- Användare.
- Laboratorier.
- Instrument.
- Bokningar.
- Utbildningsbehörigheter.
- Felanmälningar.
- Notiser.
- Bokningsbara tider.

Databasen skapas och uppdateras genom migreringar.

Endast påhittad testdata används.

## 4. API-endpoints

Samtliga skyddade endpoints kräver autentisering.

### 4.1 Autentisering

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| POST | /api/auth/login | Logga in | Alla |
| GET | /api/auth/me | Hämta inloggad användare | Alla |

User story: US-1.1.

### 4.2 Instrument och laboratorier

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| GET | /api/laboratories | Visa laboratorier enligt behörighet | Alla |
| GET | /api/instruments | Visa och filtrera instrument | Alla |
| GET | /api/instruments/{id} | Visa instrumentinformation | Alla |
| GET | /api/instruments/{id}/availability | Visa lediga bokningstider | Forskare, Labbchef |

User stories: US-1.2 och US-1.3.

### 4.3 Bokningar

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| POST | /api/bookings | Skapa bokning | Forskare |
| GET | /api/bookings/my | Visa egna bokningar | Forskare |
| GET | /api/bookings/{id} | Visa en behörig bokning | Forskare, Labbchef |
| PATCH | /api/bookings/{id}/cancel | Avboka egen bokning | Forskare |
| GET | /api/bookings/pending | Visa väntande bokningar | Labbchef |
| PATCH | /api/bookings/{id}/approve | Godkänna bokning | Labbchef |
| PATCH | /api/bookings/{id}/reject | Avslå bokning | Labbchef |

User stories: US-1.3, US-1.4 och US-1.5.

### 4.4 Utbildningsbehörigheter

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| GET | /api/trainings | Visa utbildningsbehörigheter | Labbchef |
| GET | /api/trainings/my | Visa egna behörigheter | Forskare |
| POST | /api/trainings | Registrera utbildning | Labbchef |
| PATCH | /api/trainings/{id}/revoke | Återkalla utbildning | Labbchef |

User stories: US-2.1 och US-2.2.

### 4.5 Felanmälningar och driftstatus

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| POST | /api/fault-reports | Skapa felanmälan | Forskare |
| GET | /api/fault-reports | Visa felanmälningar inom egna laboratorier | Labbchef |
| PATCH | /api/fault-reports/{id}/resolve | Markera fel som åtgärdat | Labbchef |
| PATCH | /api/instruments/{id}/status | Ändra driftstatus | Labbchef |

User stories: US-2.3 och US-2.5.

### 4.6 Notiser

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| GET | /api/notifications/my | Visa egna notiser | Forskare |
| PATCH | /api/notifications/{id}/read | Markera egen notis som läst | Forskare |

User story: US-2.4.

### 4.7 Statistik

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| GET | /api/statistics/utilization | Visa nyttjandegrad per instrument och vecka | Labbchef |

Statistik kan filtreras efter laboratorium och vecka.

User story: US-2.6.

### 4.8 Administration

| Metod | Endpoint | Funktion | Roll |
|---|---|---|---|
| POST | /api/admin/laboratories | Skapa laboratorium | Administratör |
| PUT | /api/admin/laboratories/{id} | Uppdatera laboratorium | Administratör |
| POST | /api/admin/instruments | Registrera instrument | Administratör |
| PUT | /api/admin/instruments/{id} | Uppdatera instrument | Administratör |
| PATCH | /api/admin/instruments/{id}/retire | Ta instrument ur bruk | Administratör |
| GET | /api/admin/users | Visa användare | Administratör |
| POST | /api/admin/users | Skapa användare | Administratör |
| PUT | /api/admin/users/{id} | Uppdatera användare och roll | Administratör |
| PUT | /api/admin/users/{id}/laboratories | Tilldela laboratorier | Administratör |

User stories: US-3.1, US-3.2 och US-3.3.

## 5. Behörighetsmatris

| Funktion | Forskare | Labbchef | Administratör |
|---|---|---|---|
| Logga in | Ja | Ja | Ja |
| Visa laboratorier | Alla | Egna | Alla |
| Visa instrument | Alla aktiva | Egna laboratorier | Alla |
| Skapa bokning | Egna | Nej | Nej |
| Visa bokningar | Egna | Egna laboratorier | Nej |
| Avboka bokningar | Egna före starttid | Nej | Nej |
| Godkänna bokningar | Nej | Egna laboratorier | Nej |
| Avslå bokningar | Nej | Egna laboratorier | Nej |
| Visa utbildningsbehörigheter | Egna | Egna laboratorier | Nej |
| Registrera utbildning | Nej | Egna laboratorier | Nej |
| Återkalla utbildning | Nej | Egna laboratorier | Nej |
| Skapa felanmälan | Ja | Nej | Nej |
| Hantera felanmälningar | Nej | Egna laboratorier | Nej |
| Ändra driftstatus | Nej | Egna laboratorier | Nej |
| Visa notiser | Egna | Nej | Nej |
| Visa statistik | Nej | Egna laboratorier | Nej |
| Registrera laboratorier | Nej | Nej | Ja |
| Uppdatera laboratorier | Nej | Nej | Ja |
| Registrera instrument | Nej | Nej | Ja |
| Uppdatera instrument | Nej | Nej | Ja |
| Ta instrument ur bruk | Nej | Nej | Ja |
| Hantera användare | Nej | Nej | Ja |
| Tilldela användarroller | Nej | Nej | Ja |
| Tilldela laboratorier | Nej | Nej | Ja |

### 5.1 Dataavgränsning

Forskare får endast komma åt sina egna bokningar,
utbildningsbehörigheter och notiser.

Forskare får se aktiva instrument från samtliga
laboratorier och rapportera fel på dem.

Labbchefer får endast hantera bokningar, utbildningar,
felanmälningar, driftstatus och statistik inom de
laboratorier som de ansvarar för.

Administratörer får hantera laboratorier, instrument
och användarkonton. Administratörsrollen innebär inte
automatiskt tillgång till forskarnas bokningar eller
labbchefens verksamhetsfunktioner.

Alla behörighetskontroller utförs i backend.
Det räcker inte att dölja knappar i frontend.

## 6. Affärsregler

### 6.1 Bokningar

- Bokningar anges i hela timmar.
- En bokning får vara högst fyra timmar.
- Bokningar får göras högst två veckor i förväg.
- Bokningens starttid får inte ligga i det förflutna.
- Sluttiden måste vara efter starttiden.
- Bokningen måste ligga inom bokningsbar tid.
- Två aktiva bokningar får inte överlappa.
- Väntande bokningsförfrågningar reserverar tiden.
- Forskaren måste ha giltig utbildningsbehörighet.
- Instrumentet måste vara aktivt och i drift.
- Vissa instrument kräver labbchefens godkännande.
- Bokningar får avbokas innan starttiden.
- Avbokade bokningar behålls i historiken.

Dubbelbokningar förhindras genom kontroll i backend
och transaktionshantering i databasen.

### 6.2 Utbildningsbehörigheter

- Utbildningar registreras per forskare och instrument.
- Endast ansvarig labbchef får registrera utbildningar.
- Endast ansvarig labbchef får återkalla utbildningar.
- Systemet registrerar vem som gjorde ändringen och när.
- Återkallad utbildning förhindrar nya bokningar.
- Utbildningar överförs inte automatiskt till nya instrument.

### 6.3 Felanmälningar

- Felanmälan måste innehålla en beskrivning.
- Instrumentet sätts direkt ur drift vid felanmälan.
- Nya bokningar blockeras.
- Framtida berörda bokningar markeras.
- Berörda forskare får en notis i systemet.
- Forskaren får själv avboka eller boka ett annat instrument.
- Ingen automatisk ombokning sker.
- Endast ansvarig labbchef får återställa driftstatus.

### 6.4 Administration

- Varje instrument tillhör ett laboratorium.
- Nya instrument får en unik identitet.
- Instrument som tas ur bruk behålls i databasen.
- Historiska bokningar ska inte raderas.
- Nya instrument kräver egna utbildningsbehörigheter.

## 7. Säkerhet och felhantering

### 7.1 Autentisering

Systemet använder JWT-baserad autentisering.

Lösenord sparas som säkra lösenordshashar och
aldrig i klartext.

Skyddade API-endpoints kräver en giltig token.

Användarens identitet och roll hämtas från den
autentiserade användaren, inte från uppgifter
som skickas av klienten.

### 7.2 Auktorisering

Backend kontrollerar:

- Användarens roll.
- Ägarskap av bokningar och notiser.
- Utbildningsbehörighet.
- Labbchefens ansvariga laboratorier.

### 7.3 HTTP-statuskoder

| Statuskod | Betydelse |
|---|---|
| 200 | Förfrågan lyckades. |
| 201 | Ny resurs skapades. |
| 204 | Ändring genomfördes utan svarsinnehåll. |
| 400 | Ogiltiga uppgifter eller valideringsfel. |
| 401 | Användaren är inte autentiserad. |
| 403 | Användaren saknar rätt roll eller utbildningsbehörighet. |
| 404 | Resursen finns inte eller ligger utanför användarens dataavgränsning. |
| 409 | Konflikt, exempelvis dubbelbokning. |
| 429 | För många inloggningsförsök. |
| 500 | Oväntat serverfel. |

Felmeddelanden ska vara tydliga och får inte avslöja
känslig information eller interna serverdetaljer.

### 7.4 Missbruksberättelser

| ID | Missbruk | Skydd |
|---|---|---|
| MB-01 | Boka instrument utan utbildning | Kontroll av utbildning och HTTP 403. |
| MB-02 | Läsa eller avboka någon annans bokning | Ägarskapskontroll och HTTP 404. |
| MB-03 | Utföra administrativa åtgärder utan behörighet | Rollkontroll och HTTP 403. |
| MB-04 | Labbchef försöker nå annat laboratorium | Dataavgränsning och HTTP 404. |

Oautentiserade anrop till skyddade endpoints
ska nekas med HTTP 401.

### 7.5 Ytterligare säkerhetsåtgärder

- HTTPS vid driftsättning.
- Validering av inkommande DTO:er.
- Inga hemligheter eller produktionslösenord i GitHub.
- Miljövariabler för känsliga inställningar.
- Begränsning av upprepade inloggningsförsök.
- Endast fiktiva användare och testdata.

## 8. Teststrategi

Systemet ska testas utifrån acceptanskriterierna
i user stories och missbruksberättelser.

### 8.1 Enhetstester

Minst tio enhetstester planeras.

| ID | Test |
|---|---|
| UT-01 | Giltig bokning accepteras. |
| UT-02 | Bokning över fyra timmar nekas. |
| UT-03 | Bokning mer än två veckor framåt nekas. |
| UT-04 | Bokning som inte anges i hela timmar nekas. |
| UT-05 | Överlappande bokning nekas. |
| UT-06 | Bokning utan utbildning nekas. |
| UT-07 | Bokning av instrument ur drift nekas. |
| UT-08 | Avbokning före starttid accepteras. |
| UT-09 | Avbokning efter uppnådd starttid nekas. |
| UT-10 | Nyttjandegrad beräknas korrekt. |
| UT-11 | Bokning som kräver godkännande får väntande status. |
| UT-12 | Tillgänglig tid på noll hanteras korrekt. |

### 8.2 Integrationstester

Integrationstester genomförs med WebApplicationFactory.

| ID | Test | Förväntat resultat |
|---|---|---|
| IT-01 | Skapa giltig bokning | HTTP 201 |
| IT-02 | Boka utan utbildning | HTTP 403 |
| IT-03 | Läsa annan forskares bokning | HTTP 404 |
| IT-04 | Forskare försöker registrera utbildning | HTTP 403 |
| IT-05 | Labbchef försöker nå annat laboratorium | HTTP 404 |
| IT-06 | Anropa skyddad endpoint utan token | HTTP 401 |
| IT-07 | Försöka dubbelboka instrument | HTTP 409 |
| IT-08 | Felanmäla instrument | Felanmälan sparas, instrument sätts ur drift och berörda notiser skapas. |

Testerna ska även kontrollera att nekade anrop
inte orsakar otillåtna ändringar i databasen.

## 9. CI/CD och driftsättning

GitHub Actions används för automatiserad
byggning och testning.

Vid varje pull request ska följande genomföras:

- Återställning av beroenden.
- Byggning av backend.
- Körning av enhetstester.
- Körning av integrationstester.
- Byggning av frontend.

Docker och Docker Compose planeras för att
kunna köra systemets delar tillsammans.

Systemet ska driftsättas på en publik adress.

Automatiserad driftsättning från GitHub Actions
planeras som en kompletterande del.

Ingen driftsättning eller testkörning redovisas
som genomförd innan den faktiskt har utförts.

## 10. Mätvärden

Två mätvärden används för att undersöka om
lösningen hjälper kunden.

### 10.1 Mätvärde 1 – Förhindrade ogiltiga bokningar

Syfte:

Att undersöka om systemet förhindrar bokningar
som bryter mot kundens bokningsregler.

Formel:

Antal korrekt nekade ogiltiga bokningsförsök /
Totalt antal genomförda ogiltiga bokningsförsök
x 100.

Målvärde: 100 procent.

Mätmetod:

Genomför kontrollerade bokningsförsök med
fiktiv testdata.

Exempel på försök:

- Bokning utan utbildning.
- Dubbelbokning.
- Bokning längre än fyra timmar.
- Bokning av instrument ur drift.
- Bokning mer än två veckor framåt.

Kontrollera att samtliga ogiltiga bokningar
nekas och inte sparas i databasen.

Resultatet dokumenteras i README efter
genomförda tester i Del B.

### 10.2 Mätvärde 2 – Instrumentens nyttjandegrad

Syfte:

Att ge labbchefen information om hur stor del
av instrumentens tillgängliga kapacitet som bokas.

Formel:

Antal bokade timmar /
Antal tillgängliga timmar x 100.

Statistiken beräknas per instrument och vecka.

Endast bekräftade och godkända bokningar räknas
som bokad tid. Avbokade och avslagna bokningar
räknas inte.

Tillgänglig tid baseras på instrumentets planerade
bokningsbara kapacitet, med hänsyn till driftstatus.

Om den tillgängliga tiden är noll visas
nyttjandegraden som ej beräkningsbar.

Exempel:

Ett instrument har 40 tillgängliga timmar
och 30 bokade timmar under en vecka.

30 / 40 x 100 = 75 procent.

Detta är ett räkneexempel, inte ett uppmätt resultat.

Mätmetod:

Beräkna nyttjandegraden från sparad testdata
i den färdiga applikationens databas och jämför
resultatet med en manuell beräkning.

Resultatet dokumenteras i README under Del B.

Mätvärdet visar bokad tid, inte faktisk
användning av utrustningen.

## 11. Spårbarhet

| User story | Use case | Teknisk funktion |
|---|---|---|
| US-1.1 | Samtliga | Autentisering |
| US-1.2 | UC-01 | Instrument och filtrering |
| US-1.3 | UC-01 | Bokningslogik |
| US-1.4 | UC-01 | Egna bokningar och avbokning |
| US-1.5 | UC-01 | Godkännande och avslag |
| US-2.1 | UC-03 | Registrering av utbildning |
| US-2.2 | UC-03 | Återkallande av utbildning |
| US-2.3 | UC-02 | Felanmälan |
| US-2.4 | UC-02 | Notiser |
| US-2.5 | UC-02 | Driftstatus |
| US-2.6 | UC-05 | Statistik |
| US-3.1 | UC-04 | Laboratorieadministration |
| US-3.2 | UC-04 | Instrumentadministration |
| US-3.3 | UC-04 | Användaradministration |

Varje user story kopplas även till en issue
i GitHub Project och en vy i prototypen.

## 12. Relaterade dokument

- [Företaget](01-foretaget.md)
- [Kundfrågor](02-kundfragor.md)
- [Use cases](03-use-cases.md)
- [User stories](04-user-stories.md)
- [Design och prototyp](05-design/README.md)
