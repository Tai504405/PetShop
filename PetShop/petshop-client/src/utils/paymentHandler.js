import { createPayment } from '../api/paymentApi';

/**
 * Handle PayOS payment
 * @param {Object} paymentData - Payment data including amount and product name
 */
export const handlePayOSPayment = async (paymentData) => {
  try {
    // Create payment link
    const response = await createPayment(paymentData);
    
    if (response.checkoutUrl) {
      // Redirect to PayOS payment page
      window.location.href = response.checkoutUrl;
    } else {
      throw new Error('Failed to create payment link');
    }
  } catch (error) {
    console.error('Payment error:', error);
    throw error;
  }
};