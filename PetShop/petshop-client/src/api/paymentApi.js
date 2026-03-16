import axios from 'axios';

// Use separate base URL for PayOS Node service
const PAYOS_API_BASE_URL =
  import.meta.env.VITE_PAYOS_API_BASE_URL || 'http://localhost:5201/api';

const api = axios.create({
  baseURL: PAYOS_API_BASE_URL,
});

// Create payment request via PayOS Node service
export const createPayment = async (paymentData) => {
  try {
    const response = await api.post('/payment/create-payment-link', paymentData);
    return response.data;
  } catch (error) {
    throw new Error(error.response?.data?.error || 'Failed to create payment');
  }
};

export default {
  createPayment,
};