# PetShop API Specification

**Version:** 1.0  
**Base URL:** `/api`  
**Framework:** ASP.NET Core 8  
**ORM:** Entity Framework Core  

---

## Table of Contents

1. [Product Management](#1-product-management)
2. [Brand Management](#2-brand-management)
3. [Category Management](#3-category-management)
4. [Product Images](#4-product-images)
5. [Inventory Management](#5-inventory-management)
6. [Attribute System](#6-attribute-system)
7. [Order Management](#7-order-management)
8. [Review System](#8-review-system)
9. [Wishlist](#9-wishlist)
10. [Service Booking](#10-service-booking)
11. [Newsletter](#11-newsletter)
12. [Pages (CMS)](#12-pages-cms)
13. [User Profile](#13-user-profile)

---

## 1. Product Management

### GET /api/products
Get all products with optional filtering and pagination.

**Query Parameters:**
- `brandId` (int, optional): Filter by brand
- `categoryId` (int, optional): Filter by category
- `isFeatured` (bool, optional): Filter featured products
- `minPrice` (decimal, optional): Minimum price filter
- `maxPrice` (decimal, optional): Maximum price filter
- `search` (string, optional): Search in name and description
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)
- `sortBy` (string, optional): name|price|soldCount|createdAt
- `sortOrder` (string, optional): asc|desc

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Royal Canin Adult Dog Food",
      "slug": "royal-canin-adult-dog-food",
      "sku": "RC-DOG-001",
      "brandId": 1,
      "brandName": "Royal Canin",
      "description": "Premium dog food for adult dogs",
      "price": 250000,
      "isFeatured": true,
      "soldCount": 150,
      "createdAt": "2025-01-15T10:30:00Z",
      "publishedAt": "2025-01-15T10:30:00Z",
      "inventory": {
        "quantity": 50,
        "reorderLevel": 10
      },
      "images": [
        {
          "id": 1,
          "url": "https://cdn.example.com/images/product1-main.jpg",
          "mediaType": "image",
          "sortOrder": 0,
          "isPrimary": true
        }
      ],
      "categories": [
        {
          "categoryId": 2,
          "categoryName": "Dog Food",
          "categorySlug": "dog-food"
        }
      ],
      "attributes": [
        {
          "attributeName": "Weight",
          "attributeValue": "1kg",
          "numericValue": 1.0
        }
      ],
      "averageRating": 4.5,
      "reviewCount": 32
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalRecords": 150,
  "totalPages": 8
}
```

---

### GET /api/products/{id}
Get product by ID with full details.

**Path Parameters:**
- `id` (int, required): Product ID

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Royal Canin Adult Dog Food",
  "slug": "royal-canin-adult-dog-food",
  "sku": "RC-DOG-001",
  "brandId": 1,
  "brand": {
    "id": 1,
    "name": "Royal Canin",
    "slug": "royal-canin",
    "logoUrl": "https://cdn.example.com/brands/royal-canin.png"
  },
  "description": "Premium dog food for adult dogs...",
  "price": 250000,
  "isFeatured": true,
  "soldCount": 150,
  "createdAt": "2025-01-15T10:30:00Z",
  "publishedAt": "2025-01-15T10:30:00Z",
  "inventory": {
    "productId": 1,
    "quantity": 50,
    "reorderLevel": 10
  },
  "images": [
    {
      "id": 1,
      "url": "https://cdn.example.com/images/product1-main.jpg",
      "mediaType": "image",
      "sortOrder": 0,
      "isPrimary": true
    },
    {
      "id": 2,
      "url": "https://cdn.example.com/videos/product1-demo.mp4",
      "mediaType": "video",
      "sortOrder": 1,
      "isPrimary": false
    }
  ],
  "categories": [
    {
      "categoryId": 2,
      "categoryName": "Dog Food",
      "categorySlug": "dog-food",
      "sortOrder": 0
    }
  ],
  "attributes": [
    {
      "attributeValueId": 5,
      "attributeName": "Weight",
      "attributeCode": "weight",
      "value": "1kg",
      "numericValue": 1.0,
      "textValue": null
    }
  ],
  "reviews": [
    {
      "id": 1,
      "userId": "user-123",
      "userName": "John Doe",
      "rating": 5,
      "content": "Great product!",
      "createdAt": "2025-02-10T14:20:00Z"
    }
  ],
  "averageRating": 4.5,
  "reviewCount": 32
}
```

**Response 404 Not Found:**
```json
{
  "error": "Product not found",
  "code": "PRODUCT_NOT_FOUND"
}
```

---

### POST /api/products
Create a new product.

**Request Body:**
```json
{
  "name": "Royal Canin Adult Dog Food",
  "slug": "royal-canin-adult-dog-food",
  "sku": "RC-DOG-001",
  "brandId": 1,
  "description": "Premium dog food for adult dogs",
  "price": 250000,
  "isFeatured": true,
  "publishedAt": "2025-01-15T10:30:00Z",
  "inventory": {
    "quantity": 50,
    "reorderLevel": 10
  },
  "categoryIds": [2, 5],
  "attributeValues": [
    {
      "attributeValueId": 5,
      "numericValue": 1.0
    }
  ]
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "name": "Royal Canin Adult Dog Food",
  "slug": "royal-canin-adult-dog-food",
  "sku": "RC-DOG-001",
  "brandId": 1,
  "description": "Premium dog food for adult dogs",
  "price": 250000,
  "isFeatured": true,
  "soldCount": 0,
  "createdAt": "2025-01-15T10:30:00Z",
  "publishedAt": "2025-01-15T10:30:00Z"
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "name": ["The Name field is required."],
    "price": ["Price must be greater than 0"]
  }
}
```

---

### PUT /api/products/{id}
Update an existing product.

**Path Parameters:**
- `id` (int, required): Product ID

**Request Body:**
```json
{
  "name": "Royal Canin Adult Dog Food - Updated",
  "slug": "royal-canin-adult-dog-food",
  "sku": "RC-DOG-001",
  "brandId": 1,
  "description": "Premium dog food for adult dogs - New formula",
  "price": 275000,
  "isFeatured": true,
  "publishedAt": "2025-01-15T10:30:00Z"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Royal Canin Adult Dog Food - Updated",
  "slug": "royal-canin-adult-dog-food",
  "sku": "RC-DOG-001",
  "brandId": 1,
  "description": "Premium dog food for adult dogs - New formula",
  "price": 275000,
  "isFeatured": true,
  "soldCount": 150,
  "createdAt": "2025-01-15T10:30:00Z",
  "publishedAt": "2025-01-15T10:30:00Z"
}
```

**Response 404 Not Found:**
```json
{
  "error": "Product not found",
  "code": "PRODUCT_NOT_FOUND"
}
```

---

### DELETE /api/products/{id}
Delete a product.

**Path Parameters:**
- `id` (int, required): Product ID

**Response 204 No Content**

**Response 404 Not Found:**
```json
{
  "error": "Product not found",
  "code": "PRODUCT_NOT_FOUND"
}
```

**Response 409 Conflict:**
```json
{
  "error": "Cannot delete product with existing orders",
  "code": "PRODUCT_HAS_DEPENDENCIES"
}
```

---

### GET /api/products/slug/{slug}
Get product by slug.

**Path Parameters:**
- `slug` (string, required): Product slug

**Response 200 OK:** (Same as GET /api/products/{id})

---

## 2. Brand Management

### GET /api/brands
Get all brands.

**Query Parameters:**
- `search` (string, optional): Search by name
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 50)

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Royal Canin",
      "slug": "royal-canin",
      "logoUrl": "https://cdn.example.com/brands/royal-canin.png",
      "productCount": 45
    },
    {
      "id": 2,
      "name": "Whiskas",
      "slug": "whiskas",
      "logoUrl": "https://cdn.example.com/brands/whiskas.png",
      "productCount": 32
    }
  ],
  "pageNumber": 1,
  "pageSize": 50,
  "totalRecords": 25,
  "totalPages": 1
}
```

---

### GET /api/brands/{id}
Get brand by ID with products.

**Path Parameters:**
- `id` (int, required): Brand ID

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Royal Canin",
  "slug": "royal-canin",
  "logoUrl": "https://cdn.example.com/brands/royal-canin.png",
  "products": [
    {
      "id": 1,
      "name": "Royal Canin Adult Dog Food",
      "slug": "royal-canin-adult-dog-food",
      "price": 250000,
      "primaryImageUrl": "https://cdn.example.com/images/product1-main.jpg"
    }
  ]
}
```

**Response 404 Not Found:**
```json
{
  "error": "Brand not found",
  "code": "BRAND_NOT_FOUND"
}
```

---

### POST /api/brands
Create a new brand.

**Request Body:**
```json
{
  "name": "Royal Canin",
  "slug": "royal-canin",
  "logoUrl": "https://cdn.example.com/brands/royal-canin.png"
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "name": "Royal Canin",
  "slug": "royal-canin",
  "logoUrl": "https://cdn.example.com/brands/royal-canin.png"
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "name": ["The Name field is required."],
    "slug": ["Slug already exists."]
  }
}
```

---

### PUT /api/brands/{id}
Update a brand.

**Path Parameters:**
- `id` (int, required): Brand ID

**Request Body:**
```json
{
  "name": "Royal Canin Updated",
  "slug": "royal-canin",
  "logoUrl": "https://cdn.example.com/brands/royal-canin-new.png"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Royal Canin Updated",
  "slug": "royal-canin",
  "logoUrl": "https://cdn.example.com/brands/royal-canin-new.png"
}
```

**Response 404 Not Found:**
```json
{
  "error": "Brand not found",
  "code": "BRAND_NOT_FOUND"
}
```

---

### DELETE /api/brands/{id}
Delete a brand.

**Path Parameters:**
- `id` (int, required): Brand ID

**Response 204 No Content**

**Response 409 Conflict:**
```json
{
  "error": "Cannot delete brand with existing products",
  "code": "BRAND_HAS_PRODUCTS"
}
```

---

## 3. Category Management

### GET /api/categories
Get all categories (hierarchical tree structure).

**Query Parameters:**
- `includeInactive` (bool, optional, default: false)
- `parentId` (int?, optional): Filter by parent category
- `showInMenu` (bool, optional): Filter menu categories

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Dogs",
      "slug": "dogs",
      "isActive": true,
      "parentId": null,
      "menuOrder": 1,
      "showInMenu": true,
      "icon": "dog-icon",
      "children": [
        {
          "id": 2,
          "name": "Dog Food",
          "slug": "dog-food",
          "isActive": true,
          "parentId": 1,
          "menuOrder": 1,
          "showInMenu": true,
          "icon": null,
          "children": [],
          "productCount": 45
        }
      ],
      "productCount": 120
    }
  ]
}
```

---

### GET /api/categories/{id}
Get category by ID with details.

**Path Parameters:**
- `id` (int, required): Category ID

**Response 200 OK:**
```json
{
  "id": 2,
  "name": "Dog Food",
  "slug": "dog-food",
  "isActive": true,
  "parentId": 1,
  "parent": {
    "id": 1,
    "name": "Dogs",
    "slug": "dogs"
  },
  "menuOrder": 1,
  "showInMenu": true,
  "icon": null,
  "children": [],
  "attributes": [
    {
      "attributeDefinitionId": 1,
      "attributeName": "Weight",
      "attributeCode": "weight",
      "sortOrder": 1,
      "isVisible": true
    }
  ],
  "productCount": 45
}
```

**Response 404 Not Found:**
```json
{
  "error": "Category not found",
  "code": "CATEGORY_NOT_FOUND"
}
```

---

### POST /api/categories
Create a new category.

**Request Body:**
```json
{
  "name": "Dog Food",
  "slug": "dog-food",
  "isActive": true,
  "parentId": 1,
  "menuOrder": 1,
  "showInMenu": true,
  "icon": "food-icon"
}
```

**Response 201 Created:**
```json
{
  "id": 2,
  "name": "Dog Food",
  "slug": "dog-food",
  "isActive": true,
  "parentId": 1,
  "menuOrder": 1,
  "showInMenu": true,
  "icon": "food-icon"
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "name": ["The Name field is required."],
    "slug": ["Slug already exists."],
    "parentId": ["Parent category does not exist."]
  }
}
```

---

### PUT /api/categories/{id}
Update a category.

**Path Parameters:**
- `id` (int, required): Category ID

**Request Body:**
```json
{
  "name": "Dog Food & Treats",
  "slug": "dog-food-treats",
  "isActive": true,
  "parentId": 1,
  "menuOrder": 1,
  "showInMenu": true,
  "icon": "food-icon"
}
```

**Response 200 OK:**
```json
{
  "id": 2,
  "name": "Dog Food & Treats",
  "slug": "dog-food-treats",
  "isActive": true,
  "parentId": 1,
  "menuOrder": 1,
  "showInMenu": true,
  "icon": "food-icon"
}
```

---

### DELETE /api/categories/{id}
Delete a category.

**Path Parameters:**
- `id` (int, required): Category ID

**Response 204 No Content**

**Response 409 Conflict:**
```json
{
  "error": "Cannot delete category with products or sub-categories",
  "code": "CATEGORY_HAS_DEPENDENCIES"
}
```

---

### POST /api/categories/{id}/attributes
Assign attributes to category.

**Path Parameters:**
- `id` (int, required): Category ID

**Request Body:**
```json
{
  "attributes": [
    {
      "attributeDefinitionId": 1,
      "sortOrder": 1,
      "isVisible": true
    },
    {
      "attributeDefinitionId": 2,
      "sortOrder": 2,
      "isVisible": true
    }
  ]
}
```

**Response 200 OK:**
```json
{
  "categoryId": 2,
  "assignedAttributes": [
    {
      "attributeDefinitionId": 1,
      "attributeName": "Weight",
      "sortOrder": 1,
      "isVisible": true
    },
    {
      "attributeDefinitionId": 2,
      "attributeName": "Flavor",
      "sortOrder": 2,
      "isVisible": true
    }
  ]
}
```

---

## 4. Product Images

### GET /api/products/{productId}/images
Get all images for a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "productId": 1,
      "url": "https://cdn.example.com/images/product1-main.jpg",
      "mediaType": "image",
      "sortOrder": 0,
      "isPrimary": true
    },
    {
      "id": 2,
      "productId": 1,
      "url": "https://cdn.example.com/videos/product1-demo.mp4",
      "mediaType": "video",
      "sortOrder": 1,
      "isPrimary": false
    }
  ]
}
```

---

### POST /api/products/{productId}/images
Add an image to a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Request Body:**
```json
{
  "url": "https://cdn.example.com/images/product1-side.jpg",
  "mediaType": "image",
  "sortOrder": 2,
  "isPrimary": false
}
```

**Response 201 Created:**
```json
{
  "id": 3,
  "productId": 1,
  "url": "https://cdn.example.com/images/product1-side.jpg",
  "mediaType": "image",
  "sortOrder": 2,
  "isPrimary": false
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "url": ["The Url field is required."],
    "mediaType": ["MediaType must be 'image' or 'video'."]
  }
}
```

---

### PUT /api/products/{productId}/images/{id}
Update a product image.

**Path Parameters:**
- `productId` (int, required): Product ID
- `id` (int, required): Image ID

**Request Body:**
```json
{
  "url": "https://cdn.example.com/images/product1-side-updated.jpg",
  "mediaType": "image",
  "sortOrder": 1,
  "isPrimary": false
}
```

**Response 200 OK:**
```json
{
  "id": 3,
  "productId": 1,
  "url": "https://cdn.example.com/images/product1-side-updated.jpg",
  "mediaType": "image",
  "sortOrder": 1,
  "isPrimary": false
}
```

---

### DELETE /api/products/{productId}/images/{id}
Delete a product image.

**Path Parameters:**
- `productId` (int, required): Product ID
- `id` (int, required): Image ID

**Response 204 No Content**

**Response 404 Not Found:**
```json
{
  "error": "Image not found",
  "code": "IMAGE_NOT_FOUND"
}
```

---

### PUT /api/products/{productId}/images/{id}/set-primary
Set an image as primary.

**Path Parameters:**
- `productId` (int, required): Product ID
- `id` (int, required): Image ID

**Response 200 OK:**
```json
{
  "message": "Primary image updated successfully",
  "imageId": 3
}
```

---

## 5. Inventory Management

### GET /api/inventory/{productId}
Get inventory for a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Response 200 OK:**
```json
{
  "productId": 1,
  "productName": "Royal Canin Adult Dog Food",
  "quantity": 50,
  "reorderLevel": 10,
  "needsReorder": false
}
```

**Response 404 Not Found:**
```json
{
  "error": "Inventory not found",
  "code": "INVENTORY_NOT_FOUND"
}
```

---

### PUT /api/inventory/{productId}
Update inventory for a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Request Body:**
```json
{
  "quantity": 75,
  "reorderLevel": 15
}
```

**Response 200 OK:**
```json
{
  "productId": 1,
  "quantity": 75,
  "reorderLevel": 15,
  "needsReorder": false
}
```

---

### POST /api/inventory/{productId}/adjust
Adjust inventory (add or subtract quantity).

**Path Parameters:**
- `productId` (int, required): Product ID

**Request Body:**
```json
{
  "adjustment": -5,
  "reason": "Sale",
  "note": "Order #12345"
}
```

**Response 200 OK:**
```json
{
  "productId": 1,
  "previousQuantity": 75,
  "adjustment": -5,
  "newQuantity": 70,
  "reorderLevel": 15
}
```

---

### GET /api/inventory/low-stock
Get products with low stock (below reorder level).

**Query Parameters:**
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 50)

**Response 200 OK:**
```json
{
  "data": [
    {
      "productId": 5,
      "productName": "Cat Litter Premium",
      "sku": "CL-001",
      "quantity": 8,
      "reorderLevel": 20,
      "deficit": 12
    }
  ],
  "pageNumber": 1,
  "pageSize": 50,
  "totalRecords": 5,
  "totalPages": 1
}
```

---

## 6. Attribute System

### 6.1 Attribute Definitions

### GET /api/attribute-definitions
Get all attribute definitions.

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Weight",
      "code": "weight",
      "dataType": "number",
      "isFilterable": true,
      "valueCount": 15
    },
    {
      "id": 2,
      "name": "Flavor",
      "code": "flavor",
      "dataType": "text",
      "isFilterable": true,
      "valueCount": 8
    }
  ]
}
```

---

### GET /api/attribute-definitions/{id}
Get attribute definition by ID with values.

**Path Parameters:**
- `id` (int, required): Attribute Definition ID

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Weight",
  "code": "weight",
  "dataType": "number",
  "isFilterable": true,
  "values": [
    {
      "id": 1,
      "value": "1kg",
      "code": "1kg"
    },
    {
      "id": 2,
      "value": "2kg",
      "code": "2kg"
    }
  ]
}
```

