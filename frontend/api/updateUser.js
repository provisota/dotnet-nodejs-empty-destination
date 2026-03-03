import axios from 'axios';

/**
 * Updates a user by sending a PUT request to the server.
 * @param {string} userId - The ID of the user to update.
 * @param {Object} updatedData - The data to update the user with.
 * @returns {Promise<Object>} - Resolves with the server response or rejects with an error message.
 */
export const updateUser = async (userId, updatedData) => {
  const endpoint = `/api/users/${userId}`;

  try {
    const response = await axios.put(endpoint, updatedData);
    return response.data;
  } catch (error) {
    if (error.response) {
      // Server responded with a status other than 2xx
      throw new Error(error.response.data.message || 'An unexpected error occurred while updating the user.');
    } else if (error.request) {
      // Request was made but no response received
      throw new Error('No response received from the server. Please check your internet connection.');
    } else {
      // Something went wrong in setting up the request
      throw new Error('An error occurred while setting up the request.');
    }
  }
};
