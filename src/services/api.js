import axios from 'axios';

const BASE_URL = '/api';

/**
 * Fetch user data from the backend API.
 *
 * @returns {Promise<Object[]>} Promise resolving to an array of user objects.
 */
export const getUsers = async () => {
  try {
    const response = await axios.get(`${BASE_URL}/users`);
    return response.data;
  } catch (error) {
    console.error('Error fetching users:', error);
    throw error;
  }
};
