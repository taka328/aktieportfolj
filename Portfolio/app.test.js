const {
  formatMoney,
  calculateProfit,
  prepareSymbol,
  createTradeBody,
  renderPortfolio,
  renderTrades,
  renderWatchlist,
  formatTradeType,
} = require("./wwwroot/app.js");

describe("formatMoney", () => {
  test("fixar belopp med dollartecken och två decimaler", () => {
    expect(formatMoney(1234.5)).toBe("$1,234.50");
  });

  test("fixar noll", () => {
    expect(formatMoney(0)).toBe("$0.00");
  });
});

describe("calculateProfit", () => {
  test("räknar ut vinst när priset går upp", () => {
    expect(calculateProfit(10, 100, 150)).toBe(500);
  });

  test("räknar ut förlust när priset går ner", () => {
    expect(calculateProfit(2, 200, 150)).toBe(-100);
  });
});

describe("prepareSymbol", () => {
  test("gör om till versaler", () => {
    expect(prepareSymbol("aapl")).toBe("AAPL");
  });

  test("tar bort mellanslag", () => {
    expect(prepareSymbol("  tsla ")).toBe("TSLA");
  });

  test("returnerar tomt för tom input", () => {
    expect(prepareSymbol("   ")).toBe("");
  });
});

describe("createTradeBody", () => {
  test("skapar JSON för ett köp", () => {
    expect(createTradeBody("AAPL", "2", true)).toBe(
      '{"symbol":"AAPL","quantity":2,"isBuy":true}',
    );
  });

  test("skapar JSON för en försäljning", () => {
    expect(createTradeBody("TSLA", 1, false)).toBe(
      '{"symbol":"TSLA","quantity":1,"isBuy":false}',
    );
  });
});

describe("renderPortfolio", () => {
  test("visar kontanter och totalt värde", () => {
    renderPortfolio({
      cash: 100000,
      totalValue: 100000,
      totalProfit: 0,
      holdings: [],
    });

    expect(document.querySelector("#cash").textContent).toBe("$100,000.00");
    expect(document.querySelector("#total-value").textContent).toBe(
      "$100,000.00",
    );
    expect(document.querySelector("#holdings").children.length).toBe(0);
  });

  test("visar varje innehav som en rad", () => {
    renderPortfolio({
      cash: 50000,
      totalValue: 100000,
      totalProfit: 0,
      holdings: [
        {
          symbol: "AAPL",
          quantity: 2,
          averagePrice: 100,
          currentPrice: 150,
          value: 300,
          profit: 100,
        },
      ],
    });

    const rows = document.querySelectorAll("#holdings tr");

    expect(rows.length).toBe(1);
    expect(rows[0].children[0].textContent).toBe("AAPL");
    expect(rows[0].children[5].textContent).toBe("$100.00");
  });

  describe("formatTradeType", () => {
    test("skriver Köp för ett köp", () => {
      expect(formatTradeType(true)).toBe("Köp");
    });

    test("skriver Sälj för en försäljning", () => {
      expect(formatTradeType(false)).toBe("Sälj");
    });
  });

  describe("renderTrades", () => {
    test("visar varje trade som en rad med typ och pris", () => {
      renderTrades([
        {
          symbol: "AAPL",
          isBuy: true,
          quantity: 2,
          price: 150,
          tradedAt: "2026-11-29T20:00:00Z",
        },
      ]);

      const rows = document.querySelectorAll("#trades tr");

      expect(rows.length).toBe(1);
      expect(rows[0].children[1].textContent).toBe("AAPL");
      expect(rows[0].children[2].textContent).toBe("Köp");
      expect(rows[0].children[4].textContent).toBe("$150.00");
    });

    test("blir tom när det inte finns några trades", () => {
      renderTrades([]);

      expect(document.querySelector("#trades").children.length).toBe(0);
    });
  });

  describe("renderWatchlist", () => {
    test("visar varje aktie med pris och en köpknapp", () => {
      renderWatchlist([{ symbol: "AAPL", price: 200 }]);

      const rows = document.querySelectorAll("#watchlist tr");

      expect(rows.length).toBe(1);
      expect(rows[0].children[0].textContent).toBe("AAPL");
      expect(rows[0].children[1].textContent).toBe("$200.00");
      expect(rows[0].querySelector("button").textContent).toBe("Köp");
    });
  });
});
