module.exports = {
  testEnvironment: "jsdom",
  setupFiles: ["./jest.setup.js"],
  testPathIgnorePatterns: ["/node_modules/", "/e2e/"],
};
