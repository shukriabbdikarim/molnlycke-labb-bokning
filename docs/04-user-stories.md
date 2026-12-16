# 04 – User stories och missbruksberättelser

## 1. Prioritering enligt MoSCoW

- Must: Funktioner som måste finnas i den första versionen.
- Should: Viktiga funktioner som bör finnas.
- Could: Funktioner som kan utvecklas om tiden räcker.
- Won't: Funktioner som inte ingår i denna version.

## 2. Epics

- EP-01 – Inloggning och instrumentbokning.
- EP-02 – Utbildningsbehörigheter, felhantering och statistik.
- EP-03 – Administration.

## 3. User stories

## EP-01 – Inloggning och instrumentbokning

### US-1.1 – Logga in

**Roll:** Alla  
**Priority:** Must  
**Size:** M  
**Use case:** UC-01, UC-02, UC-03, UC-04 och UC-05  
**Vy:** Inloggning

Som användare vill jag kunna logga in i systemet så att jag får tillgång till funktioner som tillhör min användarroll.

**Acceptanskriterier:**

- [ ] Givet att användaren har ett giltigt konto, när rätt inloggningsuppgifter anges, så loggas användaren in.
- [ ] Givet att användaren är inloggad, när startsidan öppnas, så visas funktioner utifrån användarens roll.
- [ ] Givet att felaktiga inloggningsuppgifter anges, när användaren försöker logga in, så nekas inloggningen.

### US-1.2 – Visa och filtrera instrument

**Roll:** Forskare  
**Priority:** Must  
**Size:** M  
**Use case:** UC-01  
**Vy:** Instrumentöversikt

Som forskare vill jag kunna se och filtrera instrument så att jag enkelt hittar utrustning som passar mitt arbete.

**Acceptanskriterier:**

- [ ] Givet att forskaren är inloggad, när instrumentöversikten öppnas, så visas registrerade aktiva instrument.
- [ ] Givet att forskaren väljer ett laboratorium, när filtret används, så visas instrument från det valda laboratoriet.
- [ ] Givet att ett instrument är ur drift, när instrumentet visas, så framgår dess driftstatus tydligt.
- [ ] Givet att forskaren saknar utbildning för ett instrument, när instrumentet visas, så framgår det att forskaren inte får boka instrumentet.

### US-1.3 – Boka instrument

**Roll:** Forskare  
**Priority:** Must  
**Size:** L  
**Use case:** UC-01  
**Vy:** Instrumentdetaljer och bokning

Som forskare vill jag kunna boka ett ledigt instrument som jag har utbildning för så att jag kan planera mitt arbete.

**Acceptanskriterier:**

- [ ] Givet att forskaren har utbildning och instrumentet är i drift, när en giltig ledig tid bokas, så sparas bokningen.
- [ ] Givet att bokningen överstiger fyra timmar, när forskaren försöker boka, så nekas bokningen.
- [ ] Givet att bokningen ligger mer än två veckor framåt, när forskaren försöker boka, så nekas bokningen.
- [ ] Givet att bokningen inte anges i hela timmar, när forskaren försöker boka, så nekas bokningen.
- [ ] Givet att tiden överlappar en annan aktiv bokning, när forskaren försöker boka, så nekas bokningen.
- [ ] Givet att forskaren saknar giltig utbildning, när en bokning försöker skapas, så nekas bokningen.
- [ ] Givet att instrumentet kräver godkännande, när en giltig bokning skapas, så får den status "Inväntar godkännande".
- [ ] Givet att användaren har rollen labbchef eller administratör, när användaren försöker skapa en instrumentbokning, så nekas åtgärden med HTTP 403.


### US-1.4 – Visa och avboka egna bokningar

**Roll:** Forskare  
**Priority:** Must  
**Size:** M  
**Use case:** UC-01  
**Vy:** Mina bokningar och notiser

Som forskare vill jag kunna se och avboka mina bokningar så att jag kan hantera förändringar i min arbetsplanering.

**Acceptanskriterier:**

- [ ] Givet att forskaren är inloggad, när sidan Mina bokningar öppnas, så visas endast forskarens egna bokningar.
- [ ] Givet att en egen bokning ännu inte har startat, när forskaren avbokar den, så ändras status till avbokad.
- [ ] Givet att bokningens starttid har passerat eller uppnåtts, när forskaren försöker avboka, så nekas åtgärden.
- [ ] Givet att en bokning avbokas, när bokningshistoriken visas, så finns bokningen kvar i historiken.

