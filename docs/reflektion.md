# Reflektion – Del B

## Krav och genomförande

Projektet utgick från kundens behov och de user stories som togs fram i Del A. Must-kraven prioriterades före Should-kraven. Detta gjorde det möjligt att fokusera på bokning, behörigheter, utbildningar, driftstatus och statistik.

## Tekniska val

ASP.NET Core och React valdes för backend respektive frontend. Backend delades upp i olika lager för att skilja affärsregler från presentation och datalagring.

SQLite valdes eftersom det är en enkel databaslösning för projektets omfattning. Docker användes för att göra applikationen enklare att starta i olika miljöer.

## Testning och säkerhet

Automatiserade tester användes för att kontrollera affärsregler och API-funktioner. Behörighetskontroller testades även direkt mot den driftsatta applikationen med curl.

Resultaten visar att de testade obehöriga anropen nekades även när användaren försökte komma åt funktionerna direkt via API:t.

## Utmaningar och förbättringar

Driftsättningen krävde särskild hantering av miljövariabler, JWT-nycklar och beständig databaslagring.

Vid en fortsatt utveckling skulle användaradministration, laboratorieadministration, säkerhetskopiering och säkerheten i produktionsmiljön kunna förbättras.

De uppmätta verksamhetsmåtten visar att systemet kan beräkna nyttjandegrad och identifiera berörda bokningar vid driftstopp. Eftersom testinformationen är fiktiv kan resultaten inte användas för att fastställa verkliga verksamhetsförbättringar.

## Sammanfattning

Projektet resulterade i en fungerande och driftsatt demonstrationsapplikation där samtliga Must-krav implementerades.
