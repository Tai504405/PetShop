# PayOS Payment Gateway Integration

This is a complete implementation of PayOS payment gateway integration for Node.js/Express applications.

## Prerequisites

1. Node.js installed
2. PayOS merchant account with API credentials

## Installation

1. Clone this repository
2. Install dependencies:
```bash
npm install
```

3. Update the `.env` file with your PayOS credentials:
```
PAYOS_CLIENT_ID=your_actual_client_id
PAYOS_API_KEY=your_actual_api_key
PAYOS_CHECKSUM_KEY=your_actual_checksum_key
DOMAIN=your_domain_or_localhost
```

## Running the Application

### Development Mode
```bash
npm run dev
```

### Production Mode
```bash
npm start
```

## API Endpoints

### Create Payment
- **URL**: `/payment/create-payment`
- **Method**: `POST`
- **Body**:
  ```json
  {
    "amount": 10000,
    "description": "Thanh toan don hang ABC"
  }
  ```
- **Response**:
  ```json
  {
    "checkoutUrl": "https://pay.payos.vn/...",
    "orderCode": 1692864000000
  }
  ```

### Webhook Handler
- **URL**: `/payment/webhook`
- **Method**: `POST`
- **Description**: Receives payment status updates from PayOS

## Integration Flow

1. Client sends payment request to `/payment/create-payment`
2. Server generates payment link using PayOS SDK
3. Server returns checkout URL to client
4. Client redirects user to the checkout URL
5. User completes payment on PayOS page
6. PayOS sends webhook to `/payment/webhook`
7. Server verifies webhook and updates order status

## Security

- All webhooks are verified using PayOS's built-in verification
- Environment variables are used for sensitive credentials
- Proper error handling and logging

## License

MIT