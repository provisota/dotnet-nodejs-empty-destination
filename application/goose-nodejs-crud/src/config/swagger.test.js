const swaggerDocs = require('./swagger').swaggerDocs || require('./swagger');
const swaggerUi = require('swagger-ui-express');

describe('swaggerDocs', () => {
  it('mounts swagger UI and openapi route', () => {
    const app = { use: jest.fn(), get: jest.fn() };
    swaggerDocs(app, 3000);
    expect(app.use).toHaveBeenCalled();
    expect(app.get).toHaveBeenCalled();
  });
});
