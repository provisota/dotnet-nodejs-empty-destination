const express = require('express');
const axios = require('axios');
const router = express.Router();

// Define the route to fetch user data
router.get('/users', async (req, res) => {
    try {
        // Assuming the backend endpoint is available at a given URL
        const backendResponse = await axios.get('http://backend-service-url/users');
        
        // Parsing and sending the JSON response
        res.status(200).json(backendResponse.data);
    } catch (error) {
        console.error('Error fetching user data:', error.message);

        // Sending error response with appropriate HTTP status code
        res.status(error.response?.status || 500).json({
            message: 'Failed to fetch user data',
            error: error.message,
        });
    }
});

module.exports = router;
