// test/routes/userRoutes.test.js
const request = require('supertest');
const express = require('express');
const userRoutes = require('../../src/routes/userRoutes');
const userController = require('../../src/controllers/userController');

// Mock userController methods
jest.mock('../../src/controllers/userController');

describe('User Routes', () => {
  let app;
  
  beforeEach(() => {
    // Reset all mocks
    jest.clearAllMocks();
    
    // Create a new Express app for each test
    app = express();
    app.use(express.json());
    app.use('/api/users', userRoutes);
    
    // Setup mock implementations for controller methods
    userController.createUser.mockImplementation((req, res) => res.status(201).json({ id: 'mock-id' }));
    userController.getAllUsers.mockImplementation((req, res) => res.status(200).json([]));
    userController.getUserById.mockImplementation((req, res) => res.status(200).json({ id: req.params.id }));
    userController.updateUser.mockImplementation((req, res) => res.status(200).json({ id: req.params.id, ...req.body }));
    userController.deleteUser.mockImplementation((req, res) => res.status(204).send());
  });
  
  describe('POST /', () => {
    it('should route to userController.createUser', async () => {
      // Test data
      const userData = { name: 'Test User', email: 'test@example.com' };
      
      // Make request
      await request(app)
        .post('/api/users')
        .send(userData)
        .expect(201);
      
      // Verify controller method was called
      expect(userController.createUser).toHaveBeenCalled();
    });
  });
  
  describe('GET /', () => {
    it('should route to userController.getAllUsers', async () => {
      // Make request
      await request(app)
        .get('/api/users')
        .expect(200);
      
      // Verify controller method was called
      expect(userController.getAllUsers).toHaveBeenCalled();
    });
  });
  
  describe('GET /:id', () => {
    it('should route to userController.getUserById', async () => {
      // Make request
      await request(app)
        .get('/api/users/123')
        .expect(200);
      
      // Verify controller method was called with correct ID
      expect(userController.getUserById).toHaveBeenCalled();
      // Check that the controller received the ID parameter
      const receivedRequest = userController.getUserById.mock.calls[0][0];
      expect(receivedRequest.params.id).toBe('123');
    });
  });
  
  describe('PUT /:id', () => {
    it('should route to userController.updateUser', async () => {
      // Test data
      const userData = { name: 'Updated User', email: 'updated@example.com' };
      
      // Make request
      await request(app)
        .put('/api/users/123')
        .send(userData)
        .expect(200);
      
      // Verify controller method was called with correct ID and data
      expect(userController.updateUser).toHaveBeenCalled();
      // Check that the controller received the ID parameter and body
      const receivedRequest = userController.updateUser.mock.calls[0][0];
      expect(receivedRequest.params.id).toBe('123');
      expect(receivedRequest.body).toEqual(userData);
    });
  });
  
  describe('DELETE /:id', () => {
    it('should route to userController.deleteUser', async () => {
      // Make request
      await request(app)
        .delete('/api/users/123')
        .expect(204);
      
      // Verify controller method was called with correct ID
      expect(userController.deleteUser).toHaveBeenCalled();
      // Check that the controller received the ID parameter
      const receivedRequest = userController.deleteUser.mock.calls[0][0];
      expect(receivedRequest.params.id).toBe('123');
    });
  });
});
