const express = require('express');
const router = express.Router();

// Mock backend service calls (replace with actual backend service integration)
const backendService = {
  fetchOrderDetails: async (orderId) => {
    // Mock data, replace with backend API call
    if (orderId === 'validId') {
      return { id: orderId, item: 'Sample Item', quantity: 2 };
    } else {
      throw new Error('Order not found');
    }
  },
  createOrder: async (orderData) => {
    // Mock response, replace with backend API call
    if (orderData && orderData.item && orderData.quantity > 0) {
      return { success: true, orderId: 'newOrderId' };
    } else {
      throw new Error('Invalid order data');
    }
  }
};

// Fetching Order Details
router.get('/order/:orderId', async (req, res) => {
  const { orderId } = req.params;

  // Validate orderId parameter
  if (!orderId || typeof orderId !== 'string' || orderId.trim() === '') {
    return res.status(400).json({ error: 'Invalid orderId parameter' });
  }

  try {
    // Fetch order details from backend
    const orderDetails = await backendService.fetchOrderDetails(orderId);
    return res.status(200).json(orderDetails);
  } catch (error) {
    return res.status(404).json({ error: error.message });
  }
});

// Order Creation
router.post('/order', async (req, res) => {
  const { item, quantity } = req.body;

  // Validate input parameters
  if (!item || typeof item !== 'string' || item.trim() === '' || !quantity || typeof quantity !== 'number' || quantity <= 0) {
    return res.status(400).json({ error: 'Invalid input parameters' });
  }

  try {
    // Create order in backend
    const result = await backendService.createOrder({ item, quantity });
    return res.status(201).json(result);
  } catch (error) {
    return res.status(500).json({ error: error.message });
  }
});

module.exports = router;
