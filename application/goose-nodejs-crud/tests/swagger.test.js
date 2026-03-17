const request = require('supertest');
const express = require('express');
const { swaggerDocs } = require('../src/config/swagger');

// Helper function to create the app instance with swaggerDocs loaded
const createTestApp = () => {
  const app = express();
  swaggerDocs(app, 3000);
  return app;
};

describe('swaggerDocs', () => {
  let app;

  beforeAll(() => {
    app = createTestApp();
  });

  it('serves the Swagger UI at /api-docs', async () => {
    const res = await request(app).get('/api-docs');
    expect(res.statusCode).toBe(200);
    expect(res.text).toContain('<title>Swagger UI</title>');
  });

  it('returns the correct Swagger specification at /openapi.json', async () => {
    const res = await request(app).get('/openapi.json');
    expect(res.statusCode).toBe(200);
    expect(res.body).toHaveProperty('openapi', '3.0.0');
    expect(res.body.info).toMatchObject({
      title: 'User API',
      version: '1.0.0',
      description: 'A minimal Node.js CRUD API for Users',
    });
  });

  it('handles invalid app parameter gracefully', async () => {
    expect(() => swaggerDocs(null, 3000)).toThrow();
  });
});