---

### POST /api/attribute-definitions
Create an attribute definition.

**Request Body:**
```json
{
  "name": "Weight",
  "code": "weight",
  "dataType": "number",
  "isFilterable": true
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "name": "Weight",
  "code": "weight",
  "dataType": "number",
  "isFilterable": true
}
```

---

### PUT /api/attribute-definitions/{id}
Update an attribute definition.

**Path Parameters:**
- `id` (int, required): Attribute Definition ID

**Request Body:**
```json
{
  "name": "Product Weight",
  "code": "weight",
  "dataType": "number",
  "isFilterable": true
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Product Weight",
  "code": "weight",
  "dataType": "number",
  "isFilterable": true
}
```

---

### DELETE /api/attribute-definitions/{id}
Delete an attribute definition.

**Path Parameters:**
- `id` (int, required): Attribute Definition ID

**Response 204 No Content**

---

### 6.2 Attribute Values

### GET /api/attribute-definitions/{definitionId}/values
Get all values for an attribute definition.

**Path Parameters:**
- `definitionId` (int, required): Attribute Definition ID

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "attributeDefinitionId": 1,
      "value": "1kg",
      "code": "1kg",
      "productCount": 25
    },
    {
      "id": 2,
      "attributeDefinitionId": 1,
      "value": "2kg",
      "code": "2kg",
      "productCount": 18
    }
  ]
}
```

---

### POST /api/attribute-definitions/{definitionId}/values
Create an attribute value.

**Path Parameters:**
- `definitionId` (int, required): Attribute Definition ID

**Request Body:**
```json
{
  "value": "5kg",
  "code": "5kg"
}
```

**Response 201 Created:**
```json
{
  "id": 3,
  "attributeDefinitionId": 1,
  "value": "5kg",
  "code": "5kg"
}
```

---

### PUT /api/attribute-values/{id}
Update an attribute value.

**Path Parameters:**
- `id` (int, required): Attribute Value ID

**Request Body:**
```json
{
  "value": "5.0kg",
  "code": "5kg"
}
```

**Response 200 OK:**
```json
{
  "id": 3,
  "attributeDefinitionId": 1,
  "value": "5.0kg",
  "code": "5kg"
}
```

---

### DELETE /api/attribute-values/{id}
Delete an attribute value.

**Path Parameters:**
- `id` (int, required): Attribute Value ID

**Response 204 No Content**

---

### 6.3 Product Attributes

### POST /api/products/{productId}/attributes
Assign attributes to a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Request Body:**
```json
{
  "attributes": [
    {
      "attributeValueId": 1,
      "numericValue": 1.0,
      "textValue": null
    },
    {
      "attributeValueId": 5,
      "numericValue": null,
      "textValue": "Chicken"
    }
  ]
}
```

**Response 200 OK:**
```json
{
  "productId": 1,
  "attributes": [
    {
      "attributeValueId": 1,
      "attributeName": "Weight",
      "value": "1kg",
      "numericValue": 1.0,
      "textValue": null
    },
    {
      "attributeValueId": 5,
      "attributeName": "Flavor",
      "value": "Chicken",
      "numericValue": null,
      "textValue": "Chicken"
    }
  ]
}
```

---

### DELETE /api/products/{productId}/attributes/{attributeValueId}
Remove an attribute from a product.

**Path Parameters:**
- `productId` (int, required): Product ID
- `attributeValueId` (int, required): Attribute Value ID

**Response 204 No Content**

---

## 7. Order Management

### GET /api/orders
Get all orders with filtering.

**Query Parameters:**
- `customerId` (string, optional): Filter by customer
- `status` (string, optional): Filter by status (Pending|Processing|Shipped|Delivered|Cancelled)
- `paymentStatus` (string, optional): Filter by payment status
- `fromDate` (datetime, optional): Filter from date
- `toDate` (datetime, optional): Filter to date
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "customerId": "user-123",
      "customerName": "John Doe",
      "customerEmail": "john@example.com",
      "status": "Processing",
      "paymentMethod": "VNPay",
      "paymentStatus": "Paid",
      "shippingAddress": "123 Main St, Hanoi, Vietnam",
      "createdAt": "2025-02-15T10:30:00Z",
      "deliveryDate": null,
      "total": 750000,
      "itemCount": 3
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalRecords": 150,
  "totalPages": 8
}
```

