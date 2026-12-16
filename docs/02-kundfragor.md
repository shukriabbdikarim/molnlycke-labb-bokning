# 02 – Kundfrågor och kundsvar

## Inledning

För att få en bättre förståelse för kundens behov ställde jag tio frågor via Learnpoint den 13 december 2026. Kunden besvarade frågorna den 14 december 2026.

Syftet med frågorna var att förtydliga systemets funktioner, användarnas behov, bokningsregler och projektets avgränsningar.

Jag har även tagit del av de gemensamma kundsvaren på Bavels frågor från den 3 december 2026, som kunden besvarade den 7 december 2026. Dessa svar kompletterar mina egna kundfrågor och ligger tillsammans till grund för systemets krav och planering.

## Mina kundfrågor

### KF-01 – Forskarnas arbetsplanering

**Fråga:** Hur brukar forskarna planera sitt arbete i laboratorierna under en vanlig arbetsdag?

**Kundens svar:** Forskarna planerar oftast veckan i förväg. De bokar instrument i hela timmar, högst 4 timmar per bokning och högst 2 veckor framåt.

**Påverkan på lösningen:** Systemet behöver en bokningsfunktion som visar lediga tider och kontrollerar att bokningarna följer kundens tidsregler.

### KF-02 – Koppling till forskningsprojekt

**Fråga:** Behöver forskarna kunna koppla sina bokningar till olika forskningsprojekt?

**Kundens svar:** Nej, inte i första versionen. En bokning hör till en forskare och ett instrument.

**Påverkan på lösningen:** Systemet behöver inte innehålla någon funktion för hantering av forskningsprojekt. Databasen behöver därför endast koppla varje bokning till en forskare och ett instrument.

### KF-03 – Kombination av instrument

**Fråga:** Finns det instrument som behöver användas tillsammans med annan utrustning?

**Kundens svar:** Det händer, men då gör forskaren två bokningar. Systemet behöver inte koppla ihop dem.

**Påverkan på lösningen:** Varje instrument bokas separat. Systemet behöver därför inte stödja gemensamma eller sammankopplade bokningar av flera instrument.

### KF-04 – Laboratoriernas kapacitet

**Fråga:** Behöver systemet visa vilka laboratorier som har ledig kapacitet?

**Kundens svar:** Man bokar instrument, inte labb. Det viktiga är att se när ett instrument är ledigt. Flera forskare kan vara i samma labb samtidigt.

**Påverkan på lösningen:** Bokningsfunktionen fokuserar på enskilda instrument och deras tillgänglighet. Varje instrument tillhör ett laboratorium, men själva laboratoriet behöver inte kunna bokas.

### KF-05 – Sparade sökningar

**Fråga:** Ska forskarna kunna spara sina vanligaste sökningar för att lättare hitta rätt utrustning?

**Kundens svar:** Nej, det behövs inte. Det räcker att kunna filtrera på labb och se om instrumentet är i drift.

**Påverkan på lösningen:** Systemet behöver en instrumentöversikt där forskarna kan filtrera efter laboratorium och se instrumentens driftstatus. Funktionen för att spara personliga sökningar ingår inte i den första versionen.

### KF-06 – Planerat underhåll

**Fråga:** Behöver ni kunna lägga in planerade underhållsdagar för laboratorierna?

**Kundens svar:** Inte som egen funktion i första versionen. Labbchefen kan sätta ett instrument "ur drift", och då går det inte att boka.

**Påverkan på lösningen:** Systemet behöver ingen separat funktion för planering av underhållsdagar. Istället ska labbchefen kunna ändra instrumentets driftstatus. Instrument som är ur drift ska inte kunna bokas.

### KF-07 – Byte av utrustning

**Fråga:** Hur vill ni hantera utrustning som byts ut mot en ny modell?

**Kundens svar:** Admin lägger in den nya modellen som ett nytt instrument och tar det gamla ur bruk. Historiken för det gamla finns kvar. Utbildningen gäller ett specifikt instrument, så forskarna behöver utbildning på det nya.

**Påverkan på lösningen:** Administratören behöver kunna registrera nya instrument och ta gamla instrument ur bruk utan att radera deras historik. Utbildningsbehörigheter ska vara kopplade till det specifika instrumentet och får inte automatiskt överföras till ett nytt instrument.

