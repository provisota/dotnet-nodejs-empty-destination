// Fetch orders from the backend API
// Sends a GET request to /api/orders

import axios from "axios";

/**
 * Fetch orders from the backend API.
 * @returns {Promise<Array>} List of orders or an empty array in case of error.
 */
export const fetchOrders = async () => {
    try {
        const response = await axios.get("/api/orders");
        return response.data;
    } catch (error) {
        console.error("Error fetching orders:", error);
        return [];
    }
};