---

### GET /api/orders/{id}
Get order by ID with full details.

**Path Parameters:**
- `id` (int, required): Order ID

**Response 200 OK:**
```json
{
  "id": 1,
  "customerId": "user-123",
  "customer": {
    "id": "user-123",
    "email": "john@example.com",
    "fullName": "John Doe",
    "phone": "+84123456789"
  },
  "status": "Processing",
  "paymentMethod": "VNPay",
  "paymentStatus": "Paid",
  "shippingAddress": "123 Main St, Hanoi, Vietnam",
  "createdAt": "2025-02-15T10:30:00Z",
  "deliveryDate": null,
  "total": 750000,
  "items": [
    {
      "id": 1,
      "orderId": 1,
      "productId": 1,
      "productName": "Royal Canin Adult Dog Food",
      "productSku": "RC-DOG-001",
      "quantity": 2,
      "unitPrice": 250000,
      "lineTotal": 500000
    },
    {
      "id": 2,
      "orderId": 1,
      "productId": 5,
      "productName": "Cat Litter Premium",
      "productSku": "CL-001",
      "quantity": 1,
      "unitPrice": 250000,
      "lineTotal": 250000
    }
  ]
}
```

**Response 404 Not Found:**
```json
{
  "error": "Order not found",
  "code": "ORDER_NOT_FOUND"
}
```