### KF-08 – Användningsstatistik

**Fråga:** Behöver ni kunna se vilka forskningsprojekt som använder mest laboratorieresurser?

**Kundens svar:** Nej. Labbchefen vill se bokad tid per instrument och vecka, jämfört med tillgänglig tid.

**Påverkan på lösningen:** Systemet behöver en statistikvy där labbchefen kan följa upp bokad tid och tillgänglig tid per instrument och vecka. Statistiken ska visa instrumentens nyttjandegrad och behöver inte vara kopplad till forskningsprojekt.

### KF-09 – Utskrift av sammanställningar

**Fråga:** Finns det behov av att kunna skriva ut en sammanställning över laboratoriernas planerade aktiviteter?

**Kundens svar:** Nej, ingen utskrift. Labbchefens översikt på skärmen räcker.

**Påverkan på lösningen:** Systemet behöver en digital översikt där labbchefen kan se relevant information om bokningar och instrument. Funktionen för utskrift av sammanställningar ingår inte i den första versionen.

### KF-10 – Nya medarbetare

**Fråga:** Hur vill ni att systemet ska hjälpa nya medarbetare att komma igång med laboratoriernas utrustning?

**Kundens svar:** Det viktigaste är att en ny forskare inte kan boka ett instrument förrän labbchefen har registrerat utbildningen. Det ska synas tydligt vilka instrument man får boka.

**Påverkan på lösningen:** Systemet behöver visa vilka instrument forskaren har utbildningsbehörighet för. Labbchefen ska kunna registrera utbildningar för specifika instrument. Bokningar utan giltig utbildningsbehörighet ska nekas både i användargränssnittet och i API:et.

---

## Kompletterande kundfrågor från Bavel

Följande frågor ställdes av Bavel via Learnpoint den 3 december 2026. Nemanja besvarade frågorna den 7 december 2026 i rollen som Nico, labbchef.

Frågorna och svaren nedan är sammanfattade från den gemensamma kunddialogen.

### BK-01 – Bokningsregler

**Fråga:** Vilka regler ska gälla vid bokning när det gäller överlappande bokningar, bokningens längd, framförhållning och godkännande?

**Kundens svar:** Bokning sker i hela timmar, högst fyra timmar per bokning och högst två veckor framåt. Överlappande bokningar på samma instrument är inte tillåtna. Vissa instrument kräver labbchefens godkännande.

**Påverkan på lösningen:** Bokningsfunktionen behöver kontrollera bokningens längd, tidpunkt och eventuella överlappningar. Det behöver även finnas ett godkännandeflöde för instrument som kräver labbchefens godkännande.

### BK-02 – Utbildningskrav

**Fråga:** Gäller forskarens utbildning ett specifikt instrument eller en instrumenttyp?

**Kundens svar:** Utbildningen gäller ett specifikt instrument.

**Påverkan på lösningen:** Utbildningsbehörigheten kopplas till forskaren och det specifika instrumentet. En utbildning på ett instrument innebär inte automatiskt behörighet till andra instrument av samma typ.

### BK-03 – Hantering av utbildningsbehörigheter

**Fråga:** Vem ansvarar för att registrera och återkalla utbildningsbehörigheter och behöver det finnas historik?

**Kundens svar:** Labbchefen registrerar och återkallar utbildningar. Det ska framgå vem som utförde ändringen och när.

**Påverkan på lösningen:** Labbchefen behöver funktioner för att registrera och återkalla utbildningsbehörigheter. Systemet ska även spara information om vem som genomförde ändringen och vid vilken tidpunkt.

### BK-04 – Felanmälan och driftstatus

**Fråga:** Hur ska felanmälningar hanteras och när ska instrument spärras för nya bokningar?

**Kundens svar:** Alla forskare kan felanmäla. Felanmälan ska innehålla en beskrivning och instrumentet sätts direkt ur drift. Labbchefen tar instrumentet i drift igen när det är lagat.

**Påverkan på lösningen:** När en felanmälan registreras ändras instrumentets status automatiskt till ur drift. Nya bokningar blockeras och labbchefen ansvarar för att återställa instrumentets driftstatus.

### BK-05 – Befintliga bokningar vid fel

**Fråga:** Hur ska framtida bokningar hanteras när ett instrument blir obrukbart?

