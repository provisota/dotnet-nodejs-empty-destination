const userRoutes = require('./userRoutes');
const express = require('express');
const userController = require('../controllers/userController');

jest.mock('../controllers/userController');

describe('userRoutes', () => {
  test('route bindings', () => {
    const router = express.Router();
    userRoutes(router);
    // manually invoke handlers
    router.stack.forEach(layer=>{
      expect(layer.route).toBeDefined();
    });
  });
});
