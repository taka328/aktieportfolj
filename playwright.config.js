const { defineConfig } = require("@playwright/test");

module.exports = defineConfig({
  testDir: "./e2e",
  timeout: 180000,
  use: {
    baseURL: process.env.BASE_URL || "https://aktieportfolj.onrender.com",
    navigationTimeout: 120000,
  },
  expect: {
    timeout: 30000,
  },
});
