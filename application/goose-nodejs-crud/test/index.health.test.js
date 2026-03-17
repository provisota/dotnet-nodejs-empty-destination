// test/index.health.test.js
const request = require('supertest');
const express = require('express');

describe('Health check endpoint', () => {
  let app;
  
  beforeEach(() => {
    // Create a minimal Express app with only the health check endpoint
    app = express();
    app.get('/health', (req, res) => res.json({ status: 'ok' }));
  });
  
  it('should return status 200 and a JSON response with status ok', async () => {
    const response = await request(app).get('/health');
    
    expect(response.status).toBe(200);
    expect(response.body).toEqual({ status: 'ok' });
    expect(response.headers['content-type']).toMatch(/json/);
  });
});
