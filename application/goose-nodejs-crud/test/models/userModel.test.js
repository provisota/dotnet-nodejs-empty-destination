// test/models/userModel.test.js
const userModelPath = '../../src/models/userModel';
let userModel;

// We need to mock UUID before requiring the module that uses it
jest.mock('uuid', () => ({
  v4: jest.fn(() => 'mock-uuid')
}));

describe('userModel', () => {
  // Reset the users array and mock Date before each test
  beforeEach(() => {
    // Reset modules to get a fresh state for each test
    jest.resetModules();
    // Import the model fresh in each test to reset the users array
    userModel = require(userModelPath);
    // Mock Date for consistent timestamp testing
    jest.useFakeTimers();
    const mockDate = new Date('2023-01-01T00:00:00Z');
    jest.setSystemTime(mockDate);
  });

  afterEach(() => {
    jest.useRealTimers();
  });
  
  describe('createUser', () => {
    it('should create a user with valid data', () => {
      const userData = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const newUser = userModel.createUser(userData);
      
      expect(newUser).toEqual({
        id: 'mock-uuid',
        name: 'John Doe',
        email: 'john@example.com',
        createdAt: expect.any(Date),
        updatedAt: expect.any(Date)
      });
      
      // Check if the timestamps are correct
      expect(newUser.createdAt).toEqual(new Date('2023-01-01T00:00:00Z'));
      expect(newUser.updatedAt).toEqual(new Date('2023-01-01T00:00:00Z'));
      
      // We don't need to verify UUID was called since we're mocking it
    });
    
    it('should return error if name is missing', () => {
      const userData = {
        email: 'john@example.com'
      };
      
      const result = userModel.createUser(userData);
      
      expect(result).toHaveProperty('error');
      expect(result.error).toContain('"name" is required');
    });
    
    it('should return error if email is missing', () => {
      const userData = {
        name: 'John Doe'
      };
      
      const result = userModel.createUser(userData);
      
      expect(result).toHaveProperty('error');
      expect(result.error).toContain('"email" is required');
    });
    
    it('should return error if email is invalid', () => {
      const userData = {
        name: 'John Doe',
        email: 'invalid-email'
      };
      
      const result = userModel.createUser(userData);
      
      expect(result).toHaveProperty('error');
      expect(result.error).toContain('"email" must be a valid email');
    });
  });
  
  describe('getAllUsers', () => {
    it('should return an empty array when no users exist', () => {
      // Since we reset the module before each test, users array should be empty
      const users = userModel.getAllUsers();
      expect(users).toEqual([]);
    });
    
    it('should return all users', () => {
      // Create some test users
      const userData1 = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const userData2 = {
        name: 'Jane Smith',
        email: 'jane@example.com'
      };
      
      userModel.createUser(userData1);
      userModel.createUser(userData2);
      
      const users = userModel.getAllUsers();
      
      expect(users).toHaveLength(2);
      expect(users[0].name).toBe('John Doe');
      expect(users[1].name).toBe('Jane Smith');
    });
  });
  
  describe('getUserById', () => {
    it('should return undefined when user does not exist', () => {
      const user = userModel.getUserById('non-existent-id');
      expect(user).toBeUndefined();
    });
    
    it('should return the user when found by ID', () => {
      // Create a test user
      const userData = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const newUser = userModel.createUser(userData);
      
      // Get the user by ID
      const foundUser = userModel.getUserById(newUser.id);
      
      expect(foundUser).toEqual(newUser);
    });
  });
  
  describe('updateUser', () => {
    it('should return null when user does not exist', () => {
      const result = userModel.updateUser('non-existent-id', { name: 'New Name' });
      expect(result).toBeNull();
    });
    
    it('should update user when valid data is provided', () => {
      // Create a test user
      const userData = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const newUser = userModel.createUser(userData);
      
      // Advance time to make sure updatedAt changes
      const updatedDate = new Date('2023-01-02T00:00:00Z');
      jest.setSystemTime(updatedDate);
      
      // Update the user
      const updatedUserData = {
        name: 'John Updated',
        email: 'john.updated@example.com'
      };
      
      const updatedUser = userModel.updateUser(newUser.id, updatedUserData);
      
      expect(updatedUser).toEqual({
        id: newUser.id,
        name: 'John Updated',
        email: 'john.updated@example.com',
        createdAt: newUser.createdAt,
        updatedAt: updatedDate
      });
      
      // Verify createdAt didn't change
      expect(updatedUser.createdAt).toEqual(newUser.createdAt);
    });
    
    it('should return error when validation fails', () => {
      // Create a test user
      const userData = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const newUser = userModel.createUser(userData);
      
      // Try to update with invalid email
      const updatedUserData = {
        name: 'John Updated',
        email: 'invalid-email'
      };
      
      const result = userModel.updateUser(newUser.id, updatedUserData);
      
      expect(result).toHaveProperty('error');
      expect(result.error).toContain('"email" must be a valid email');
    });
  });
  
  describe('deleteUser', () => {
    it('should return false when user does not exist', () => {
      const result = userModel.deleteUser('non-existent-id');
      expect(result).toBe(false);
    });
    
    it('should delete user and return true when successful', () => {
      // Create a test user
      const userData = {
        name: 'John Doe',
        email: 'john@example.com'
      };
      
      const newUser = userModel.createUser(userData);
      
      // Verify user exists
      expect(userModel.getUserById(newUser.id)).toBeTruthy();
      
      // Delete the user
      const result = userModel.deleteUser(newUser.id);
      
      expect(result).toBe(true);
      
      // Verify user no longer exists
      expect(userModel.getUserById(newUser.id)).toBeUndefined();
    });
  });
});
