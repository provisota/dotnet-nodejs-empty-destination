const axios = require('axios');

/**
 * Sends a POST request to the /orders endpoint.
 * @param {string} item - The item name.
 * @param {number} quantity - The quantity of the item.
 * @returns {Promise<{ data: object, status: number }>} - The response data and status.
 * @throws {Error} - Throws an error for HTTP status codes 400 and 500.
 */
async function createOrder(item, quantity) {
    try {
        const response = await axios.post('/orders', { item, quantity });
        return {
            data: response.data,
            status: response.status
        };
    } catch (error) {
        if (error.response) {
            const { status, data } = error.response;
            // Handle specific HTTP errors
            switch (status) {
                case 400:
                    throw new Error(`Bad Request: ${data.message || 'Invalid input'}`);
                case 500:
                    throw new Error(`Server Error: ${data.message || 'Internal server error'}`);
                default:
                    throw new Error(`Unexpected Error: ${status} - ${data.message || 'An unexpected error occurred'}`);
            }
        } else if (error.request) {
            // No response was received
            throw new Error('No response received from the server.');
        } else {
            // Something else happened
            throw new Error(`Error in making the request: ${error.message}`);
        }
    }
}

module.exports = { createOrder };