---

### POST /api/orders
Create a new order.

**Request Body:**
```json
{
  "customerId": "user-123",
  "paymentMethod": "VNPay",
  "shippingAddress": "123 Main St, Hanoi, Vietnam",
  "items": [
    {
      "productId": 1,
      "quantity": 2,
      "unitPrice": 250000
    },
    {
      "productId": 5,
      "quantity": 1,
      "unitPrice": 250000
    }
  ]
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "customerId": "user-123",
  "status": "Pending",
  "paymentMethod": "VNPay",
  "paymentStatus": "Unpaid",
  "shippingAddress": "123 Main St, Hanoi, Vietnam",
  "createdAt": "2025-02-15T10:30:00Z",
  "deliveryDate": null,
  "total": 750000,
  "items": [
    {
      "id": 1,
      "productId": 1,
      "quantity": 2,
      "unitPrice": 250000,
      "lineTotal": 500000
    },
    {
      "id": 2,
      "productId": 5,
      "quantity": 1,
      "unitPrice": 250000,
      "lineTotal": 250000
    }
  ]
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "items": ["Order must contain at least one item."],
    "items[0].productId": ["Product not found or out of stock."]
  }
}
```

---

### PUT /api/orders/{id}/status
Update order status.

**Path Parameters:**
- `id` (int, required): Order ID

