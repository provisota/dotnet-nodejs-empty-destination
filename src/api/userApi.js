import axios from 'axios';

/**
 * Creates a new user using the provided name and email.
 * Sends a POST request to `/api/user` and returns the response data.
 *
 * @param {string} name - The name of the user to create.
 * @param {string} email - The email of the user to create.
 * @returns {Promise<object>} - A promise that resolves to the response data.
 * @throws {Error} - Throws an error if the request fails.
 */
export async function createUser(name, email) {
  try {
    const response = await axios.post('/api/user', { name, email });
    return response.data;
  } catch (error) {
    console.error('Error creating user:', error);
    throw error.response?.data || new Error('An unexpected error occurred while creating the user.');
  }
}
