# Laborator 7 — My Shopping Lists

Aplicație .NET MAUI pentru liste de cumpărături, cu SQLite, căutare după descriere și buget pozitiv.

## Pornire

Este necesar .NET 10 SDK cu workload-ul MAUI și SDK-urile platformei țintă. Pe macOS pentru Mac Catalyst este necesar Xcode complet; pentru Android este necesar Android SDK și un emulator sau dispozitiv configurat. Pe Windows se poate folosi Visual Studio cu workload-ul .NET MAUI.

Deschideți proiectul `OrbanGabrielaLab7.csproj`, restaurați pachetele NuGet, selectați o platformă disponibilă și porniți aplicația. Din linia de comandă, după configurarea mediului, exemple:

```sh
dotnet restore
dotnet build -f net10.0-android
```

În tabul **My Shopping Lists**, adăugați o listă, introduceți descrierea și bugetul și apăsați Save. Selectați o listă pentru editare sau ștergere. Căutarea filtrează după descriere. Datele sunt păstrate local în SQLite.

## Verificări recomandate

Adăugați și editați liste, verificați persistența după repornire, căutarea, ștergerea, validarea descrierilor goale sau duplicate și a bugetelor nenumerice, zero și negative.

