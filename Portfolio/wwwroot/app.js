const dollarFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

export function formatMoney(amount) {
  return dollarFormatter.format(amount);
}

export function calculateProfit(quantity, buyPrice, currentPrice) {
  return (currentPrice - buyPrice) * quantity;
}

export function prepareSymbol(symbol) {
  return symbol.trim().toUpperCase();
}

export function createTradeBody(symbol, quantity, isBuy) {
  return JSON.stringify({
    symbol: symbol,
    quantity: Number(quantity),
    isBuy: isBuy,
  });
}

export function formatTradeType(isBuy) {
  return isBuy ? "Köp" : "Sälj";
}

export function formatTime(dateTime) {
  return new Date(dateTime).toLocaleString("sv-SE");
}

function createRow(values) {
  const row = document.createElement("tr");

  values.forEach((value) => {
    const cell = document.createElement("td");
    cell.textContent = value;
    row.append(cell);
  });

  return row;
}

export function renderPortfolio(portfolio) {
  document.querySelector("#cash").textContent = formatMoney(portfolio.cash);
  document.querySelector("#total-value").textContent = formatMoney(
    portfolio.totalValue,
  );
  document.querySelector("#total-profit").textContent = formatMoney(
    portfolio.totalProfit,
  );

  const rowContainer = document.querySelector("#holdings");
  rowContainer.replaceChildren();

  portfolio.holdings.forEach((holding) => {
    rowContainer.append(
      createRow([
        holding.symbol,
        holding.quantity,
        formatMoney(holding.averagePrice),
        formatMoney(holding.currentPrice),
        formatMoney(holding.value),
        formatMoney(holding.profit),
      ]),
    );
  });
}

export function renderWatchlist(items) {
  const rowContainer = document.querySelector("#watchlist");
  rowContainer.replaceChildren();

  items.forEach((item) => {
    const row = createRow([item.symbol, formatMoney(item.price)]);
    const cell = document.createElement("td");
    const buyButton = document.createElement("button");

    buyButton.textContent = "Köp";
    buyButton.addEventListener("click", () => {
      document.querySelector("#symbol").value = item.symbol;
      document.querySelector("#quantity").focus();
    });

    cell.append(buyButton);
    row.append(cell);
    rowContainer.append(row);
  });
}

export function renderTrades(trades) {
  const rowContainer = document.querySelector("#trades");
  rowContainer.replaceChildren();

  trades.forEach((trade) => {
    rowContainer.append(
      createRow([
        formatTime(trade.tradedAt),
        trade.symbol,
        formatTradeType(trade.isBuy),
        trade.quantity,
        formatMoney(trade.price),
      ]),
    );
  });
}

export async function loadJson(url) {
  const response = await fetch(url);

  return response.json();
}

export async function loadPortfolio() {
  renderPortfolio(await loadJson("/api/portfolio"));
}

export async function loadWatchlist() {
  renderWatchlist(await loadJson("/api/watchlist"));
}

export async function loadTrades() {
  renderTrades(await loadJson("/api/trades"));
}

async function trade(symbol, quantity, isBuy) {
  const response = await fetch("/api/trades", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: createTradeBody(symbol, quantity, isBuy),
  });

  if (!response.ok) {
    const error = await response.json();
    document.querySelector("#message").textContent = error.error;
    return;
  }

  await loadPortfolio();
  await loadTrades();
}

async function handleTrade(isBuy) {
  const symbol = prepareSymbol(document.querySelector("#symbol").value);
  const quantity = Number(document.querySelector("#quantity").value);
  const message = document.querySelector("#message");

  message.textContent = "";

  if (!symbol || !Number.isInteger(quantity) || quantity < 1) {
    message.textContent = "Fyll i en aktie och ett antal som är minst 1.";
    return;
  }

  await trade(symbol, quantity, isBuy);
}

document
  .querySelector("#trade-form")
  .addEventListener("submit", async (event) => {
    event.preventDefault();
    await handleTrade(true);
  });

document.querySelector("#sell-button").addEventListener("click", async () => {
  await handleTrade(false);
});

loadPortfolio();
loadWatchlist();
loadTrades();
