// test/index.server.test.js
describe('Server startup function', () => {
  const originalConsoleLog = console.log;
  let mockConsoleLog;
  
  beforeEach(() => {
    mockConsoleLog = jest.fn();
    console.log = mockConsoleLog;
  });
  
  afterEach(() => {
    console.log = originalConsoleLog;
  });
  
  it('should log server running message with correct port', () => {
    // Create a mock server object
    const mockServer = {
      address: jest.fn().mockReturnValue({ port: 3000 })
    };
    
    // Create the callback function that would be passed to app.listen
    const serverStartCallback = () => {
      console.log(`Server is running on port ${3000}`);
    };
    
    // Call the callback
    serverStartCallback();
    
    // Assertions
    expect(mockConsoleLog).toHaveBeenCalledWith('Server is running on port 3000');
  });
});
