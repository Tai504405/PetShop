const PayOS = require('@payos/node');
const axios = require('axios');
require('dotenv').config();

// Allow both .env and hard-coded fallback (taken from appsettings.json in PetShopAPI)
const CLIENT_ID =
  process.env.PAYOS_CLIENT_ID || 'c07f7d51-e3a3-49be-89c7-23759d3005b5';
const API_KEY =
  process.env.PAYOS_API_KEY || '079602ed-fe52-4a3c-a7d4-32ee13e6e9be';
const CHECKSUM_KEY =
  process.env.PAYOS_CHECKSUM_KEY ||
  'cd011dc646bd099178a1283565bf44f0426964a610be872550ebaf8cf92a338a';

const payos = new PayOS(CLIENT_ID, API_KEY, CHECKSUM_KEY);

/**
 * Create a payment link for PayOS
 * Logic: Tạo order trong DB TRƯỚC, sau đó mới gọi PayOS
 * @param {import('express').Request} req
 * @param {import('express').Response} res
 */
const createPayment = async (req, res) => {
  try {
    // 1. NHẬN DỮ LIỆU TỪ FRONTEND
    const {
      amount,
      description,
      customerId,
      shippingAddress,
      shippingMethod,
      shippingFee,
      items, // Array of { productId, quantity, unitPrice }
      promotionCode,
      discountAmount,
    } = req.body;

    // Validate required fields
    if (!amount || !description) {
      return res.status(400).json({
        error: 'Missing required fields: amount and description',
      });
    }

    // Nếu không có items từ request, tạo items mặc định từ amount
    let orderItems = items;
    if (!orderItems || !Array.isArray(orderItems) || orderItems.length === 0) {
      // Fallback: Tạo item mặc định nếu không có items (trường hợp gọi từ CartPage)
      orderItems = [
        {
          productId: 0, // Placeholder, sẽ cần xử lý trong .NET API
          quantity: 1,
          unitPrice: Number(amount),
          productName: description.slice(0, 25),
        },
      ];
      console.log('⚠️ No items provided, using default item');
    }

    // 2. TẠO MÃ ĐƠN HÀNG (orderCode) - PayOS yêu cầu số nguyên dương
    const orderCode = Date.now(); // Timestamp dạng số nguyên

    console.log('=== CREATING ORDER FOR PAYOS ===');
    console.log('OrderCode (PayOS):', orderCode);
    console.log('CustomerId:', customerId);
    console.log('Total Amount:', amount);
    console.log('Items count:', items.length);

    // 3. INSERT DỮ LIỆU VÀO DATABASE TRƯỚC KHI GỌI PAYOS
    const dotnetApiUrl = process.env.DOTNET_API_URL || 'http://localhost:5200/api';
    
    console.log('Calling .NET API to create order in database...');
    console.log('API URL:', `${dotnetApiUrl}/Order/create-for-payos`);

    const createOrderResponse = await axios.post(
      `${dotnetApiUrl}/Order/create-for-payos`,
      {
        payOSOrderCode: orderCode, // Số nguyên cho PayOS
        customerId: customerId || null,
        shippingAddress: shippingAddress || 'Chưa có địa chỉ', // Mặc định nếu không có
        shippingMethod: shippingMethod || 'standard',
        shippingFee: Number(shippingFee) || 0,
        items: orderItems.map(item => ({
          productId: item.productId || 0, // Fallback nếu không có productId
          quantity: item.quantity || 1,
          unitPrice: Number(item.unitPrice || item.price || amount),
        })),
        promotionCode: promotionCode || null,
        discountAmount: discountAmount ? Number(discountAmount) : null,
        totalAmount: Number(amount), // Tổng tiền FE đã tính (subtotal - discount + shippingFee)
      },
      {
        headers: {
          'Content-Type': 'application/json',
        },
        timeout: 15000, // 15 seconds timeout
      }
    );

    console.log('✅ Order created in database successfully');
    console.log('Order ID:', createOrderResponse.data.orderId);
    console.log('Order Code (DB):', createOrderResponse.data.orderCode);
    console.log('PayOS Order Code:', createOrderResponse.data.payOSOrderCode);

    // 4. SAU KHI INSERT THÀNH CÔNG, MỚI GỌI PAYOS
    // PayOS giới hạn description tối đa 25 kí tự → tạo mô tả an toàn
    const rawDescription = description || 'Thanh toan don hang Petivo';
    const safeDescription = rawDescription.slice(0, 25);

    // PayOS yêu cầu items array (danh sách sản phẩm)
    const payOSItems = orderItems.map(item => ({
      name: (item.productName || description || safeDescription).slice(0, 25),
      quantity: item.quantity || 1,
      price: Number(item.unitPrice || item.price || amount),
    }));

    // Tính expiredAt: Thời điểm hiện tại + 3 phút (chuyển sang Unix Timestamp - số giây)
    const expiredAt = Math.floor(Date.now() / 1000) + 180; // Unix timestamp (giây)

    const paymentData = {
      orderCode, // Dùng orderCode đã tạo (số nguyên)
      amount: Number(amount),
      description: safeDescription,
      items: payOSItems,
      cancelUrl: `${process.env.DOMAIN || 'http://localhost:5173'}/payment-cancel`,
      returnUrl: `${process.env.DOMAIN || 'http://localhost:5173'}/payment-success`,
      expiredAt, // Thời gian hết hạn: hiện tại + 3 phút
    };

    console.log('=== CALLING PAYOS API ===');
    console.log('PayOS paymentData:', JSON.stringify(paymentData, null, 2));

    const paymentLink = await payos.createPaymentLink(paymentData);

    console.log('✅ PayOS payment link created successfully');
    console.log('Checkout URL:', paymentLink.checkoutUrl);

    // 5. TRẢ VỀ LINK THANH TOÁN CHO CLIENT
    return res.status(200).json({
      checkoutUrl: paymentLink.checkoutUrl,
      orderCode, // Trả về orderCode để client có thể track
      orderId: createOrderResponse.data.orderId, // Trả về orderId từ DB
    });
  } catch (error) {
    console.error('❌ ERROR creating payment:');
    console.error('Error name:', error.name);
    console.error('Error message:', error.message);
    console.error('Error stack:', error.stack);

    // Log chi tiết nếu là lỗi từ API .NET
    if (error.response) {
      console.error('API Response status:', error.response.status);
      console.error('API Response data:', JSON.stringify(error.response.data, null, 2));
    }

    return res.status(500).json({
      error: 'Failed to create payment link',
      message: error.message,
      details: process.env.NODE_ENV === 'development' ? error.stack : undefined,
    });
  }
};