**Request Body:**
```json
{
  "status": "Shipped",
  "note": "Order shipped via Express Delivery"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "status": "Shipped",
  "updatedAt": "2025-02-16T14:20:00Z"
}
```

---

### PUT /api/orders/{id}/payment-status
Update payment status.

**Path Parameters:**
- `id` (int, required): Order ID

**Request Body:**
```json
{
  "paymentStatus": "Paid",
  "transactionId": "VNP-123456789"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "paymentStatus": "Paid",
  "updatedAt": "2025-02-16T14:20:00Z"
}
```

---

### DELETE /api/orders/{id}
Cancel an order (soft delete or status change).

**Path Parameters:**
- `id` (int, required): Order ID

**Response 200 OK:**
```json
{
  "id": 1,
  "status": "Cancelled",
  "message": "Order cancelled successfully"
}
```

**Response 400 Bad Request:**
```json
{
  "error": "Cannot cancel order that has been shipped",
  "code": "INVALID_ORDER_STATUS"
}
```

---

### GET /api/orders/customer/{customerId}
Get orders for a specific customer.

**Path Parameters:**
- `customerId` (string, required): Customer ID

**Query Parameters:**
- `status` (string, optional)
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)

**Response 200 OK:** (Same structure as GET /api/orders)

---

## 8. Review System

### GET /api/reviews/product/{productId}
Get all reviews for a product.

**Path Parameters:**
- `productId` (int, required): Product ID

