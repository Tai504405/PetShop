import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { createPayment } from '../api/paymentApi';
import Button from '../components/common/Button';
import { getProductImage } from '../utils/imageUtils';
import { Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import { 
    ShoppingBagIcon, 
    TrashIcon, 
    PlusIcon, 
    MinusIcon,
    CreditCardIcon
} from '@heroicons/react/24/outline';

export default function CartPage() {
    const { items, updateQuantity, removeItem, totals, clearCart } = useCart();
    const navigate = useNavigate();
    const [loading, setLoading] = useState(false);

    // Shipping method state (default to standard)
    const [shippingMethod, setShippingMethod] = useState('standard');
    const shippingMethods = [
        { id: 'standard', name: 'Giao hàng tiêu chuẩn', price: 0 },
        { id: 'express', name: 'Giao hàng nhanh', price: 30000 },
        { id: 'same-day', name: 'Giao hàng trong ngày', price: 50000 }
    ];
    
    // Calculate shipping cost
    const getShippingCost = () => {
        const method = shippingMethods.find(m => m.id === shippingMethod);
        // Free shipping for orders over 500,000 VND
        if (totals.subtotal >= 500000) {
            return 0;
        }
        return method ? method.price : 0;
    };
    
    // Calculate total with shipping
    const totalWithShipping = totals.subtotal + getShippingCost();

    if (items.length === 0) {
        return (
            <div className="text-center py-16 bg-white">
                <h1 className="text-2xl font-heading font-bold text-textDark mb-2">Giỏ hàng trống</h1>
                <p className="text-textDark/70 mb-6">Hãy tiếp tục mua sắm để thêm sản phẩm vào giỏ.</p>
                <Link to="/products"><Button variant="primary">Khám phá sản phẩm</Button></Link>
            </div>
        );
    }

    // Helper function to get the correct price for an item
    const getItemPrice = (item) => {
        // Use regular price (no promotion discount)
        return item.productPrice || item.product?.price || 0;
    };

    // Tạo mô tả chứa tên tất cả sản phẩm + số lượng (dùng cho PayOS)
    const buildProductSummary = () => {
        return items
            .map(item => {
                const name = item.product?.name || item.productName || 'SP';
                return `${name} x${item.quantity}`;
            })
            .join(', ');
    };

    const handleCheckout = () => {
        navigate('/checkout');
    };

    const handlePayOSPayment = async () => {
        if (items.length === 0) {
            toast.error('Giỏ hàng trống');
            return;
        }

        setLoading(true);
        try {
            // Prepare payment data với đúng format PayOS yêu cầu
            const paymentData = {
                amount: totalWithShipping,
                description: buildProductSummary()
            };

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
            toast.error('Không tạo được liên kết thanh toán PayOS. Vui lòng thử lại.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen bg-gray-50 py-8">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                <div className="flex justify-between items-center mb-8">
                    <h1 className="text-3xl font-bold text-gray-900">Shopping Cart</h1>
                    <button
                        type="button"
                        onClick={clearCart}
                        className="px-5 py-2 border border-black bg-black text-white text-sm font-medium rounded-none transition-all duration-300 hover:bg-white hover:text-black"
                    >
                        Xóa giỏ hàng
                    </button>
                </div>

                <div className="bg-white rounded-lg shadow-md p-6">
                    <div className="flex justify-between items-center mb-4">
                        <h2 className="text-xl font-bold text-gray-900">Order Summary</h2>
                    </div>
                    
                    <div className="flex justify-between items-center mb-2">
                        <span className="text-gray-700">Subtotal</span>
                        <span className="text-gray-900">{totals.subtotal.toLocaleString('vi-VN')} ₫</span>
                    </div>
                    
                    <div className="flex justify-between items-center mb-2">
                        <span className="text-gray-700">Shipping</span>
                        <span className="text-gray-900">{getShippingCost().toLocaleString('vi-VN')} ₫</span>
                    </div>
                    
                    <div className="flex justify-between items-center mb-2">
                        <span className="text-gray-700">Total</span>
                        <span className="text-gray-900">{totalWithShipping.toLocaleString('vi-VN')} ₫</span>
                    </div>
                    
                    <div className="mt-6">
                        <Button
                            onClick={handleCheckout}
                            disabled={items.length === 0}
                            className="w-full py-3 bg-black text-white font-semibold disabled:opacity-50"
                        >
                            Proceed to Checkout
                        </Button>
                        
                        <div className="mt-4 text-center">
                            <p className="text-sm text-gray-500 mb-2">Hoặc thanh toán trực tiếp bằng</p>
                            <Button
                                onClick={handlePayOSPayment}
                                disabled={items.length === 0 || loading}
                                className="w-full py-3 bg-blue-600 hover:bg-blue-700 text-white font-semibold disabled:opacity-50 flex items-center justify-center gap-2"
                            >
                                <CreditCardIcon className="w-5 h-5" />
                                {loading ? 'Đang xử lý...' : 'Thanh toán bằng PayOS'}
                            </Button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}