### US-1.5 – Godkänna eller avslå bokningar

**Roll:** Labbchef  
**Priority:** Must  
**Size:** M  
**Use case:** UC-01  
**Vy:** Godkännanden och felhantering

Som labbchef vill jag kunna godkänna eller avslå bokningsförfrågningar så att instrument som kräver godkännande används på rätt sätt.

**Acceptanskriterier:**

- [ ] Givet att en bokning inväntar godkännande i labbchefens laboratorium, när labbchefen godkänner den, så ändras status till godkänd om bokningskraven fortfarande är uppfyllda.
- [ ] Givet att labbchefen avslår en bokning, när beslutet sparas, så ändras status till avslagen.
- [ ] Givet att en bokning tillhör ett annat laboratorium, när labbchefen försöker fatta ett beslut, så nekas åtgärden.

## EP-02 – Utbildningsbehörigheter, felhantering och statistik

### US-2.1 – Registrera utbildningsbehörighet

**Roll:** Labbchef  
**Priority:** Must  
**Size:** M  
**Use case:** UC-03  
**Vy:** Utbildningsbehörigheter

Som labbchef vill jag kunna registrera forskarnas utbildningar så att endast utbildade forskare kan boka respektive instrument.

**Acceptanskriterier:**

- [ ] Givet att forskaren och instrumentet finns registrerade, när labbchefen registrerar en utbildning inom sitt laboratorium, så sparas utbildningsbehörigheten.
- [ ] Givet att utbildningen registreras, när informationen sparas, så registreras vem som gjorde ändringen och när.
- [ ] Givet att forskaren har utbildning för ett instrument, när ett annat instrument ska bokas, så överförs inte behörigheten automatiskt.

### US-2.2 – Återkalla utbildningsbehörighet

**Roll:** Labbchef  
**Priority:** Must  
**Size:** S  
**Use case:** UC-03  
**Vy:** Utbildningsbehörigheter

Som labbchef vill jag kunna återkalla en utbildningsbehörighet så att forskare utan giltig behörighet inte kan göra nya bokningar.

**Acceptanskriterier:**

- [ ] Givet att en forskare har en aktiv utbildningsbehörighet, när behörigheten återkallas av ansvarig labbchef, så blir den inaktiv.
- [ ] Givet att utbildningen har återkallats, när forskaren försöker skapa en ny bokning för instrumentet, så nekas bokningen.
- [ ] Givet att en utbildning återkallas, när ändringen sparas, så registreras vem som gjorde ändringen och när.

### US-2.3 – Felanmäla instrument

**Roll:** Forskare  
**Priority:** Must  
**Size:** M  
**Use case:** UC-02  
**Vy:** Felanmälan

Som forskare vill jag kunna felanmäla ett instrument så att andra forskare inte bokar trasig utrustning.

**Acceptanskriterier:**

- [ ] Givet att forskaren är inloggad, när en felanmälan med en beskrivning skickas, så sparas felanmälan.
- [ ] Givet att felanmälan sparas, när instrumentets status uppdateras, så sätts instrumentet direkt ur drift.
- [ ] Givet att ett instrument är ur drift, när en forskare försöker boka det, så nekas bokningen.
- [ ] Givet att felbeskrivningen saknas, när forskaren försöker skicka felanmälan, så nekas registreringen.

### US-2.4 – Ta emot notiser om berörda bokningar

**Roll:** Forskare  
**Priority:** Must  
**Size:** M  
**Use case:** UC-02  
**Vy:** Mina bokningar och notiser

Som forskare vill jag få en notis när ett bokat instrument blir obrukbart så att jag kan anpassa min planering.

**Acceptanskriterier:**

- [ ] Givet att ett instrument har framtida aktiva bokningar, när instrumentet sätts ur drift, så markeras berörda bokningar.
- [ ] Givet att forskarens bokning påverkas, när forskaren öppnar systemet, så visas en notis.
- [ ] Givet att forskaren får en notis, när bokningen hanteras, så kan forskaren själv avboka eller boka ett annat ledigt instrument.
- [ ] Givet att ett instrument blir obrukbart, när bokningarna påverkas, så sker ingen automatisk ombokning.