**Query Parameters:**
- `rating` (int, optional): Filter by rating (1-5)
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)
- `sortBy` (string, optional): rating|createdAt

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "productId": 1,
      "userId": "user-123",
      "userName": "John Doe",
      "userEmail": "john@example.com",
      "rating": 5,
      "content": "Excellent product! My dog loves it.",
      "createdAt": "2025-02-10T14:20:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalRecords": 32,
  "totalPages": 2,
  "averageRating": 4.5
}
```

---

### GET /api/reviews/{id}
Get review by ID.

**Path Parameters:**
- `id` (int, required): Review ID

**Response 200 OK:**
```json
{
  "id": 1,
  "productId": 1,
  "product": {
    "id": 1,
    "name": "Royal Canin Adult Dog Food",
    "slug": "royal-canin-adult-dog-food"
  },
  "userId": "user-123",
  "user": {
    "id": "user-123",
    "email": "john@example.com",
    "fullName": "John Doe"
  },
  "rating": 5,
  "content": "Excellent product! My dog loves it.",
  "createdAt": "2025-02-10T14:20:00Z"
}
```

**Response 404 Not Found:**
```json
{
  "error": "Review not found",
  "code": "REVIEW_NOT_FOUND"
}
```

---

### POST /api/reviews
Create a new review.

**Request Body:**
```json
{
  "productId": 1,
  "userId": "user-123",
  "rating": 5,
  "content": "Excellent product! My dog loves it."
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "productId": 1,
  "userId": "user-123",
  "rating": 5,
  "content": "Excellent product! My dog loves it.",
  "createdAt": "2025-02-10T14:20:00Z"
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "rating": ["Rating must be between 1 and 5."],
    "productId": ["Product not found."],
    "userId": ["User has not purchased this product."]
  }
}
```

---

### PUT /api/reviews/{id}
Update a review.

**Path Parameters:**
- `id` (int, required): Review ID

**Request Body:**
```json
{
  "rating": 4,
  "content": "Good product, but could be better."
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "productId": 1,
  "userId": "user-123",
  "rating": 4,
  "content": "Good product, but could be better.",
  "createdAt": "2025-02-10T14:20:00Z"
}
```

---

### DELETE /api/reviews/{id}
Delete a review.

**Path Parameters:**
- `id` (int, required): Review ID

**Response 204 No Content**

**Response 403 Forbidden:**
```json
{
  "error": "You can only delete your own reviews",
  "code": "UNAUTHORIZED"
}
```

---

### GET /api/reviews/user/{userId}
Get all reviews by a user.

**Path Parameters:**
- `userId` (string, required): User ID

**Query Parameters:**
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)

**Response 200 OK:** (Same structure as GET /api/reviews/product/{productId})

---

## 9. Wishlist

### GET /api/wishlist/{userId}
Get wishlist for a user.

**Path Parameters:**
- `userId` (string, required): User ID

**Response 200 OK:**
```json
{
  "userId": "user-123",
  "items": [
    {
      "userId": "user-123",
      "productId": 10,
      "product": {
        "id": 10,
        "name": "Premium Cat Food",
        "slug": "premium-cat-food",
        "price": 180000,
        "primaryImageUrl": "https://cdn.example.com/images/cat-food.jpg",
        "inStock": true
      },
      "createdAt": "2025-02-12T09:15:00Z"
    }
  ],
  "totalItems": 5
}
```

---

### POST /api/wishlist
Add item to wishlist.

**Request Body:**
```json
{
  "userId": "user-123",
  "productId": 10
}
```

**Response 201 Created:**
```json
{
  "userId": "user-123",
  "productId": 10,
  "createdAt": "2025-02-12T09:15:00Z",
  "message": "Product added to wishlist"
}
```

**Response 400 Bad Request:**
```json
{
  "error": "Product already in wishlist",
  "code": "DUPLICATE_WISHLIST_ITEM"
}
```

---

### DELETE /api/wishlist/{userId}/{productId}
Remove item from wishlist.

**Path Parameters:**
- `userId` (string, required): User ID
- `productId` (int, required): Product ID

**Response 204 No Content**

**Response 404 Not Found:**
```json
{
  "error": "Wishlist item not found",
  "code": "WISHLIST_ITEM_NOT_FOUND"
}
```

---

### DELETE /api/wishlist/{userId}/clear
Clear all items from user's wishlist.

**Path Parameters:**
- `userId` (string, required): User ID

**Response 200 OK:**
```json
{
  "message": "Wishlist cleared successfully",
  "deletedCount": 5
}
```

---

## 10. Service Booking

### 10.1 Services

### GET /api/services
Get all services.

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Pet Hotel",
      "description": "Comfortable accommodation for your pets",
      "priceType": "PerDay",
      "packages": [
        {
          "id": 1,
          "name": "Standard",
          "pricePerDay": 100000
        },
        {
          "id": 2,
          "name": "VIP",
          "pricePerDay": 200000
        }
      ]
    },
    {
      "id": 2,
      "name": "Pet Grooming",
      "description": "Professional grooming services",
      "priceType": "Fixed",
      "packages": [
        {
          "id": 3,
          "name": "Basic",
          "pricePerDay": 150000
        }
      ]
    }
  ]
}
```

---

### GET /api/services/{id}
Get service by ID.

**Path Parameters:**
- `id` (int, required): Service ID

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Pet Hotel",
  "description": "Comfortable accommodation for your pets",
  "priceType": "PerDay",
  "packages": [
    {
      "id": 1,
      "serviceId": 1,
      "name": "Standard",
      "pricePerDay": 100000,
      "description": "Standard room with basic amenities"
    },
    {
      "id": 2,
      "serviceId": 1,
      "name": "VIP",
      "pricePerDay": 200000,
      "description": "Luxury room with premium amenities"
    }
  ]
}
```

---

### POST /api/services
Create a new service.

**Request Body:**
```json
{
  "name": "Pet Hotel",
  "description": "Comfortable accommodation for your pets",
  "priceType": "PerDay"
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "name": "Pet Hotel",
  "description": "Comfortable accommodation for your pets",
  "priceType": "PerDay"
}
```

---

### PUT /api/services/{id}
Update a service.

**Path Parameters:**
- `id` (int, required): Service ID

**Request Body:**
```json
{
  "name": "Pet Hotel & Spa",
  "description": "Comfortable accommodation with spa services",
  "priceType": "PerDay"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Pet Hotel & Spa",
  "description": "Comfortable accommodation with spa services",
  "priceType": "PerDay"
}
```

---

### DELETE /api/services/{id}
Delete a service.

**Path Parameters:**
- `id` (int, required): Service ID

**Response 204 No Content**

---

### 10.2 Service Packages

### POST /api/services/{serviceId}/packages
Create a service package.

**Path Parameters:**
- `serviceId` (int, required): Service ID

**Request Body:**
```json
{
  "name": "VIP",
  "pricePerDay": 200000,
  "description": "Luxury room with premium amenities"
}
```

**Response 201 Created:**
```json
{
  "id": 2,
  "serviceId": 1,
  "name": "VIP",
  "pricePerDay": 200000,
  "description": "Luxury room with premium amenities"
}
```

---

### PUT /api/service-packages/{id}
Update a service package.

**Path Parameters:**
- `id` (int, required): Service Package ID

**Request Body:**
```json
{
  "name": "VVIP",
  "pricePerDay": 300000,
  "description": "Ultra-luxury room"
}
```

**Response 200 OK:**
```json
{
  "id": 2,
  "serviceId": 1,
  "name": "VVIP",
  "pricePerDay": 300000,
  "description": "Ultra-luxury room"
}
```

---

### DELETE /api/service-packages/{id}
Delete a service package.

**Path Parameters:**
- `id` (int, required): Service Package ID

**Response 204 No Content**

---

### 10.3 Service Bookings

### GET /api/service-bookings
Get all service bookings.

**Query Parameters:**
- `customerId` (string, optional): Filter by customer
- `serviceId` (int, optional): Filter by service
- `status` (string, optional): Filter by status
- `fromDate` (datetime, optional)
- `toDate` (datetime, optional)
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 20)

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "servicePackageId": 2,
      "servicePackageName": "VIP",
      "serviceName": "Pet Hotel",
      "customerId": "user-123",
      "customerName": "John Doe",
      "fromDate": "2025-03-01T00:00:00Z",
      "toDate": "2025-03-05T00:00:00Z",
      "totalPrice": 800000,
      "status": "Confirmed",
      "note": "Small dog, friendly"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalRecords": 45,
  "totalPages": 3
}
```

