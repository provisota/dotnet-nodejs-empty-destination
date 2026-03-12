import axios from 'axios';

/**
 * Updates an order by sending a PUT request to the backend.
 * @param {string} orderId - The ID of the order to update.
 * @param {object} updateData - The data to update the order with.
 * @returns {Promise<object>} - The response data from the backend.
 */
export async function updateOrder(orderId, updateData) {
    try {
        const response = await axios.put(`/api/orders/${orderId}`, updateData);
        return response.data;
    } catch (error) {
        console.error('Error updating order:', error);
        throw error;
    }
}
