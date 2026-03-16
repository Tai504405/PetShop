import React, { useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import toast from 'react-hot-toast';

export default function PaymentSuccessPage() {
    const navigate = useNavigate();
    const location = useLocation();

    useEffect(() => {
        const params = new URLSearchParams(location.search);
        const status = (params.get('status') || '').toUpperCase();
        const isCancelled = status === 'CANCELLED' || params.get('cancel') === 'true';

        if (isCancelled) {
            toast.error('Bạn đã hủy thanh toán. Đơn hàng (nếu có) sẽ được cập nhật trạng thái không thanh toán.');
        } else {
            toast.success('Thanh toán PayOS hoàn tất! Bạn có thể xem chi tiết trong lịch sử đơn hàng.');
        }

        const timer = setTimeout(() => {
            navigate('/account/orders');
        }, 1500);

        return () => clearTimeout(timer);
    }, [location.search, navigate]);

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-50">
            <div className="text-center">
                <p className="text-lg text-gray-700">
                    Đang chuyển bạn về trang đơn hàng...
                </p>
            </div>
        </div>
    );
}