---

### GET /api/service-bookings/{id}
Get service booking by ID.

**Path Parameters:**
- `id` (int, required): Service Booking ID

**Response 200 OK:**
```json
{
  "id": 1,
  "servicePackageId": 2,
  "servicePackage": {
    "id": 2,
    "serviceId": 1,
    "serviceName": "Pet Hotel",
    "name": "VIP",
    "pricePerDay": 200000,
    "description": "Luxury room with premium amenities"
  },
  "customerId": "user-123",
  "customer": {
    "id": "user-123",
    "email": "john@example.com",
    "fullName": "John Doe",
    "phone": "+84123456789"
  },
  "fromDate": "2025-03-01T00:00:00Z",
  "toDate": "2025-03-05T00:00:00Z",
  "totalPrice": 800000,
  "status": "Confirmed",
  "note": "Small dog, friendly"
}
```

---

### POST /api/service-bookings
Create a new service booking.

**Request Body:**
```json
{
  "servicePackageId": 2,
  "customerId": "user-123",
  "fromDate": "2025-03-01T00:00:00Z",
  "toDate": "2025-03-05T00:00:00Z",
  "note": "Small dog, friendly"
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "servicePackageId": 2,
  "customerId": "user-123",
  "fromDate": "2025-03-01T00:00:00Z",
  "toDate": "2025-03-05T00:00:00Z",
  "totalPrice": 800000,
  "status": "Pending",
  "note": "Small dog, friendly"
}
```

**Response 400 Bad Request:**
```json
{
  "errors": {
    "fromDate": ["From date must be in the future."],
    "toDate": ["To date must be after from date."],
    "servicePackageId": ["Service package not found."]
  }
}
```

---

### PUT /api/service-bookings/{id}/status
Update service booking status.

**Path Parameters:**
- `id` (int, required): Service Booking ID

**Request Body:**
```json
{
  "status": "Confirmed",
  "note": "Booking confirmed"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "status": "Confirmed",
  "updatedAt": "2025-02-20T10:00:00Z"
}
```

---

### DELETE /api/service-bookings/{id}
Cancel a service booking.

**Path Parameters:**
- `id` (int, required): Service Booking ID

**Response 200 OK:**
```json
{
  "id": 1,
  "status": "Cancelled",
  "message": "Service booking cancelled successfully"
}
```

---

## 11. Newsletter

### GET /api/newsletter/subscribers
Get all newsletter subscribers.

