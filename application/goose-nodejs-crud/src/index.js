// Filename: src/index.js
const express = require('express');
const bodyParser = require('body-parser');
const cors = require('cors');
const morgan = require('morgan');
const swagger = require('./config/swagger');
const userRoutes = require('./routes/userRoutes');

const app = express();
const PORT = process.env.PORT || 3000;
const JSON_BODY_LIMIT = process.env.JSON_BODY_LIMIT || '1mb';

app.use(cors());
app.use(bodyParser.json({ limit: JSON_BODY_LIMIT }));
app.use(bodyParser.urlencoded({ extended: false, limit: JSON_BODY_LIMIT }));

morgan.token('remote-addr', (req) => req.ip || req.connection?.remoteAddress || '-');
app.use(morgan('combined'));

app.use((req, res, next) => {
  const logHeaders = process.env.LOG_HEADERS === 'true';
  const logBody = process.env.LOG_BODY === 'true';

  if (logHeaders) {
    console.log('[headers]', req.method, req.originalUrl, req.headers);
  }

  if (logBody && req.body && Object.keys(req.body).length > 0) {
    const bodyPreview = JSON.stringify(req.body);
    const maxLen = 10_000;
    console.log('[body]', req.method, req.originalUrl, bodyPreview.slice(0, maxLen));
    if (bodyPreview.length > maxLen) {
      console.log('[body] truncated');
    }
  }

  return next();
});

app.use('/api/users', userRoutes);
app.get('/health', (req, res) => res.json({ status: 'ok' }));

swagger.swaggerDocs(app, PORT);

app.use((err, req, res, next) => {
  if (err && err.type === 'entity.too.large') {
    return res.status(413).json({ error: 'Payload too large' });
  }
  return next(err);
});

app.listen(PORT, () => {
  console.log(`Server is running on port ${PORT}`);
});
