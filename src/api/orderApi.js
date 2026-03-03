const axios = require('axios');

// Function to get order by its ID
const getOrderById = async (orderId) => {
    if (!Number.isInteger(orderId) || orderId <= 0) {
        throw new Error('Invalid orderId. Must be a positive integer.');
    }

    try {
        const response = await axios.get(`/api/orders/${orderId}`);
        return response.data;
    } catch (error) {
        if (error.response) {
            if (error.response.status === 404) {
                throw new Error('Order not found.');
            } else if (error.response.status === 400) {
                throw new Error('Bad request.');
            }
        }
        throw new Error(`Error fetching order: ${error.message}`);
    }
};

// Function to update an order by its ID
const updateOrder = async (orderId, updatedData) => {
    if (!Number.isInteger(orderId) || orderId <= 0) {
        throw new Error('Invalid orderId. Must be a positive integer.');
    }
    if (typeof updatedData !== 'object' || updatedData === null) {
        throw new Error('Invalid updatedData. Must be a non-null object.');
    }

    try {
        const response = await axios.put(`/api/orders/${orderId}`, updatedData);
        return response.data;
    } catch (error) {
        if (error.response) {
            throw new Error(`Error updating order: ${error.response.statusText}`);
        }
        throw new Error(`Error updating order: ${error.message}`);
    }
};

module.exports = { getOrderById, updateOrder };
