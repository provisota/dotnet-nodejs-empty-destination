const express = require('express');
const request = require('supertest');
const bodyParser = require('body-parser');

const configureTestApp = () => {
  const app = express();

  app.use(bodyParser.json());

  app.use((req, res, next) => {
    const logHeaders = process.env.LOG_HEADERS === 'true';
    const logBody = process.env.LOG_BODY === 'true';

    if (logHeaders) {
      console.log('[headers]', req.method, req.originalUrl, req.headers);
    }

    if (logBody && req.body && Object.keys(req.body).length > 0) {
      const bodyPreview = JSON.stringify(req.body);
      const maxLen = 10_000;
      console.log('[body]', req.method, req.originalUrl, bodyPreview.slice(0, maxLen));
      if (bodyPreview.length > maxLen) {
        console.log('[body] truncated');
      }
    }

    return next();
  });

  app.get('/health', (req, res) => res.json({ status: 'ok' }));

  return app;
};

describe('Middleware and /health endpoint', () => {
  let app;

  beforeAll(() => {
    app = configureTestApp();
  });

  describe('Middleware Tests', () => {
    it('logs headers when LOG_HEADERS is true', async () => {
      process.env.LOG_HEADERS = 'true';
      console.log = jest.fn();

      await request(app)
        .post('/dummy')
        .send({});

      expect(console.log).toHaveBeenCalledWith(
        expect.stringContaining('[headers]')
      );

      process.env.LOG_HEADERS = 'false';
      console.log.mockRestore();
    });

    it('logs request body when LOG_BODY is true', async () => {
      process.env.LOG_BODY = 'true';
      console.log = jest.fn();

      await request(app)
        .post('/dummy')
        .send({ dummyKey: 'dummyValue' });

      expect(console.log).toHaveBeenCalledWith(
        expect.stringContaining('[body]')
      );

      process.env.LOG_BODY = 'false';
      console.log.mockRestore();
    });

    it('does not interrupt request flow, always calls next()', async () => {
      const res = await request(app).post('/dummy').send({});
      expect(res.statusCode).not.toBe(404); // Expect some middleware did not break flow
    });

    it('handles requests with no body gracefully', async () => {
      const res = await request(app).get('/no-body');
      expect(res.statusCode).not.toBe(500);
    });
  });

  describe('/health Endpoint Tests', () => {
    it('returns 200 status and correct payload on GET /health', async () => {
      const res = await request(app).get('/health');
      expect(res.statusCode).toBe(200);
      expect(res.body).toEqual({ status: 'ok' });
    });

    it('ignores unsupported methods for /health endpoint', async () => {
      const res = await request(app).post('/health');
      expect(res.statusCode).not.toBe(200);
    });
  });
});
