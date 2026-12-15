# 03 – Use cases

## 1. Use case-diagram

Diagrammet visar vilka funktioner respektive användarroll har tillgång till i bokningssystemet.

<img width="1228" height="2438" alt="mermaid-diagram-2026-12-15-200032" src="https://github.com/user-attachments/assets/2bab9742-2b4f-467b-ab1d-d8bc6fc55299" />


## 2. Use cases

### UC-01 – Boka instrument

**Aktör:** Forskare.

**Förvillkor:**
- Forskaren är inloggad.
- Instrumentet finns registrerat i systemet.

**Huvudflöde:**
1. Forskaren öppnar instrumentöversikten.
2. Forskaren väljer ett instrument.
3. Systemet visar instrumentets tillgängliga tider och utbildningskrav.
4. Forskaren väljer datum, starttid och sluttid.
5. Systemet kontrollerar bokningsregler, driftstatus och utbildningsbehörighet.
6. Forskaren bekräftar bokningen.
7. Systemet sparar bokningen och visar en bekräftelse.
8. Bokningen visas under forskarens egna bokningar.

**Alternativa flöden:**
- Om instrumentet kräver godkännande får bokningen status "Inväntar godkännande".
- Labbchefen granskar bokningen och godkänner eller avslår den.
- Forskaren kan avboka sin egen bokning fram till starttiden.
- En avbokad bokning sparas i bokningshistoriken.

**Felflöden:**
- Om forskaren saknar giltig utbildning nekas bokningen.
- Om instrumentet är ur drift eller taget ur bruk nekas bokningen.
- Om tiden överlappar en annan aktiv bokning nekas bokningen.
- Om bokningen överstiger fyra timmar nekas bokningen.
- Om bokningen ligger mer än två veckor framåt nekas bokningen.
- Om bokningen inte anges i hela timmar nekas bokningen.
- Om bokningstiden är ogiltig eller har passerat nekas bokningen.

### UC-02 – Felanmäla instrument

**Aktör:** Forskare.

**Sekundär aktör:** Labbchef.

**Förvillkor:**
- Forskaren är inloggad.
- Instrumentet finns registrerat i systemet.

**Huvudflöde:**
1. Forskaren öppnar instrumentöversikten.
2. Forskaren väljer det instrument som är trasigt.
3. Forskaren väljer att göra en felanmälan.
4. Forskaren skriver en beskrivning av felet.
5. Systemet sparar felanmälan.
6. Instrumentets status ändras direkt till "Ur drift".
7. Systemet förhindrar nya bokningar av instrumentet.
8. Framtida berörda bokningar markeras och forskarna får en notis i systemet.
9. Labbchefen hanterar felanmälan.
10. När instrumentet är reparerat ändrar labbchefen status till "I drift".

**Alternativa flöden:**
- En forskare med en berörd framtida bokning kan avboka eller boka om manuellt.
- Labbchefen kan även sätta ett instrument ur drift utan en föregående felanmälan.

**Felflöden:**
- Om felbeskrivningen saknas visas ett felmeddelande.
- Om instrumentet inte finns visas ett felmeddelande.
- Om en obehörig användare försöker återställa instrumentets driftstatus nekas åtgärden.
- Om en labbchef försöker hantera ett instrument utanför sina laboratorier nekas åtgärden.

### UC-03 – Hantera utbildningsbehörigheter

**Aktör:** Labbchef.

**Förvillkor:**
- Labbchefen är inloggad.
- Forskaren och instrumentet finns registrerade i systemet.
- Instrumentet tillhör ett laboratorium som labbchefen ansvarar för.

**Huvudflöde:**
1. Labbchefen öppnar sidan för utbildningsbehörigheter.
2. Labbchefen väljer en forskare.
3. Labbchefen väljer ett specifikt instrument.
4. Labbchefen registrerar att forskaren har genomfört utbildningen.
5. Systemet sparar utbildningsbehörigheten.
6. Systemet registrerar vem som gjorde ändringen och när.
7. Forskaren får möjlighet att boka instrumentet om övriga bokningskrav är uppfyllda.

**Alternativa flöden:**
- Labbchefen kan återkalla en tidigare registrerad utbildningsbehörighet.
- Systemet sparar information om vem som återkallade behörigheten och när.
- Forskaren kan inte skapa nya bokningar för instrumentet efter att behörigheten har återkallats.

**Felflöden:**
- Om forskaren eller instrumentet inte finns nekas registreringen.
- Om en aktiv utbildningsbehörighet redan finns för samma forskare och instrument förhindras en dubbelregistrering.
- Om en forskare försöker registrera sin egen utbildningsbehörighet nekas åtgärden.
- Om labbchefen försöker hantera utbildningsbehörigheter för instrument utanför sina laboratorier nekas åtgärden.

### UC-04 – Administrera laboratorier, instrument och användare

**Aktör:** Administratör.

**Förvillkor:**
- Administratören är inloggad.
- Användaren har administratörsbehörighet.

**Huvudflöde:**
1. Administratören öppnar administrationssidan.
2. Administratören väljer att hantera laboratorier, instrument eller användare.
3. Administratören väljer att lägga till ett nytt instrument.
4. Administratören anger instrumentets information och vilket laboratorium det tillhör.
5. Administratören anger om instrumentet kräver labbchefens godkännande vid bokning.
6. Systemet validerar informationen.
7. Systemet sparar instrumentet.
8. Instrumentet visas i instrumentöversikten.

**Alternativa flöden:**
- Administratören kan lägga till och uppdatera laboratorier och användare.
- Administratören kan uppdatera information om befintliga instrument.
- Administratören kan ta ett gammalt instrument ur bruk utan att radera historiken.
- När ett instrument ersätts registreras den nya modellen som ett nytt instrument.
- Tidigare utbildningsbehörigheter överförs inte automatiskt till det nya instrumentet.

**Felflöden:**
- Om obligatorisk information saknas nekas registreringen.
- Om det valda laboratoriet inte finns nekas registreringen.
- Om en obehörig användare försöker komma åt administrationsfunktionerna nekas åtkomst.

### UC-05 – Visa användningsstatistik

**Aktör:** Labbchef.

**Förvillkor:**
- Labbchefen är inloggad.
- Labbchefen ansvarar för minst ett laboratorium.

**Huvudflöde:**
1. Labbchefen öppnar statistikvyn.
2. Labbchefen väljer laboratorium och vecka.
3. Systemet hämtar instrumentens bokningsinformation.
4. Systemet beräknar bokad tid och tillgänglig tid.
5. Systemet beräknar instrumentens nyttjandegrad.
6. Resultatet visas per instrument i labbchefens översikt.

**Alternativa flöden:**
- Labbchefen kan välja en annan vecka eller ett annat laboratorium som denne ansvarar för.
- Om ett instrument inte har några bokningar visas noll bokade timmar.
- Om tillgänglig tid är noll visas nyttjandegraden som ej beräkningsbar.

**Felflöden:**
- Om en forskare försöker komma åt labbchefens statistik nekas åtkomst.
- Om labbchefen försöker se statistik för ett laboratorium som denne inte ansvarar för nekas åtkomst.
- Om statistiken inte kan hämtas visas ett felmeddelande.
