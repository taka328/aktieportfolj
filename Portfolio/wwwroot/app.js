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
