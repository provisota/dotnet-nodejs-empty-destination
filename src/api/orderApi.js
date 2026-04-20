import axios from 'axios';

const BASE_URL = 'https://backend.example.com/api/orders';

/**
 * Create Order Functionality
 * Sends HTTP POST requests to create a new order.
 */
export const createOrder = async (orderData) => {
  try {
    const response = await axios.post(`${BASE_URL}/create`, orderData);
    return response.data;
  } catch (error) {
    console.error('Error creating order:', error);
    throw error;
  }
};

/**
 * Get Order Functionality
 * Retrieves order details by order ID.
 */
export const getOrder = async (orderId) => {
  try {
    const response = await axios.get(`${BASE_URL}/${orderId}`);
    return response.data;
  } catch (error) {
    console.error('Error getting order:', error);
    throw error;
  }
};

/**
 * Delete Order Functionality
 * Deletes an order by its ID.
 */
export const deleteOrder = async (orderId) => {
  try {
    const response = await axios.delete(`${BASE_URL}/${orderId}`);
    return response.data;
  } catch (error) {
    console.error('Error deleting order:', error);
    throw error;
  }
};