**Query Parameters:**
- `isConfirmed` (bool, optional): Filter by confirmation status
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 50)

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "email": "subscriber@example.com",
      "isConfirmed": true,
      "createdAt": "2025-01-20T08:30:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 50,
  "totalRecords": 250,
  "totalPages": 5
}
```

---

### POST /api/newsletter/subscribe
Subscribe to newsletter.

**Request Body:**
```json
{
  "email": "subscriber@example.com"
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "email": "subscriber@example.com",
  "isConfirmed": false,
  "createdAt": "2025-01-20T08:30:00Z",
  "message": "Subscription successful. Please check your email to confirm."
}
```

**Response 400 Bad Request:**
```json
{
  "error": "Email already subscribed",
  "code": "DUPLICATE_SUBSCRIPTION"
}
```

---

### PUT /api/newsletter/confirm/{id}
Confirm newsletter subscription.

**Path Parameters:**
- `id` (int, required): Subscriber ID

**Request Body:**
```json
{
  "confirmationToken": "abc123xyz"
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "email": "subscriber@example.com",
  "isConfirmed": true,
  "message": "Subscription confirmed successfully"
}
```

---

### DELETE /api/newsletter/unsubscribe/{email}
Unsubscribe from newsletter.

**Path Parameters:**
- `email` (string, required): Subscriber email

**Response 200 OK:**
```json
{
  "message": "Successfully unsubscribed",
  "email": "subscriber@example.com"
}
```

---

## 12. Pages (CMS)

### GET /api/pages
Get all pages.

**Query Parameters:**
- `isPublished` (bool, optional): Filter by publish status
- `pageNumber` (int, optional, default: 1)
- `pageSize` (int, optional, default: 50)

**Response 200 OK:**
```json
{
  "data": [
    {
      "id": 1,
      "title": "About Us",
      "slug": "about-us",
      "isPublished": true
    },
    {
      "id": 2,
      "title": "Privacy Policy",
      "slug": "privacy-policy",
      "isPublished": true
    }
  ],
  "pageNumber": 1,
  "pageSize": 50,
  "totalRecords": 10,
  "totalPages": 1
}
```

---

### GET /api/pages/{id}
Get page by ID.

**Path Parameters:**
- `id` (int, required): Page ID

**Response 200 OK:**
```json
{
  "id": 1,
  "title": "About Us",
  "slug": "about-us",
  "content": "<h1>About Our Pet Shop</h1><p>We are...</p>",
  "isPublished": true
}
```

---

### GET /api/pages/slug/{slug}
Get page by slug.

**Path Parameters:**
- `slug` (string, required): Page slug

**Response 200 OK:** (Same as GET /api/pages/{id})

---

### POST /api/pages
Create a new page.

**Request Body:**
```json
{
  "title": "About Us",
  "slug": "about-us",
  "content": "<h1>About Our Pet Shop</h1><p>We are...</p>",
  "isPublished": true
}
```

**Response 201 Created:**
```json
{
  "id": 1,
  "title": "About Us",
  "slug": "about-us",
  "content": "<h1>About Our Pet Shop</h1><p>We are...</p>",
  "isPublished": true
}
```

---

### PUT /api/pages/{id}
Update a page.

**Path Parameters:**
- `id` (int, required): Page ID

**Request Body:**
```json
{
  "title": "About Us - Updated",
  "slug": "about-us",
  "content": "<h1>About Our Pet Shop</h1><p>Updated content...</p>",
  "isPublished": true
}
```

**Response 200 OK:**
```json
{
  "id": 1,
  "title": "About Us - Updated",
  "slug": "about-us",
  "content": "<h1>About Our Pet Shop</h1><p>Updated content...</p>",
  "isPublished": true
}
```

---

### DELETE /api/pages/{id}
Delete a page.

**Path Parameters:**
- `id` (int, required): Page ID

**Response 204 No Content**

---

## 13. User Profile

### GET /api/profile/{userId}
Get user profile.

**Path Parameters:**
- `userId` (string, required): User ID

**Response 200 OK:**
```json
{
  "userId": "user-123",
  "email": "john@example.com",
  "fullName": "John Doe",
  "phone": "+84123456789",
  "address": "123 Main St, Hanoi, Vietnam"
}
```

**Response 404 Not Found:**
```json
{
  "error": "Profile not found",
  "code": "PROFILE_NOT_FOUND"
}
```

---

### POST /api/profile
Create user profile.

**Request Body:**
```json
{
  "userId": "user-123",
  "fullName": "John Doe",
  "phone": "+84123456789",
  "address": "123 Main St, Hanoi, Vietnam"
}
```

**Response 201 Created:**
```json
{
  "userId": "user-123",
  "fullName": "John Doe",
  "phone": "+84123456789",
  "address": "123 Main St, Hanoi, Vietnam"
}
```

---

### PUT /api/profile/{userId}
Update user profile.

**Path Parameters:**
- `userId` (string, required): User ID

**Request Body:**
```json
{
  "fullName": "John Doe Updated",
  "phone": "+84987654321",
  "address": "456 New St, Hanoi, Vietnam"
}
```

**Response 200 OK:**
```json
{
  "userId": "user-123",
  "fullName": "John Doe Updated",
  "phone": "+84987654321",
  "address": "456 New St, Hanoi, Vietnam"
}
```

---

### DELETE /api/profile/{userId}
Delete user profile.

**Path Parameters:**
- `userId` (string, required): User ID

**Response 204 No Content**

---

## Common Response Codes

- **200 OK**: Request successful
- **201 Created**: Resource created successfully
- **204 No Content**: Request successful, no content to return
- **400 Bad Request**: Invalid request data
- **401 Unauthorized**: Authentication required
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **409 Conflict**: Resource conflict (e.g., duplicate, dependencies exist)
- **500 Internal Server Error**: Server error

---

## 14. AI Chatbot

### POST /api/chat
Submit a query to the AI chatbot for assistance with products and pet care information.

**Request Body:**
```json
{
  "query": "Cách chăm sóc mèo tại nhà"
}
```

**Response 200 OK:**
```json
{
  "response": "Chúng tôi có nhiều bài viết hữu ích về chăm sóc mèo:\n- Cách tắm và vệ sinh cho mèo\n- Dinh dưỡng và chế độ ăn\n- Nhận biết bệnh và triệu chứng\n\nBạn có thể đọc chi tiết các bài viết này trên trang web của chúng tôi."
}
```

**Response 400 Bad Request:**
```json
{
  "query": [
    "The Query field is required."
  ]
}
```

**Response 500 Internal Server Error:**
```json
{
  "response": "Xin lỗi, đã xảy ra lỗi khi xử lý yêu cầu của bạn."
}
```

---

## Data Type Conventions

- **DateTime**: ISO 8601 format (UTC) - `2025-01-15T10:30:00Z`
- **Decimal**: Number with 2 decimal places for currency
- **MaxLength**: Enforced via data annotations in models
- **Foreign Keys**: Integer IDs for relationships
- **String IDs**: Used for ApplicationUser (ASP.NET Identity)

---

## Pagination Response Format

All paginated endpoints return:

```json
{
  "data": [...],
  "pageNumber": 1,
  "pageSize": 20,
  "totalRecords": 150,
  "totalPages": 8
}
```

---

## Notes

1. **Authentication**: Most endpoints require JWT authentication (not detailed in this spec)
2. **Authorization**: Role-based access control for admin operations
3. **Validation**: All inputs validated using ASP.NET Core model validation
4. **Relationships**: Many-to-many relationships handled via junction tables
5. **Soft Delete**: Consider implementing soft delete for orders and critical data
6. **Caching**: Implement caching for frequently accessed data (categories, brands)
7. **File Upload**: Product images and media should use separate upload endpoints with blob storage
8. **Search**: Consider implementing full-text search for products
9. **Versioning**: API versioning recommended for future changes

---

**End of API Specification**
