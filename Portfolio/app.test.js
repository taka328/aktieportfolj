const { formatMoney, calculateProfit } = require("./wwwroot/app.js");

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
