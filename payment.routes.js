const express = require('express');
const { createPayment, handleWebhook } = require('./paymentController');

const router = express.Router();

/**
 * @route POST /create-payment
 * @desc Create a payment link
 * @access Public
 * @body {number} amount - Payment amount
 * @body {string} description - Payment description
 */
router.post('/create-payment', createPayment);

// Alias để tương thích với FE: /create-payment-link
router.post('/create-payment-link', createPayment);

/**
 * @route POST /webhook
 * @desc Handle PayOS webhook
 * @access Public
 */
router.post('/webhook', handleWebhook);

module.exports = router;
