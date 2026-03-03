const express = require('express');
const userController = require('../controllers/userController'); // Adjust path if needed.

const router = express.Router();

// Define a GET route for /users, mapped to userController.listUsers
router.get('/users', userController.listUsers);

module.exports = router;
