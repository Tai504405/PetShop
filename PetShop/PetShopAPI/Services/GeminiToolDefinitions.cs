using System.Text.Json;

namespace PetShopAPI.Services;

public static class GeminiToolDefinitions
{
    public static string GetToolDefinitions()
    {
        // --- SỬA Ở ĐÂY: Thay vì 'var tools = new { ... }' ---
        // --- Hãy đổi thành mảng: 'var tools = new object[] { new { ... } }' ---
        
        var tools = new object[] 
        {
            new 
            {
                function_declarations = new object[]
                {
                    new
                    {
                        name = "get_general_context",
                        description = "Lấy thông tin chung về cửa hàng...",
                        parameters = new
                        {
                            type = "object",
                            properties = new { },
                            required = new string[] { }
                        }
                    },
                    new
                    {
                        name = "get_product_context",
                        description = "Lấy thông tin chi tiết của một sản phẩm...",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                productId = new
                                {
                                    type = "integer",
                                    description = "ID của sản phẩm cần xem"
                                }
                            },
                            required = new[] { "productId" }
                        }
                    },
                    new
                    {
                        name = "get_article_content_by_slug",
                        description = "BẮT BUỘC DÙNG tool này khi người dùng yêu cầu 'tóm tắt'...",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                slug = new 
                                { 
                                    type = "string", 
                                    description = "Slug của bài viết" 
                                }
                            },
                            required = new[] { "slug" }
                        }
                    },
                    new
                    {
                        name = "call_get_api",
                        description = "Công cụ chung để GỌI API GET...",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                endpointPath = new
                                {
                                    type = "string",
                                    description = "Đường dẫn API để gọi..."
                                }
                            },
                            required = new[] { "endpointPath" }
                        }
                    }
                }
            }
        }; // Đóng mảng ở đây

        return JsonSerializer.Serialize(tools, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }
}