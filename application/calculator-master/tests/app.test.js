const request = require("supertest");
const app = require("../app");
const http = require("http");

let server;

beforeAll(() => {
  server = http.createServer(app);
  server.listen(3000);
});

afterAll(() => {
  server.close();
});

describe("Test the root path", () => {
  it("should render the index view with status 200", async () => {
    const res = await request(server).get("/");
    expect(res.statusCode).toBe(200);
    expect(res.text).toContain("Developed by Kennashka DeSilva");
  });

  it("should handle view rendering errors", async () => {
    const originalRender = app.render;
    app.render = (_, __, callback) => callback(new Error("Rendering error"));
    
    const res = await request(server).get("/");
    expect(res.statusCode).toBe(500);
    app.render = originalRender;
  });
});

describe("Test static files serving", () => {
  it("should serve static files from public directory", async () => {
    const res = await request(server).get("/css/style.css");
    expect(res.statusCode).toBe(200);
    expect(res.type).toMatch(/css/);
  });

  it("should return 404 for missing static files", async () => {
    const res = await request(server).get("/css/missing.css");
    expect(res.statusCode).toBe(404);
  });
});

describe("Test directory redirection and JS", () => {
  it("should redirect root to `www` and fetch HTML", async () => {
    const res = await request(server).get("/");
    expect(res.statusCode).toBe(200);
    expect(res.headers["content-type"]).toMatch(/html/);
  });
  it("should fetch JS resource from /js/bootstrap.min.js", async () => {
    const res = await request(server).get("/js/bootstrap.min.js");
    expect(res.statusCode).toBe(200);
    expect(res.headers["content-type"]).toMatch(/javascript/);
 });
});