**Kundens svar:** Framtida bokningar markeras och berörda forskare får en notis i appen. Forskarna avbokar eller bokar om själva. Automatisk ombokning behövs inte.

**Påverkan på lösningen:** Systemet behöver identifiera och markera berörda framtida bokningar samt skapa notiser till forskarna. Automatisk avbokning och ombokning ingår inte i lösningen.

### BK-06 – Laboratorier, labbänkar och instrument

**Fråga:** Hur förhåller sig bokningen av laboratorier, labbänkar och instrument till varandra?

**Kundens svar:** Man bokar instrument och varje instrument står i ett laboratorium. Labbänkar bokas inte i första versionen. Flera forskare kan använda samma laboratorium samtidigt.

**Påverkan på lösningen:** Varje instrument kopplas till ett laboratorium i databasen. Bokningar och överlappningskontroller hanteras per instrument. Bokning av laboratorier och labbänkar ingår inte.

### BK-07 – Roller och behörigheter

**Fråga:** Vilken information och vilka funktioner ska forskare, labbchefer och administratörer ha tillgång till?

**Kundens svar:** Forskare bokar instrument, avbokar sina egna bokningar och felanmäler. Labbchefen hanterar sina laboratorier, utbildningar, godkännanden och statistik. Administratören hanterar laboratorier, instrument och användare.

**Påverkan på lösningen:** Systemet behöver rollbaserad behörighetskontroll. Forskare ska endast kunna hantera sina egna bokningar. Labbchefens administrativa åtkomst begränsas till de egna laboratorierna. Administratören ansvarar för systemets grundläggande administration.

### BK-08 – Avbokning och historik

**Fråga:** Vilka regler ska gälla vid avbokning eller ändring av en bokning och behöver historiken sparas?

**Kundens svar:** En bokning kan avbokas fram till starttiden. Avbokade bokningar ska sparas i historiken.

**Påverkan på lösningen:** Systemet behöver kontrollera bokningens starttid innan avbokning tillåts. Avbokade bokningar ska behållas i databasen med status avbokad istället för att raderas.

### BK-09 – Statistik och nyttjandegrad

**Fråga:** Vilken användningsstatistik behöver labbchefen och hur ska nyttjandegraden beräknas?

**Kundens svar:** Labbchefen vill se bokad tid per instrument och vecka jämfört med tillgänglig tid. Faktisk användning mäts inte i första versionen.

**Påverkan på lösningen:** Statistikvyn ska visa bokade timmar och nyttjandegrad per instrument och vecka. Beräkningen baseras på bokad tid, inte faktisk användning. Eftersom kunden inte har angett några öppettider behöver tillgänglig tid definieras som ett tekniskt antagande.

### BK-10 – Första versionens viktigaste funktioner

**Fråga:** Vilka funktioner måste fungera i första versionen för att ersätta dagens kalkylblad?

**Kundens svar:** Bokning med utbildningskrav, felanmälan som stoppar bokningar och labbchefens översikt är de viktigaste funktionerna. Systemet ska inte innehålla patienter eller hälsodata, endast laboratorier och utrustning.

**Påverkan på lösningen:** Dessa funktioner prioriteras som Must. Mindre kritiska administrativa funktioner kan prioriteras som Should. Grundläggande information om exempelvis laboratorier och användare kan finnas som seed-data i första versionen. Systemet ska inte hantera patientuppgifter eller hälsodata.

## Sammanfattning

Mina egna kundfrågor och svaren på Bavels frågor har tillsammans förtydligat systemets krav och avgränsningar.

De viktigaste funktionerna är att forskare kan boka instrument med rätt utbildningsbehörighet, att felanmälningar direkt stoppar nya bokningar och att labbchefen får en tydlig översikt över sina laboratorier.

Kundsvaren ligger till grund för use cases, user stories, acceptanskriterier, prototypen och den tekniska planeringen. De används även för att prioritera vilka funktioner som behöver finnas i den första versionen.

## Källor

- Learnpoint – Case: Mölnlycke Health Care. Bavels kundfrågor från den 3 december 2026, besvarade av Nemanja i rollen som Nico den 7 december 2026 kl. 08.10.
- Learnpoint – Case: Mölnlycke Health Care. Mina kundfrågor från den 13 december 2026, besvarade av kunden den 14 december 2026.
