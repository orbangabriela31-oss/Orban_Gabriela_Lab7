# Laborator 8 — My Shopping Lists

Soluția Laborator8.slnx conține aplicația .NET MAUI din Lab 7 în Mobile și serviciul ASP.NET Core în ShoppingListAPI. Datele sunt comune clienților conectați la același server. Listele vechi din SQLite nu sunt importate.

## Pornire pe Windows

1. Instalați Visual Studio cu .NET 10, componentele MAUI, ASP.NET și SQL Server Express LocalDB. Deschideți Laborator8.slnx și restaurați pachetele NuGet.
2. Setați ShoppingListAPI ca proiect de pornire. În Tools → NuGet Package Manager → Package Manager Console selectați ShoppingListAPI ca proiect implicit și rulați `Update-Database`. Migrarea InitialCreate este inclusă. Se creează baza ShoppingListAPI în (localdb)\MSSQLLocalDB.
3. Porniți ShoppingListAPI cu profilul **http** și Ctrl+F5. Lăsați consola deschisă. Verificați [listele](http://localhost:5123/api/shoplists) și [schema OpenAPI](http://localhost:5123/openapi/v1.json).
4. Setați OrbanGabrielaLab7 ca proiect de pornire și rulați Windows Machine sau emulatorul Android. În My Shopping Lists folosiți Add Shopping List pentru creare și selectați un rând pentru editare sau ștergere.

Adresele din Mobile/Data/Constants.cs folosesc portul 5123 și gazda localhost pe Windows sau 10.0.2.2 pe emulatorul Android. HTTP fără autentificare este destinat exclusiv laboratorului local.

## Verificări

- Executați în ordine cererile din ShoppingListAPI/ShoppingListAPI.http. ID-urile provin din răspunsurile POST. După a doua creare trageți în jos în aplicație pentru a vedea lista Weekend.
- Căutați „lapte”, apoi goliți câmpul. Reîmprospătarea păstrează filtrul.
- Încercați să creați sau să redenumiți o listă cu o descriere deja folosită. API-ul răspunde cu 409 și aplicația afișează mesajul. Puteți modifica bugetul fără a schimba descrierea.
- Aplicația cere un buget pozitiv cu maximum două zecimale. API-ul acceptă și exemplele fără buget din PDF. La editarea acestor liste în aplicație completați bugetul.
- Comparați datele din Windows și Android. Opriți API-ul și încercați reîmprospătarea sau salvarea pentru a verifica mesajul de eroare.
