// Root-level Node server to expose PayOS payment API using @payos/node

const express = require('express');
const cors = require('cors');
const bodyParser = require('body-parser');
require('dotenv').config();

// Reuse existing PayOS router & controller from root (payment.routes.js, paymentController.js)
const payosRouter = require('./payment.routes');

const app = express();
const PORT = process.env.PAYOS_PORT || 5201;

// Basic CORS – allow local frontend and backend
const allowedOrigins = [
  'http://localhost:5173',
  'http://localhost:3000',
  'http://localhost:5200',
];

app.use(
  cors({
    origin: (origin, callback) => {
      if (!origin || allowedOrigins.includes(origin)) {
        return callback(null, true);
      }
      return callback(new Error('Not allowed by CORS'));
    },
    credentials: true,
  })
);

app.use(bodyParser.json());

// Mount PayOS routes under /api/payment
app.use('/api/payment', payosRouter);

app.get('/', (req, res) => {
  res.json({ message: 'PayOS payment service is running' });
});

app.listen(PORT, () => {
  console.log(`✅ PayOS Node service listening on port ${PORT}`);
});


