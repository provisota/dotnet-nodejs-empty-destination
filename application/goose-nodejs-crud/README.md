# User API

## Description
A minimal Node.js CRUD API for Users.

## Tech Stack
- Node.js
- Express
- Joi
- Swagger
- Jest (for testing)

## Installation Steps
1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd user-api
   npm install
   ```

## Run Commands
- Start the server: `npm start`
- Run in development mode: `npm run dev`

## How to run unit tests locally
To run the unit tests with Jest:

```bash
npm test
```

This command will:
- Run all tests using Jest
- Generate coverage reports
- Detect and display any open handles
- Run tests in band (sequentially)
- Force exit after all tests are complete

To view detailed test coverage in your browser:
1. Run the tests as shown above
2. Open the generated `coverage/lcov-report/index.html` file in your browser

Current test coverage: 100% for all files (statements, branches, functions, and lines).

## Swagger UI
- Access Swagger UI at: [http://localhost:3000/api-docs](http://localhost:3000/api-docs)

## cURL Examples
### Create User
```bash
curl -X POST -H "Content-Type: application/json" -d '{"name":"Alice","email":"alice@example.com"}' http://localhost:3000/api/users
```
### Get All Users
```bash
curl -X GET http://localhost:3000/api/users
```
### Get User by ID
```bash
curl -X GET http://localhost:3000/api/users/{id}
```
### Update User
```bash
curl -X PUT -H "Content-Type: application/json" -d '{"name":"Alice Updated","email":"alice@example.com"}' http://localhost:3000/api/users/{id}
```
### Delete User
```bash
curl -X DELETE http://localhost:3000/api/users/{id}
```
### Health Check
```bash
curl -X GET http://localhost:3000/health
```

## License
- Placeholder for license information.

## Contributing
- Placeholder for contributing guidelines.
