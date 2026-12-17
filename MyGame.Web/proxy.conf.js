const PROXY_CONFIG = [
  {
    context: [
      "/avatars",
      "/package/assets",
      "/api",
      "/hubs"
    ],
    "target": "http://localhost:5038/",
    "secure": false,
    "ws": true
  },
];

module.exports = PROXY_CONFIG;
