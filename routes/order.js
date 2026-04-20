// routes/order.js

import express from 'express';
import axios from 'axios';

const router = express.Router();

// Define route for updating an order
router.put('/order/:id', async (req, res) => {
    const { id } = req.params;
    const orderData = req.body;

    try {
        // Send PUT request to backend API
        const response = await axios.put(`http://backend-service/api/orders/${id}`, orderData);
        
        // Handle successful response
        res.status(200).json({
            message: 'Order updated successfully',
            updatedOrder: response.data,
        });
    } catch (error) {
        // Handle errors
        const statusCode = error.response?.status || 500;
        res.status(statusCode).json({
            message: 'Failed to update order',
            error: error.message,
        });
    }
});

export default router;
