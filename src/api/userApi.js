import axios from 'axios';

const apiClient = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

/**
 * Retrieve a user by ID.
 * @param {string} id - The ID of the user to retrieve.
 * @returns {Promise<Object>} - The user data or an error message.
 */
export async function getUserById(id) {
  try {
    const response = await apiClient.get(`/users/${id}`);
    return response.data;
  } catch (error) {
    handleApiError(error);
    throw new Error(error.response?.data.message || 'Error retrieving user data.');
  }
}

/**
 * Fetch the list of all users.
 * @returns {Promise<Array>} - A list of users.
 */
export async function fetchUsers() {
  try {
    const response = await apiClient.get('/users');
    return response.data;
  } catch (error) {
    handleApiError(error);
    throw new Error('Error fetching users.');
  }
}

/**
 * Create a new user.
 * @param {Object} userData - The data for the new user.
 * @returns {Promise<Object>} - The created user data or an error message.
 */
export async function createUser(userData) {
  try {
    const response = await apiClient.post('/users', userData);
    return response.data;
  } catch (error) {
    handleApiError(error);
    throw new Error(error.response?.data.message || 'Error creating user.');
  }
}

/**
 * Delete a user by ID.
 * @param {string} userId - The ID of the user to delete.
 * @returns {Promise<void>} - Resolves if deletion is successful, or throws an error.
 */
export async function deleteUser(userId) {
  try {
    await apiClient.delete(`/users/${userId}`);
  } catch (error) {
    handleApiError(error);
    throw new Error('Error deleting user.');
  }
}

/**
 * Handle API errors.
 * Logs errors and optionally handles specific cases.
 * @param {Object} error - The error object from axios.
 */
function handleApiError(error) {
  console.error('API Error:', error);
}
