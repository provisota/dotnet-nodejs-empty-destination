# User API

## Description
A minimal Node.js CRUD API for Users.

## Tech Stack
- Node.js
- Express
- Joi
- Swagger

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

## Tests
- Placeholder for tests.

## License
- Placeholder for license information.

## Contributing
- Placeholder for contributing guidelines.
