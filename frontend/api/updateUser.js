import axios from 'axios';

/**
 * Updates user details by sending a PUT request to the backend API.
 *
 * @param {string} userId - The ID of the user to update.
 * @param {Object} updatedData - The updated user details.
 * @returns {Promise<Object>} - The API response data.
 * @throws {Error} - Throws an error if the API request fails.
 */
const updateUser = async (userId, updatedData) => {
    try {
        const response = await axios.put(`/api/users/${userId}`, updatedData);
        return response.data;
    } catch (error) {
        console.error('Error updating user:', error);
        throw new Error(error.response?.data?.message || 'Failed to update user.');
    }
};

export default updateUser;
