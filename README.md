# Stockportfolio

köp och sälj aktier, demo trading via riktiga priser. Start på 100 000 dollar 
https://aktieportfolj.onrender.com

#För utvecklare lokal körning:
.NET 10 SDK och Node.js 22 eller senare.
git clone https://github.com/taka328/aktieportfolj.git
cd aktieportfolj
dotnet run --project Portfolio
Utan nycklar körs appen i demoläge: databasen i minnet och låtsaspriser. 

#För testing: 
backend: dotnet test Portfolio.slnx
frontend: npm ci och sedan npm test
E2E mot den driftsatta sidan: npx playwright install chromium och sedan npm run test:e2e

#två secrets:
Finnhub och postgres via Neon 

#Pipline körs med 10 kontroller, tester formatering och varningar 
Varje natt klockan 07:00 kör E2E-testerna mot den driftsatta sidan.

Teknik

Backend: ASP.NET Core (.NET 10) med EF Core och Postgres.
Frontend: HTML, CSS och JavaScript.
Tester: xUnit, Jest och Playwright.
Drift: Render med Docker och GitHub Actions.

