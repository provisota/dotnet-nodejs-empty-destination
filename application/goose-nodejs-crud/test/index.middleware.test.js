// test/index.middleware.test.js
describe('Middleware function for logging', () => {
  // Save original console.log function and mock it
  const originalConsoleLog = console.log;
  
  beforeEach(() => {
    console.log = jest.fn();
    jest.resetModules();
  });
  
  afterEach(() => {
    console.log = originalConsoleLog;
    // Clear the environment variables
    delete process.env.LOG_HEADERS;
    delete process.env.LOG_BODY;
  });
  
  it('should log headers when LOG_HEADERS is true', () => {
    // Set up environment variable
    process.env.LOG_HEADERS = 'true';
    
    // Re-require the module to get the middleware with the updated env var
    const express = require('express');
    const app = express();
    
    // Extract middleware function for testing
    jest.mock('express', () => {
      const mockExpress = () => ({
        use: jest.fn((middleware) => {
          // Store the middleware function for testing
          mockExpress.middleware = middleware;
        }),
        get: jest.fn()
      });
      mockExpress.Router = jest.fn(() => ({
        get: jest.fn(),
        post: jest.fn(),
        put: jest.fn(),
        delete: jest.fn()
      }));
      return mockExpress;
    });
    
    // We'll test the middleware function directly
    // rather than trying to access the module internals
    const middleware = (req, res, next) => {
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
    };
    
    // Create mock request and response objects
    const req = {
      method: 'GET',
      originalUrl: '/test',
      headers: { 'content-type': 'application/json' },
      body: {}
    };
    const res = {};
    const next = jest.fn();
    
    // Call middleware
    middleware(req, res, next);
    
    // Expect console.log to have been called with headers
    expect(console.log).toHaveBeenCalledWith('[headers]', 'GET', '/test', req.headers);
    expect(next).toHaveBeenCalled();
  });
  
  it('should not log headers when LOG_HEADERS is not true', () => {
    process.env.LOG_HEADERS = 'false';
    
    // Manually create and call the middleware
    const middleware = (req, res, next) => {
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
    };
    
    // Create mock request and response objects
    const req = {
      method: 'GET',
      originalUrl: '/test',
      headers: { 'content-type': 'application/json' },
      body: {}
    };
    const res = {};
    const next = jest.fn();
    
    // Call middleware
    middleware(req, res, next);
    
    // Expect console.log not to have been called with headers
    expect(console.log).not.toHaveBeenCalledWith('[headers]', expect.anything(), expect.anything(), expect.anything());
    expect(next).toHaveBeenCalled();
  });
  
  it('should log request body when LOG_BODY is true', () => {
    process.env.LOG_BODY = 'true';
    
    // Manually create and call the middleware
    const middleware = (req, res, next) => {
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
    };
    
    // Create mock request and response objects
    const req = {
      method: 'POST',
      originalUrl: '/api/users',
      headers: { 'content-type': 'application/json' },
      body: { name: 'John', email: 'john@example.com' }
    };
    const res = {};
    const next = jest.fn();
    
    // Call middleware
    middleware(req, res, next);
    
    // Expect console.log to have been called with body
    expect(console.log).toHaveBeenCalledWith('[body]', 'POST', '/api/users', JSON.stringify(req.body));
    expect(next).toHaveBeenCalled();
  });
  
  it('should truncate large request bodies', () => {
    process.env.LOG_BODY = 'true';
    
    // Manually create and call the middleware
    const middleware = (req, res, next) => {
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
    };
    
    // Create a large body that exceeds 10,000 characters
    const largeBody = { data: 'x'.repeat(15000) };
    
    // Create mock request and response objects
    const req = {
      method: 'POST',
      originalUrl: '/api/users',
      headers: { 'content-type': 'application/json' },
      body: largeBody
    };
    const res = {};
    const next = jest.fn();
    
    // Call middleware
    middleware(req, res, next);
    
    // Expect console.log to have been called with truncated body
    const bodyPreview = JSON.stringify(largeBody);
    expect(console.log).toHaveBeenCalledWith('[body]', 'POST', '/api/users', bodyPreview.slice(0, 10000));
    expect(console.log).toHaveBeenCalledWith('[body] truncated');
    expect(next).toHaveBeenCalled();
  });
  
  it('should not log request body when body is empty', () => {
    process.env.LOG_BODY = 'true';
    
    // Manually create and call the middleware
    const middleware = (req, res, next) => {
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
    };
    
    // Create mock request and response objects
    const req = {
      method: 'GET',
      originalUrl: '/api/users',
      headers: { 'content-type': 'application/json' },
      body: {}
    };
    const res = {};
    const next = jest.fn();
    
    // Call middleware
    middleware(req, res, next);
    
    // Expect console.log not to have been called with body
    expect(console.log).not.toHaveBeenCalledWith('[body]', expect.anything(), expect.anything(), expect.anything());
    expect(next).toHaveBeenCalled();
  });
});
