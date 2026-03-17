// test/controllers/userController.test.js
const userController = require('../../src/controllers/userController');
const userModel = require('../../src/models/userModel');

// Mock userModel methods
jest.mock('../../src/models/userModel');

describe('userController', () => {
  let req, res;
  
  beforeEach(() => {
    // Reset all mocks
    jest.clearAllMocks();
    
    // Create mock request and response objects
    req = {
      body: {},
      params: {}
    };
    
    res = {
      status: jest.fn().mockReturnThis(),
      json: jest.fn(),
      send: jest.fn()
    };
  });
  
  describe('createUser', () => {
    it('should return 201 with user data when user creation is successful', () => {
      // Setup request body
      req.body = {
        name: 'Test User',
        email: 'test@example.com'
      };
      
      // Setup mock response from userModel
      const mockUser = {
        id: '123',
        name: 'Test User',
        email: 'test@example.com',
        createdAt: new Date(),
        updatedAt: new Date()
      };
      userModel.createUser.mockReturnValue(mockUser);
      
      // Call the controller
      userController.createUser(req, res);
      
      // Assertions
      expect(userModel.createUser).toHaveBeenCalledWith(req.body);
      expect(res.status).toHaveBeenCalledWith(201);
      expect(res.json).toHaveBeenCalledWith(mockUser);
    });
    
    it('should return 400 with error when validation fails', () => {
      // Setup request body with invalid data
      req.body = {
        email: 'test@example.com'
        // missing name
      };
      
      // Setup mock response from userModel
      const mockError = { error: '"name" is required' };
      userModel.createUser.mockReturnValue(mockError);
      
      // Call the controller
      userController.createUser(req, res);
      
      // Assertions
      expect(userModel.createUser).toHaveBeenCalledWith(req.body);
      expect(res.status).toHaveBeenCalledWith(400);
      expect(res.json).toHaveBeenCalledWith({ error: mockError.error });
    });
  });
  
  describe('getAllUsers', () => {
    it('should return 200 with array of users', () => {
      // Setup mock response from userModel
      const mockUsers = [
        {
          id: '123',
          name: 'Test User',
          email: 'test@example.com',
          createdAt: new Date(),
          updatedAt: new Date()
        },
        {
          id: '456',
          name: 'Another User',
          email: 'another@example.com',
          createdAt: new Date(),
          updatedAt: new Date()
        }
      ];
      userModel.getAllUsers.mockReturnValue(mockUsers);
      
      // Call the controller
      userController.getAllUsers(req, res);
      
      // Assertions
      expect(userModel.getAllUsers).toHaveBeenCalled();
      expect(res.status).toHaveBeenCalledWith(200);
      expect(res.json).toHaveBeenCalledWith(mockUsers);
    });
    
    it('should return 200 with an empty array when no users exist', () => {
      // Setup mock response from userModel
      const mockUsers = [];
      userModel.getAllUsers.mockReturnValue(mockUsers);
      
      // Call the controller
      userController.getAllUsers(req, res);
      
      // Assertions
      expect(userModel.getAllUsers).toHaveBeenCalled();
      expect(res.status).toHaveBeenCalledWith(200);
      expect(res.json).toHaveBeenCalledWith(mockUsers);
    });
  });
  
  describe('getUserById', () => {
    it('should return 200 with user data when user is found', () => {
      // Setup request params
      req.params.id = '123';
      
      // Setup mock response from userModel
      const mockUser = {
        id: '123',
        name: 'Test User',
        email: 'test@example.com',
        createdAt: new Date(),
        updatedAt: new Date()
      };
      userModel.getUserById.mockReturnValue(mockUser);
      
      // Call the controller
      userController.getUserById(req, res);
      
      // Assertions
      expect(userModel.getUserById).toHaveBeenCalledWith(req.params.id);
      expect(res.status).toHaveBeenCalledWith(200);
      expect(res.json).toHaveBeenCalledWith(mockUser);
    });
    
    it('should return 404 when user is not found', () => {
      // Setup request params
      req.params.id = 'non-existent-id';
      
      // Setup mock response from userModel
      userModel.getUserById.mockReturnValue(undefined);
      
      // Call the controller
      userController.getUserById(req, res);
      
      // Assertions
      expect(userModel.getUserById).toHaveBeenCalledWith(req.params.id);
      expect(res.status).toHaveBeenCalledWith(404);
      expect(res.json).toHaveBeenCalledWith({ error: 'User not found' });
    });
  });
  
  describe('updateUser', () => {
    it('should return 200 with updated user when update is successful', () => {
      // Setup request params and body
      req.params.id = '123';
      req.body = {
        name: 'Updated User',
        email: 'updated@example.com'
      };
      
      // Setup mock response from userModel
      const mockUpdatedUser = {
        id: '123',
        name: 'Updated User',
        email: 'updated@example.com',
        createdAt: new Date(),
        updatedAt: new Date()
      };
      userModel.updateUser.mockReturnValue(mockUpdatedUser);
      
      // Call the controller
      userController.updateUser(req, res);
      
      // Assertions
      expect(userModel.updateUser).toHaveBeenCalledWith(req.params.id, req.body);
      expect(res.status).toHaveBeenCalledWith(200);
      expect(res.json).toHaveBeenCalledWith(mockUpdatedUser);
    });
    
    it('should return 404 when user is not found', () => {
      // Setup request params and body
      req.params.id = 'non-existent-id';
      req.body = {
        name: 'Updated User',
        email: 'updated@example.com'
      };
      
      // Setup mock response from userModel
      userModel.updateUser.mockReturnValue(null);
      
      // Call the controller
      userController.updateUser(req, res);
      
      // Assertions
      expect(userModel.updateUser).toHaveBeenCalledWith(req.params.id, req.body);
      expect(res.status).toHaveBeenCalledWith(404);
      expect(res.json).toHaveBeenCalledWith({ error: 'User not found' });
    });
    
    it('should return 400 when validation fails', () => {
      // Setup request params and body with invalid data
      req.params.id = '123';
      req.body = {
        name: 'Updated User',
        email: 'invalid-email'
      };
      
      // Setup mock response from userModel
      const mockError = { error: '"email" must be a valid email' };
      userModel.updateUser.mockReturnValue(mockError);
      
      // Call the controller
      userController.updateUser(req, res);
      
      // Assertions
      expect(userModel.updateUser).toHaveBeenCalledWith(req.params.id, req.body);
      expect(res.status).toHaveBeenCalledWith(400);
      expect(res.json).toHaveBeenCalledWith({ error: mockError.error });
    });
  });
  
  describe('deleteUser', () => {
    it('should return 204 when deletion is successful', () => {
      // Setup request params
      req.params.id = '123';
      
      // Setup mock response from userModel
      userModel.deleteUser.mockReturnValue(true);
      
      // Call the controller
      userController.deleteUser(req, res);
      
      // Assertions
      expect(userModel.deleteUser).toHaveBeenCalledWith(req.params.id);
      expect(res.status).toHaveBeenCalledWith(204);
      expect(res.send).toHaveBeenCalled();
    });
    
    it('should return 404 when user is not found', () => {
      // Setup request params
      req.params.id = 'non-existent-id';
      
      // Setup mock response from userModel
      userModel.deleteUser.mockReturnValue(false);
      
      // Call the controller
      userController.deleteUser(req, res);
      
      // Assertions
      expect(userModel.deleteUser).toHaveBeenCalledWith(req.params.id);
      expect(res.status).toHaveBeenCalledWith(404);
      expect(res.json).toHaveBeenCalledWith({ error: 'User not found' });
    });
  });
});
