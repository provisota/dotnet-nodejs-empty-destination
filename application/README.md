# User API

A simple CRUD API application built with Node.js, Express, and MongoDB for managing users.

## Installation

```bash
# Clone the repository (if applicable)
git clone <repository_url>
cd application

# Install dependencies
npm install
```

## Environment Configuration

Create a `.env` file in the root directory and add the following:

```
PORT=3000
MONGO_URI=mongodb://localhost:27017/userdb
```

## Running the Application

```bash
# Start the server with nodemon
npm run start
```

The application will be running at `http://localhost:3000`.

## API Endpoints

- **POST /api/users**: Create a new user.
- **GET /api/users**: Retrieve all users.
- **GET /api/users/:id**: Retrieve a user by ID.
- **PUT /api/users/:id**: Update a user by ID.
- **DELETE /api/users/:id**: Delete a user by ID.

## Swagger Documentation

Swagger UI is available at [http://localhost:3000/api-docs](http://localhost:3000/api-docs).

```bash
# Example request using curl
curl --request POST \
  --url http://localhost:3000/api/users \
  --header 'Content-Type: application/json' \
  --data '{
    "name": "John Doe",
    "email": "john.doe@example.com",
    "age": 30
  }'
```

## Cleanup

Make sure to clean up dependencies and temporary files by running:

```bash
rm -rf node_modules .cache
```