/**
 * Handle webhook from PayOS
 * @param {import('express').Request} req
 * @param {import('express').Response} res
 */
const handleWebhook = async (req, res) => {
  // 1. LOG DỮ LIỆU ĐẦU VÀO - In toàn bộ req.body ngay dòng đầu tiên
  console.log('=== PAYOS WEBHOOK RECEIVED ===');
  console.log('Full req.body:', JSON.stringify(req.body, null, 2));
  console.log('req.body type:', typeof req.body);
  console.log('req.body.data:', req.body?.data);
  console.log('req.body.data?.orderCode:', req.body?.data?.orderCode);
  console.log('req.body.data?.orderCode type:', typeof req.body?.data?.orderCode);

  try {
    // 2. VERIFY WEBHOOK DATA
    const verifiedData = payos.verifyPaymentWebhookData(req.body);
    console.log('=== WEBHOOK VERIFIED ===');
    console.log('verifiedData:', JSON.stringify(verifiedData, null, 2));
    console.log('verifiedData.code:', verifiedData.code);
    console.log('verifiedData.orderCode:', verifiedData.orderCode);
    console.log('verifiedData.orderCode type:', typeof verifiedData.orderCode);

    // 3. KIỂM TRA THANH TOÁN THÀNH CÔNG
    if (verifiedData.code === '00') {
      console.log(`✅ Payment success for Order Code: ${verifiedData.orderCode}`);

      // 4. XỬ LÝ LỆCH KIỂU DỮ LIỆU - PayOS trả về orderCode là Number, DB cần String
      // orderCode từ PayOS là số (timestamp), cần convert sang string để query DB
      const orderCodeFromPayOS = verifiedData.orderCode;
      const orderCodeString = String(orderCodeFromPayOS);
      console.log('OrderCode (Number):', orderCodeFromPayOS);
      console.log('OrderCode (String):', orderCodeString);

      try {
        // 5. GỌI API .NET ĐỂ UPDATE ORDER STATUS
        // Giả sử bạn có API endpoint để update payment status
        const dotnetApiUrl = process.env.DOTNET_API_URL || 'http://localhost:5200/api';
        
        console.log('Attempting to update order status in .NET API...');
        console.log('API URL:', `${dotnetApiUrl}/Order/update-payment-status`);
        
        // Tìm order theo orderCode (có thể cần tìm theo field khác tùy schema DB)
        // Giả sử có endpoint: PUT /api/Order/update-payment-status
        // Body: { orderCode: string, paymentStatus: 'Paid', transactionId: string }
        
        const updateResponse = await axios.put(
          `${dotnetApiUrl}/Order/update-payment-status`,
          {
            orderCode: orderCodeString, // Gửi dạng string
            paymentStatus: 'Paid',
            transactionId: verifiedData.transactionId || verifiedData.id || `PAYOS-${orderCodeString}`,
          },
          {
            headers: {
              'Content-Type': 'application/json',
            },
            timeout: 10000, // 10 seconds timeout
          }
        );

        console.log('✅ Order status updated successfully');
        console.log('Update response:', JSON.stringify(updateResponse.data, null, 2));

      } catch (dbError) {
        // 6. BẮT LỖI - Log chi tiết nếu update DB thất bại
        console.error('❌ ERROR updating order status in database:');
        console.error('Error name:', dbError.name);
        console.error('Error message:', dbError.message);
        console.error('Error stack:', dbError.stack);
        
        if (dbError.response) {
          console.error('API Response status:', dbError.response.status);
          console.error('API Response data:', JSON.stringify(dbError.response.data, null, 2));
        }
        
        // Vẫn trả về 200 OK cho PayOS để không bị retry
        // Nhưng log lỗi để bạn biết cần xử lý
        console.error('⚠️ WARNING: Payment verified but order status NOT updated in DB');
      }

      return res.status(200).json({ success: true });
    } else {
      console.log(`⚠️ Payment not successful. Code: ${verifiedData.code}`);
      // Vẫn trả về 200 OK để PayOS không retry
      return res.status(200).json({ success: true, message: 'Payment not successful' });
    }
  } catch (error) {
    // 7. BẮT LỖI VERIFY WEBHOOK
    console.error('❌ ERROR verifying webhook:');
    console.error('Error name:', error.name);
    console.error('Error message:', error.message);
    console.error('Error stack:', error.stack);
    console.error('Raw req.body:', JSON.stringify(req.body, null, 2));
    
    return res.status(400).json({
      error: 'Invalid webhook signature',
      message: error.message,
    });
  }
};

module.exports = {
  createPayment,
  handleWebhook,
};


