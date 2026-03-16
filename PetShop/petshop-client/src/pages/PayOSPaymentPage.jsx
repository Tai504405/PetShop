import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { createPayment } from '../api/paymentApi';
import Button from '../components/common/Button';
import toast from 'react-hot-toast';

export default function PayOSPaymentPage() {
  const [amount, setAmount] = useState(10000);
  const [description, setDescription] = useState('Thanh toán đơn hàng thử nghiệm');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleCreatePayment = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const result = await createPayment({ amount: Number(amount), description });
      if (result?.checkoutUrl) {
        // Redirect browser to PayOS checkout page (QR will be shown there)
        window.location.href = result.checkoutUrl;
      } else {
        toast.error('Không nhận được link thanh toán từ PayOS');
      }
    } catch (error) {
      console.error('Error creating PayOS payment:', error);
      toast.error(error.message || 'Tạo thanh toán PayOS thất bại');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 dark:bg-gray-900 flex items-center justify-center px-4">
      <div className="max-w-md w-full bg-white dark:bg-gray-800 rounded-2xl shadow-xl p-8">
        <h1 className="text-2xl font-bold mb-4 text-gray-900 dark:text-white">
          Thanh toán với PayOS
        </h1>
        <p className="text-sm text-gray-600 dark:text-gray-400 mb-6">
          Nhập số tiền và mô tả, sau đó bạn sẽ được chuyển đến trang thanh toán PayOS để quét QR
          bằng điện thoại.
        </p>

        <form onSubmit={handleCreatePayment} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
              Số tiền (VNĐ)
            </label>
            <input
              type="number"
              min="1000"
              step="1000"
              value={amount}
              onChange={(e) => setAmount(e.target.value)}
              className="w-full rounded-lg border border-gray-300 dark:border-gray-600 px-3 py-2 bg-white dark:bg-gray-900 text-gray-900 dark:text-white focus:outline-none focus:ring-2 focus:ring-indigo-500"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">
              Mô tả
            </label>
            <input
              type="text"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              className="w-full rounded-lg border border-gray-300 dark:border-gray-600 px-3 py-2 bg-white dark:bg-gray-900 text-gray-900 dark:text-white focus:outline-none focus:ring-2 focus:ring-indigo-500"
            />
          </div>

          <Button
            type="submit"
            disabled={loading}
            className="w-full mt-4 bg-indigo-600 hover:bg-indigo-700 text-white font-semibold py-3 rounded-lg disabled:opacity-60"
          >
            {loading ? 'Đang tạo liên kết thanh toán...' : 'Tạo liên kết & chuyển đến PayOS'}
          </Button>

          <button
            type="button"
            onClick={() => navigate('/')}
            className="w-full mt-2 text-sm text-gray-500 hover:text-gray-700 dark:text-gray-400 dark:hover:text-gray-200"
          >
            Quay lại trang chủ
          </button>
        </form>
      </div>
    </div>
  );
}


