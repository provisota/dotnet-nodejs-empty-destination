import axios from 'axios';

const BASE_URL = 'https://backend.example.com/api/users';

/**
 * Get User Functionality
 * Sends HTTP GET requests to fetch user data by ID.
 */
export const getUser = async (userId) => {
  try {
    const response = await axios.get(`${BASE_URL}/${userId}`);
    return response.data;
  } catch (error) {
    console.error('Error fetching user data:', error);
    throw error;
  }
};