### US-2.5 – Hantera instrumentens driftstatus

**Roll:** Labbchef  
**Priority:** Must  
**Size:** M  
**Use case:** UC-02  
**Vy:** Godkännanden och felhantering

Som labbchef vill jag kunna hantera instrumentens driftstatus så att trasiga instrument inte används innan de har reparerats.

**Acceptanskriterier:**

- [ ] Givet att labbchefen ansvarar för instrumentets laboratorium, när instrumentet sätts ur drift, så stoppas nya bokningar.
- [ ] Givet att instrumentet har reparerats, när labbchefen återställer driftstatus, så blir instrumentet tillgängligt för giltiga bokningar.
- [ ] Givet att instrumentet tillhör ett annat laboratorium, när labbchefen försöker ändra driftstatus, så nekas åtgärden.

### US-2.6 – Visa nyttjandegrad

**Roll:** Labbchef  
**Priority:** Must  
**Size:** M  
**Use case:** UC-05  
**Vy:** Labbchefens översikt och statistik

Som labbchef vill jag kunna se instrumentens nyttjandegrad så att jag kan följa upp hur mycket utrustningen bokas.

**Acceptanskriterier:**

- [ ] Givet att labbchefen är inloggad, när ett laboratorium och en vecka väljs, så visas bokad och tillgänglig tid per instrument.
- [ ] Givet att ett instrument har tillgänglig tid, när nyttjandegraden beräknas, så visas bokad tid i förhållande till tillgänglig tid.
- [ ] Givet att tillgänglig tid är noll, när statistiken visas, så anges nyttjandegraden som ej beräkningsbar.
- [ ] Givet att labbchefen saknar ansvar för ett laboratorium, när statistik efterfrågas, så nekas åtkomst.

## EP-03 – Administration

### US-3.1 – Hantera laboratorier

**Roll:** Administratör  
**Priority:** Should  
**Size:** S  
**Use case:** UC-04  
**Vy:** Administration

Som administratör vill jag kunna hantera laboratorier så att systemet innehåller aktuell information om verksamhetens laboratorier.

**Acceptanskriterier:**

- [ ] Givet att administratören är inloggad, när ett laboratorium registreras med giltig information, så sparas laboratoriet.
- [ ] Givet att ett laboratorium finns registrerat, när administratören uppdaterar informationen, så sparas ändringarna.
- [ ] Givet att obligatorisk information saknas, när laboratoriet försöker sparas, så nekas registreringen.

### US-3.2 – Hantera instrument

**Roll:** Administratör  
**Priority:** Should  
**Size:** M  
**Use case:** UC-04  
**Vy:** Administration

Som administratör vill jag kunna registrera, uppdatera och ta instrument ur bruk så att utrustningsinformationen är aktuell.

**Acceptanskriterier:**

- [ ] Givet att ett laboratorium finns registrerat, när administratören lägger till ett instrument med giltig information, så sparas instrumentet.
- [ ] Givet att administratören registrerar ett instrument, när godkännandekrav anges, så sparas detta.
- [ ] Givet att ett gammalt instrument tas ur bruk, när ändringen sparas, så bevaras tidigare historik.
- [ ] Givet att ett nytt instrument ersätter ett gammalt, när det registreras, så får det en egen identitet och inga automatiskt överförda utbildningsbehörigheter.

### US-3.3 – Hantera användare

**Roll:** Administratör  
**Priority:** Should  
**Size:** M  
**Use case:** UC-04  
**Vy:** Administration

Som administratör vill jag kunna hantera användarkonton och roller så att användarna får rätt tillgång till systemet.

**Acceptanskriterier:**

- [ ] Givet att administratören är inloggad, när en användare registreras med giltig information, så skapas användarkontot.
- [ ] Givet att administratören tilldelar en giltig användarroll, när ändringen sparas, så får användaren den valda rollen.
- [ ] Givet att en användare är labbchef, när ansvariga laboratorier tilldelas, så begränsas labbchefens åtkomst till dessa laboratorier.

