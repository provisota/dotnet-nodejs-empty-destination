import axios from 'axios';

/**
 * Fetches a list of users from the API.
 * 
 * @returns {Promise<Object[]>} A promise that resolves to the JSON response containing the list of users.
 */
const getUsers = async () => {
  try {
    const response = await axios.get('/api/users');
    return response.data;
  } catch (error) {
    console.error('Error fetching users:', error);
    throw error;
  }
};

export default getUsers;
