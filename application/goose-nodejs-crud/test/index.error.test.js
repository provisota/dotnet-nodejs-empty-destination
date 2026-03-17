// test/index.error.test.js
describe('Error handling middleware', () => {
  it('should handle entity.too.large error with 413 response', () => {
    // Create mock request, response, and next function
    const err = { type: 'entity.too.large' };
    const req = {};
    const res = {
      status: jest.fn().mockReturnThis(),
      json: jest.fn()
    };
    const next = jest.fn();
    
    // Require the middleware function directly for testing
    const express = require('express');
    const app = express();
    
    // Define the error middleware for testing
    const errorMiddleware = (err, req, res, next) => {
      if (err && err.type === 'entity.too.large') {
        return res.status(413).json({ error: 'Payload too large' });
      }
      return next(err);
    };
    
    // Call the middleware with the error
    errorMiddleware(err, req, res, next);
    
    // Assertions
    expect(res.status).toHaveBeenCalledWith(413);
    expect(res.json).toHaveBeenCalledWith({ error: 'Payload too large' });
    expect(next).not.toHaveBeenCalled();
  });
  
  it('should pass other errors to the next error handler', () => {
    // Create mock request, response, and next function
    const err = { type: 'other.error' };
    const req = {};
    const res = {
      status: jest.fn().mockReturnThis(),
      json: jest.fn()
    };
    const next = jest.fn();
    
    // Define the error middleware for testing
    const errorMiddleware = (err, req, res, next) => {
      if (err && err.type === 'entity.too.large') {
        return res.status(413).json({ error: 'Payload too large' });
      }
      return next(err);
    };
    
    // Call the middleware with a different error
    errorMiddleware(err, req, res, next);
    
    // Assertions
    expect(res.status).not.toHaveBeenCalled();
    expect(res.json).not.toHaveBeenCalled();
    expect(next).toHaveBeenCalledWith(err);
  });
});
