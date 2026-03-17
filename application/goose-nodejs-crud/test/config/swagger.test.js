// test/config/swagger.test.js
const { swaggerDocs } = require('../../src/config/swagger');

describe('swagger.js', () => {
  describe('swaggerDocs', () => {
    let app;
    const port = 3000;

    beforeEach(() => {
      app = {
        use: jest.fn(),
        get: jest.fn()
      };
    });

    it('should set up swagger-ui middleware at /api-docs', () => {
      swaggerDocs(app, port);
      
      // Check that app.use was called with the correct path
      expect(app.use.mock.calls[0][0]).toBe('/api-docs');
      // The second and third arguments are the swagger-ui middleware functions
      expect(app.use.mock.calls[0].length).toBe(3);
    });

    it('should set up GET route for openapi.json', () => {
      swaggerDocs(app, port);
      
      expect(app.get).toHaveBeenCalledWith('/openapi.json', expect.any(Function));
      
      // Test the route handler function
      const routeHandler = app.get.mock.calls[0][1];
      const mockRes = {
        status: jest.fn().mockReturnThis(),
        json: jest.fn()
      };
      
      routeHandler(null, mockRes);
      
      expect(mockRes.status).toHaveBeenCalledWith(200);
      expect(mockRes.json).toHaveBeenCalled();
      
      // Verify swagger spec structure
      const swaggerSpec = mockRes.json.mock.calls[0][0];
      expect(swaggerSpec.openapi).toBe('3.0.0');
      expect(swaggerSpec.info.title).toBe('User API');
      expect(swaggerSpec.info.version).toBe('1.0.0');
      expect(swaggerSpec.info.description).toBe('A minimal Node.js CRUD API for Users');
      expect(swaggerSpec.servers[0].url).toBe('http://localhost:3000');
    });
  });
});
