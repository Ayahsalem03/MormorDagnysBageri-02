# Mormor Dagnys Bageri

Jag har skapat en applikation där man kan lägga till,
visa och ta bort leverantörer samt lägga till råvaror
och ändra deras pris och leverantör.

Jag har använt C#, Avalonia, Entity Framework Core och PostgreSQL.

## Starta projektet

Öppna terminalen och gå in i Client-mappen.

```bash
cd Client
```

Jag har använt User Secrets för databasanslutningen.
Byt ut DITT_LOSENORD mot ditt eget PostgreSQL-lösenord.

```bash
dotnet user-secrets set "ConnectionStrings:pgsql" "Host=localhost;Port=5432;Database=mormordagnysbageridb;Username=postgres;Password=DITT_LOSENORD"
```

Kör sedan följande kommandon.

```bash
dotnet ef database update
dotnet run
```

## Skapad av
Ayah Salem