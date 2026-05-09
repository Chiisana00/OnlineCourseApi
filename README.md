# OnlineCourseApi

System zarządzania kursami online zbudowany w ASP.NET Core Web API.

## Technologie
- ASP.NET Core 10.0
- Entity Framework Core 10.0 (SQLite)
- Swashbuckle (Swagger)

## Struktura projektu
OnlineCourseApi/
├── Controllers/    → endpointy HTTP
├── Data/           → DbContext i migracje
├── DTOs/           → obiekty transferu danych
├── Interfaces/     → interfejsy serwisów
├── Middleware/     → obsługa błędów
├── Models/         → modele danych
├── Services/       → logika biznesowa
└── Wrappers/       → Response Wrapper
## Jak uruchomić

1. Sklonuj repozytorium
2. Wejdź w folder projektu
3. Uruchom migracje bazy danych:

dotnet ef database update

4. Uruchom aplikację:

dotnet run

5. Otwórz Swagger UI:

https://localhost:7298/swagger

## Domeny

### Course (Kurs)
- `Id` — unikalny identyfikator
- `Title` — tytuł kursu
- `Description` — opis kursu
- `Category` — kategoria
- `Price` — cena
- `MaxStudents` — maksymalna liczba studentów

### Student
- `Id` — unikalny identyfikator
- `FirstName` — imię
- `LastName` — nazwisko
- `Email` — adres email (unikalny)

## Reguły biznesowe
1. Cena kursu nie może być ujemna
2. Limit studentów musi być większy niż 0
3. Student nie może zapisać się dwa razy na ten sam kurs
4. Kurs nie może przekroczyć maksymalnej liczby uczestników
5. Nie można usunąć kursu z zapisanymi studentami
6. Nie można usunąć studenta zapisanego na kursy
7. Email studenta musi być unikalny

## Endpointy API (v1)

### Kursy
| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | /api/v1/Courses | Lista wszystkich kursów |
| GET | /api/v1/Courses/{id} | Kurs po ID |
| POST | /api/v1/Courses | Utwórz kurs |
| PUT | /api/v1/Courses/{id} | Aktualizuj kurs |
| DELETE | /api/v1/Courses/{id} | Usuń kurs |
| POST | /api/v1/Courses/{courseId}/enroll/{studentId} | Zapisz studenta na kurs |

### Studenci
| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | /api/v1/Students | Lista wszystkich studentów |
| GET | /api/v1/Students/{id} | Student po ID |
| POST | /api/v1/Students | Utwórz studenta |
| PUT | /api/v1/Students/{id} | Aktualizuj studenta |
| DELETE | /api/v1/Students/{id} | Usuń studenta |

## Response Wrapper
Wszystkie odpowiedzi API są opakowane w jednolity format:

{
  "success": true,
  "message": "Sukces",
  "data": { ... }
}