const emptyPortfolio = {
  cash: 100000,
  totalValue: 100000,
  totalProfit: 0,
  holdings: [],
};

const responses = {
  "/api/portfolio": emptyPortfolio,
  "/api/watchlist": [],
  "/api/trades": [],
};

document.body.innerHTML = `
  <main>
    <section class="summary">
      <p>Kontanter: <span id="cash"></span></p>
      <p>Totalt värde: <span id="total-value"></span></p>
      <p>Vinst: <span id="total-profit"></span></p>
    </section>
    <section>
      <table>
        <tbody id="watchlist"></tbody>
      </table>
    </section>
    <section>
      <form id="trade-form">
        <input id="symbol" />
        <input id="quantity" />
        <button id="sell-button" type="button"></button>
      </form>
      <p id="message"></p>
    </section>
    <section>
      <table>
        <tbody id="holdings"></tbody>
      </table>
    </section>
    <section>
      <table>
        <tbody id="trades"></tbody>
      </table>
    </section>
  </main>
`;

global.fetch = (url) =>
  Promise.resolve({ ok: true, json: () => Promise.resolve(responses[url]) });
