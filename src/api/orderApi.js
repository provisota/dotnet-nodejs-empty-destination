import axios from 'axios';

/**
 * Updates an order with the given orderId and updatedData.
 * @param {string} orderId - The ID of the order to update.
 * @param {Object} updatedData - The updated data for the order.
 * @param {string} updatedData.item - The updated item.
 * @param {number} updatedData.quantity - The updated quantity.
 * @returns {Promise<Object>} - A promise that resolves to the updated order details.
 * @throws {Error} - Throws an error if the request fails.
 */
export async function updateOrder(orderId, updatedData) {
    try {
        const response = await axios.put(`/api/orders/${orderId}`, updatedData);
        return response.data;
    } catch (error) {
        throw new Error(`Failed to update the order: ${error.response?.data?.message || error.message}`);
    }
}
