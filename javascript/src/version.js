// Added in Module 2.B as a brownfield "safe first change" — deliberately mirrors the health route
// pattern in health.js (same register… shape, same style). No new libraries. Non-domain.
export function registerVersionRoutes(app) {
  app.get('/version', (_req, res) => {
    res.json({
      app: 'FleetLink',
      version: '0.2.0',
    });
  });
}
