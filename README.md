# Aktieportfölj

En sida där man köper och säljer aktier med låtsaspengar men riktiga priser. Man börjar med 100 000 dollar.

Live sida: https://aktieportfolj.onrender.com

## Så använder man den

1. Välj en aktie i listan eller skriv in en egen, till exempel AAPL.
2. Skriv hur många du vill ha och tryck på Köp eller Sälj.
3. Under Mina innehav ser du vad du äger och om du går plus eller minus. Längst ner finns historiken.

## starta lokalt

Du behöver .NET 10 SDK, och Node.js 22 eller senare för testerna i JavaScript.

```
git clone https://github.com/taka328/aktieportfolj.git
cd aktieportfolj
dotnet run --project Portfolio
```

Gå sedan in på http://localhost:5011.

Det fungerar direkt utan nycklar. Då körs appen i demoläge med påhittade priser.

Vill du ha riktiga priser och spara i en databas behövs en nyckel från Finnhub och en Postgres-databas, jag använder Neon:

```
dotnet user-secrets set "Finnhub:ApiKey" "din nyckel" --project Portfolio
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "din connection string" --project Portfolio
```

## Tester

```
dotnet test Portfolio.slnx
npm ci
npm test
```

E2E-testerna körs mot den riktiga sidan:

```
npx playwright install chromium
npm run test:e2e
```

## hur jag arbetar

Varje ändring börjar med en issue, som får en egen branch och en pull request. Då körs tio kontroller som kollar tester, formatering och varningar. Alla måste vara gröna för att det ska gå att merga till main.

Efter en merge byggs servern och läggs ut på Render automatiskt. E2E-testerna körs varje morgon.

Nya versioner görs med en tagg, till exempel v1.1.0, och då skapas en release på GitHub.

## Byggt med

- Backend: ASP.NET Core, EF Core och Postgres
- Frontend: HTML, CSS och JavaScript
- Tester: xUnit, Jest och Playwright
- Drift: Docker, Render och GitHub Actions
