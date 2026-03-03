const https = require('https');

/**
 * Sends a GET request to the backend API to retrieve a list of users.
 * Parses the JSON response and handles errors gracefully.
 * @returns {Promise<Object[]>} - A promise that resolves to an array of users.
 */
async function listUsers() {
    const options = {
        hostname: 'backend-api.example.com', // Replace with the actual backend hostname
        port: 443,
        path: '/api/users',
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
        },
    };

    return new Promise((resolve, reject) => {
        const req = https.request(options, (res) => {
            let data = '';

            // Accumulate data chunks
            res.on('data', (chunk) => {
                data += chunk;
            });

            // Handle end of response
            res.on('end', () => {
                if (res.statusCode >= 200 && res.statusCode < 300) {
                    try {
                        const parsedData = JSON.parse(data);
                        resolve(parsedData);
                    } catch (err) {
                        reject(new Error(`Failed to parse JSON response: ${err.message}`));
                    }
                } else {
                    reject(new Error(`Request failed with status code ${res.statusCode}: ${data}`));
                }
            });
        });

        // Handle request errors
        req.on('error', (err) => {
            reject(new Error(`Request error: ${err.message}`));
        });

        // End the request
        req.end();
    });
}

module.exports = { listUsers };
