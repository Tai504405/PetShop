const PayOS = require("@payos/node");
require('dotenv').config();

// Initialize PayOS with environment variables
const payos = new PayOS(
  process.env.PAYOS_CLIENT_ID,
  process.env.PAYOS_API_KEY,
  process.env.PAYOS_CHECKSUM_KEY
);

// Frontend base URL (Petivo React app)
const FRONTEND_BASE_URL = process.env.DOMAIN || 'http://localhost:5173';

/**
 * Create a payment link for PayOS
 * @param {import('express').Request} req 
 * @param {import('express').Response} res 
 */
const createPayment = async (req, res) => {
  try {
    const { amount, description } = req.body;

    // Validate required fields
    if (!amount || !description) {
      return res.status(400).json({
        error: "Missing required fields: amount and description"
      });
    }

    // Generate a unique order code (using timestamp)
    const orderCode = Date.now();

    // Prepare payment data
    const paymentData = {
      orderCode,
      amount: Number(amount),
      description,
      // Sau khi thanh toán thành công hoặc hủy, luôn quay về trang lịch sử đơn hàng
      // Có thể dùng query param để phân biệt trạng thái nếu cần xử lý thêm trên FE
      cancelUrl: `${FRONTEND_BASE_URL}/account/orders`,
      returnUrl: `${FRONTEND_BASE_URL}/account/orders`
    };

    // Create payment link
    const paymentLink = await payos.createPaymentLink(paymentData);

    // Return checkout URL to client
    return res.status(200).json({
      checkoutUrl: paymentLink.checkoutUrl,
      orderCode
    });
  } catch (error) {
    console.error("Error creating payment:", error);
    return res.status(500).json({
      error: "Failed to create payment link",
      message: error.message
    });
  }
};

/**
 * Handle webhook from PayOS
 * @param {import('express').Request} req 
 * @param {import('express').Response} res 
 */
const handleWebhook = async (req, res) => {
  try {
    // Verify webhook data
    const verifiedData = payos.verifyPaymentWebhookData(req.body);

    // Check if payment was successful
    if (verifiedData.code === "00") {
      console.log(`Payment success for Order ID: ${verifiedData.orderCode}`);
      // Here you would typically update your database
      // await updateOrderStatus(verifiedData.orderCode, 'paid');
    }

    // Acknowledge receipt to PayOS
    return res.status(200).json({ success: true });
  } catch (error) {
    console.error("Error verifying webhook:", error);
    return res.status(400).json({
      error: "Invalid webhook signature",
      message: error.message
    });
  }
};

module.exports = {
  createPayment,
  handleWebhook
};