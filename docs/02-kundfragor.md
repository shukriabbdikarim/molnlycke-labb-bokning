# 02 – Kundfrågor och kundsvar

## Inledning

För att få en bättre förståelse för kundens behov ställde jag tio frågor via Learnpoint den 13 december 2026. Kunden besvarade frågorna den 14 december 2026.

Syftet med frågorna var att förtydliga systemets funktioner, användarnas behov, bokningsregler och projektets avgränsningar.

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
## Källa

Kunddialog via Learnpoint, Case: Mölnlycke Health Care, 7 och 14 december 2026.

Jag utgår även från kundens kompletterande svar i den gemensamma frågetråden gällande bokningsregler, utbildningsbehörigheter, felanmälningar, användarroller och statistik.
