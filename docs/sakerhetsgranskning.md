# Säkerhetsgranskning – Labbportalen

Datum: 2026-12-17

Säkerhetskontroller genomfördes med curl mot den driftsatta
applikationen på Railway med fiktiva demokonton.

| Test | Förväntat | Faktiskt resultat |
|---|---:|---:|
| Åtkomst utan JWT | 401 | 401 |
| MB-01: Bokning utan utbildning | 403 | 403 |
| MB-02: Läsa annan forskares bokning | 404 | 404 |
| MB-02: Avboka annan forskares bokning | 404 | 404 |
| MB-03: Forskare registrerar instrument | 403 | 403 |
| MB-03: Forskare registrerar utbildning | 403 | 403 |
| MB-04: Statistik för annat laboratorium | 404 | 404 |
| Läsa egen bokning | 200 | 200 |
| Statistik för eget laboratorium | 200 | 200 |

## Slutsats

Samtliga genomförda kontroller gav förväntade resultat.
Behörigheterna kontrolleras även i backend och kan därför
inte kringgås enbart genom att anropa API:t direkt.

Kontrollerna utgör en avgränsad säkerhetsgranskning,
inte ett fullständigt penetrationstest.

## Reproducerbara API-kontroller

Testmiljö: https://molnlycke-labb-bokning-production.up.railway.app

Inloggning sker via POST /api/auth/login med respektive demokonto.
JWT skickas i Authorization-headern som Bearer-token.

| Metod och endpoint | Testroll | HTTP-status |
|---|---|---:|
| GET /api/bookings/my | Ej inloggad | 401 |
| POST /api/bookings | Forskare utan utbildning | 403 |
| GET /api/bookings/1 | Annan forskare | 404 |
| PATCH /api/bookings/1/cancel | Annan forskare | 404 |
| POST /api/admin/instruments | Forskare | 403 |
| POST /api/trainings | Forskare | 403 |
| GET /api/statistics/utilization?laboratoryId=2&weekStart=2026-12-14 | Labbchef för labb 1 | 404 |
| GET /api/bookings/1 | Bokningens ägare | 200 |
| GET /api/statistics/utilization?laboratoryId=1&weekStart=2026-12-14 | Labbchef för labb 1 | 200 |

Boknings-ID och datum avser testdata vid granskningstillfället.

Hemliga JWT-nycklar och åtkomsttoken inkluderas inte i dokumentationen.