Användarkonton, roller och kopplingar till laboratorier kan tillhandahållas genom seed-data i första versionen. Administration av användarkonton via gränssnittet prioriteras som Should. Rollbaserad behörighetskontroll och begränsning av åtkomst är fortfarande obligatoriska krav (Must).


## 4. Övrig prioritering enligt MoSCoW

### Should

- US-3.1: Hantera laboratorier via administrationsgränssnittet.
- US-3.2: Hantera instrument via administrationsgränssnittet.
- US-3.3: Hantera användarkonton, roller och laboratorietilldelningar via administrationsgränssnittet.
- US-1.2: Möjlighet att även filtrera instrument efter driftstatus.

Laboratorier, instrument, användarkonton, roller och laboratorietilldelningar kan tillhandahållas genom seed-data i första versionen.
### Could

- US-2.6: Kompletterande grafisk presentation av nyttjandegraden.

### Won't

- Koppling till forskningsprojekt.
- Bokning av hela laboratorier eller labbänkar.
- Sparade sökningar.
- Automatisk ombokning.
- Utskrift av statistik.
- Mätning av faktisk användning.
- Hantering av patienter och hälsodata.

Prioriteringen utgår från kundens viktigaste behov: instrumentbokning med utbildningskrav, felanmälan som stoppar bokningar och labbchefens översikt.

Administrativa funktioner prioriteras som Should eftersom grundläggande information kan tillhandahållas genom seed-data.

Totalt prioriteras 11 user stories som Must och 3 som Should. Samtliga fyra missbruksberättelser prioriteras som Must.

## 5. Missbruksberättelser

### MB-01 – Boka instrument utan utbildning

**Priority:** Must  
**Use case:** UC-01  
**Label:** security

Som obehörig forskare försöker jag boka ett instrument som jag saknar utbildningsbehörighet för.

**Acceptanskriterier:**

- [ ] Givet att forskaren saknar giltig utbildning, när en bokningsförfrågan skickas direkt till API:et, så nekas den med HTTP 403.
- [ ] Givet att bokningsförfrågan nekas, när databasen kontrolleras, så har ingen ny bokning skapats.

### MB-02 – Komma åt en annan forskares bokning

**Priority:** Must  
**Use case:** UC-01  
**Label:** security

Som forskare försöker jag läsa eller avboka en annan forskares bokning genom att ändra bokningens ID i en API-förfrågan.

**Acceptanskriterier:**

- [ ] Givet att bokningen tillhör en annan forskare, när användaren försöker läsa bokningen, så nekas åtkomst med HTTP 404.
- [ ] Givet att bokningen tillhör en annan forskare, när användaren försöker avboka den, så nekas åtgärden med HTTP 404.
- [ ] Givet att åtkomsten nekas, när databasen kontrolleras, så är bokningen oförändrad.

### MB-03 – Utföra administrativa åtgärder utan behörighet

**Priority:** Must  
**Use case:** UC-03 och UC-04  
**Label:** security

Som forskare försöker jag registrera egna utbildningsbehörigheter eller utföra administrativa åtgärder genom direkta API-anrop.

**Acceptanskriterier:**

- [ ] Givet att användaren har rollen forskare, när användaren försöker registrera en utbildningsbehörighet, så nekas åtgärden med HTTP 403.
- [ ] Givet att användaren saknar administratörsbehörighet, när användaren försöker skapa ett instrument via administrationsfunktionerna, så nekas åtgärden med HTTP 403.
- [ ] Givet att användaren inte är inloggad, när en skyddad API-endpoint anropas, så nekas åtkomst med HTTP 401.

### MB-04 – Komma åt ett annat laboratorium

**Priority:** Must  
**Use case:** UC-02, UC-03 och UC-05  
**Label:** security

Som labbchef försöker jag komma åt information eller ändra utrustning i ett laboratorium som jag inte ansvarar för.

**Acceptanskriterier:**

- [ ] Givet att instrumentet tillhör ett annat laboratorium, när labbchefen försöker ändra driftstatus, så nekas åtgärden med HTTP 404.
- [ ] Givet att labbchefen saknar ansvar för laboratoriet, när utbildningsbehörigheter försöker ändras, så nekas åtgärden med HTTP 404.
- [ ] Givet att labbchefen saknar ansvar för laboratoriet, när statistik efterfrågas, så nekas åtkomst med HTTP 404.
