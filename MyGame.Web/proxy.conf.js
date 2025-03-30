const PROXY_CONFIG = [
  {
    context: [
      "/avatars",
      "/packages/assets",
    ],
    "target": "http://localhost:5038/",
    "secure": false
  },
];

module.exports = PROXY_CONFIG;