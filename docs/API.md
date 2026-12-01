
# DMD Studios — REST API დოკუმენტაცია

## 1. ზოგადი ინფორმაცია

DMD Studios-ის Backend წარმოადგენს REST API-ს, რომელიც უზრუნველყოფს
Frontend აპლიკაციის, ბიზნესლოგიკისა და მონაცემთა ბაზის ურთიერთქმედებას.

API რეალიზებულია ASP.NET Core Web API-ის გამოყენებით.

### 1.1 ტექნოლოგიები

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- ASP.NET Core Identity
- JWT Authentication
- Swagger / OpenAPI

### 1.2 სისტემის მისამართები

#### Development Environment

| კომპონენტი | მისამართი |
|---|---|
| Frontend | http://localhost:4200 |
| Backend | http://localhost:5229 |
| API Base URL | http://localhost:5229/api |
| Swagger UI | http://localhost:5229/swagger/index.html |

#### Production Environment

| კომპონენტი | მისამართი |
|---|---|
| Frontend | https://dmd-studios.onrender.com |
| Backend | https://dmd-studios-api.onrender.com |
| API Base URL | https://dmd-studios-api.onrender.com/api |
| Swagger UI | https://dmd-studios-api.onrender.com/swagger/index.html |
| OpenAPI JSON | https://dmd-studios-api.onrender.com/swagger/v1/swagger.json |
| GitHub | https://github.com/LukaMacharadze/DMD-Studios-2 |

Frontend და Backend განთავსებულია Render-ის
ღრუბლოვან პლატფორმაზე.

Production მონაცემთა ბაზისთვის გამოიყენება Neon PostgreSQL.

Production გარემოში API მოთხოვნები სრულდება HTTPS პროტოკოლის გამოყენებით.

Frontend-ისა და Backend-ის ურთიერთქმედება უზრუნველყოფილია
შესაბამისი CORS კონფიგურაციით.

### 1.3 მონაცემთა გაცვლის ფორმატი

API მონაცემების მიღებისა და დაბრუნებისთვის იყენებს JSON ფორმატს.

Content-Type: application/json

პროდუქტის ფოტოების ატვირთვისთვის გამოიყენება:

Content-Type: multipart/form-data

## 2. ავთენტიფიკაცია და ავტორიზაცია

სისტემაში გამოყენებულია JWT (JSON Web Token) ავთენტიფიკაცია.

წარმატებული რეგისტრაციის ან სისტემაში შესვლის შემდეგ
მომხმარებელი იღებს JWT Token-ს.

დაცულ Endpoint-ზე მოთხოვნის გაგზავნისას გამოიყენება HTTP Header:

    Authorization: Bearer <access_token>

Backend ამოწმებს Token-ს და მომხმარებლის შესაბამის უფლებებს.

მომხმარებლის იდენტიფიკატორი მიიღება JWT Token-ის sub Claim-იდან.

### 2.1 მომხმარებელთა როლები

| როლი | აღწერა |
|---|---|
| Guest | არაავტორიზებული ვიზიტორი |
| Customer | რეგისტრირებული მომხმარებელი |
| Manager | მაღაზიის მენეჯერი |
| Admin | სისტემის ადმინისტრატორი |

Guest არ წარმოადგენს მონაცემთა ბაზაში რეგისტრირებულ როლს.

### 2.2 წვდომის აღნიშვნები

შემდგომ ცხრილებში გამოყენებულია შემდეგი აღნიშვნები:

- Public — ავტორიზაცია არ არის საჭირო.
- Authenticated — ნებისმიერი ავტორიზებული მომხმარებელი.
- Customer — მომხმარებლის როლი.
- Admin / Manager — ადმინისტრატორი ან მენეჯერი.
- Admin — მხოლოდ ადმინისტრატორი.

წვდომის კონტროლი ხორციელდება Backend-ის დონეზე.

## 3. HTTP მეთოდები და სტატუსის კოდები

### 3.1 HTTP მეთოდები

| მეთოდი | დანიშნულება |
|---|---|
| GET | მონაცემების მიღება |
| POST | რესურსის შექმნა ან ოპერაციის შესრულება |
| PUT | რესურსის განახლება |
| PATCH | რესურსის კონკრეტული ნაწილის განახლება |
| DELETE | რესურსის წაშლა |

### 3.2 HTTP სტატუსის კოდები

| კოდი | აღწერა |
|---|---|
| 200 OK | მოთხოვნა წარმატებით შესრულდა |
| 201 Created | რესურსი წარმატებით შეიქმნა |
| 204 No Content | ოპერაცია შესრულდა პასუხის სხეულის გარეშე |
| 400 Bad Request | არასწორი მოთხოვნა ან მონაცემები |
| 401 Unauthorized | ავთენტიფიკაცია აუცილებელია ან Token არასწორია |
| 403 Forbidden | მომხმარებელს არ აქვს შესაბამისი უფლება |
| 404 Not Found | მოთხოვნილი რესურსი ვერ მოიძებნა |
| 409 Conflict | მონაცემთა ან ბიზნესოპერაციის კონფლიქტი |
| 413 Payload Too Large | მოთხოვნის ზომა აღემატება დასაშვებ ზღვარს |
| 500 Internal Server Error | სერვერის შიდა შეცდომა |

კონკრეტული შეცდომის სტატუსი დამოკიდებულია ვალიდაციის,
ბიზნესლოგიკისა და Middleware-ის კონფიგურაციაზე.

## 4. DTO მოდელები

API იყენებს Data Transfer Object (DTO) მოდელებს.

DTO მოდელების გამოყენების მიზნებია:

- მონაცემთა ბაზის Entity მოდელებისგან API-ის გამიჯვნა.
- მოთხოვნისა და პასუხის სტრუქტურის განსაზღვრა.
- კონფიდენციალური მონაცემების დაცვის უზრუნველყოფა.
- Frontend-სა და Backend-ს შორის მონაცემთა გაცვლის გამარტივება.

DTO მოდელები განთავსებულია:

    DmdStudios.Application/DTOs/

დოკუმენტაციაში ველების სახელები წარმოდგენილია JSON-ის
camelCase ფორმატით.

მონაცემთა ძირითადი ტიპებია:

| C# ტიპი | JSON წარმოდგენა |
|---|---|
| int / long | number |
| decimal / double | number |
| string | string |
| bool | boolean |
| Guid | string |
| DateTime / DateTimeOffset | ISO 8601 string |
| List | array |

კითხვის ნიშანი (?) აღნიშნავს nullable ტიპს.

Nullable ტიპი ავტომატურად არ ნიშნავს, რომ ბიზნესლოგიკის
მიხედვით ველის შევსება არასავალდებულოა.

## 5. პაგინაცია, ფილტრაცია და სორტირება

სიის ტიპის Endpoint-ების ნაწილში გამოყენებულია PaginationParams.

პაგინაციის ძირითადი პარამეტრებია:

- pageNumber — გვერდის ნომერი.
- pageSize — გვერდზე ელემენტების რაოდენობა.

ფილტრაციისა და სორტირების პარამეტრები გადაეცემა Query String-ის საშუალებით.

მაგალითი:

    GET /api/products?pageNumber=1&pageSize=12&search=chair&sortBy=newest

სხვადასხვა მოდულს გააჩნია შესაბამისი QueryParams DTO.

პაგინაციის ზუსტი ნაგულისხმევი მნიშვნელობები და შეზღუდვები
განისაზღვრება საერთო PaginationParams მოდელში.

## 6. Authentication API

Controller: AuthController

Base Route: /api/auth

### 6.1 Endpoints

| მეთოდი | Endpoint | წვდომა | წარმატების კოდი |
|---|---|---|---|
| POST | /api/auth/register | Public | 201 |
| POST | /api/auth/login | Public | 200 |
| GET | /api/auth/me | Authenticated | 200 |

### 6.2 RegisterRequest

| ველი | ტიპი |
|---|---|
| firstName | string |
| lastName | string |
| email | string |
| password | string |
| confirmPassword | string |

მოთხოვნის მაგალითი:

    {
      "firstName": "Test",
      "lastName": "Customer",
      "email": "customer@example.com",
      "password": "ExamplePassword123!",
      "confirmPassword": "ExamplePassword123!"
    }

### 6.3 LoginRequest

| ველი | ტიპი |
|---|---|
| email | string |
| password | string |

### 6.4 AuthResponse

- userId: Guid
- firstName: string
- lastName: string
- email: string
- token: string
- expiresAt: DateTime
- roles: string[]

### 6.5 UserDto

- id: Guid
- firstName: string
- lastName: string
- email: string
- isActive: bool
- createdAt: DateTime
- roles: string[]

რეგისტრაციისა და სისტემაში შესვლის Endpoint-ები აბრუნებს AuthResponse-ს.

GET /api/auth/me აბრუნებს UserDto-ს.

სისტემიდან გამოსვლა Frontend-ის დონეზე ხორციელდება
შენახული ავტორიზაციის მონაცემების გასუფთავებით.

## 7. Categories API

Controller: CategoriesController

Base Route: /api/categories

### 7.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/categories | Public | 200 |
| GET | /api/categories/tree | Public | 200 |
| GET | /api/categories/{id} | Public | 200 |
| GET | /api/categories/slug/{slug} | Public | 200 |
| GET | /api/categories/admin | Admin / Manager | 200 |
| GET | /api/categories/admin/tree | Admin / Manager | 200 |
| GET | /api/categories/admin/{id} | Admin / Manager | 200 |
| POST | /api/categories | Admin / Manager | 201 |
| PUT | /api/categories/{id} | Admin / Manager | 200 |
| DELETE | /api/categories/{id} | Admin | 204 |

### 7.2 CreateCategoryRequest / UpdateCategoryRequest

| ველი | ტიპი |
|---|---|
| name | string |
| slug | string |
| description | string? |
| imageUrl | string? |
| parentId | int? |
| isActive | bool |

### 7.3 CategoryDto

- id: int
- name: string
- slug: string
- description: string?
- imageUrl: string?
- parentId: int?
- parentName: string?
- isActive: bool
- createdAt: DateTime

### 7.4 CategoryTreeDto

- id: int
- name: string
- slug: string
- imageUrl: string?
- parentId: int?
- isActive: bool
- children: CategoryTreeDto[]

კატეგორიები მხარს უჭერს იერარქიულ სტრუქტურას.

Public Endpoint-ები განკუთვნილია აქტიური კატეგორიებისთვის,
ხოლო ადმინისტრაციული Endpoint-ები მოიცავს არააქტიურ ჩანაწერებსაც.

## 8. Brands API

Controller: BrandsController

Base Route: /api/brands

### 8.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/brands | Public | 200 |
| GET | /api/brands/{id} | Public | 200 |
| GET | /api/brands/slug/{slug} | Public | 200 |
| GET | /api/brands/admin | Admin / Manager | 200 |
| GET | /api/brands/admin/{id} | Admin / Manager | 200 |
| POST | /api/brands | Admin / Manager | 201 |
| PUT | /api/brands/{id} | Admin / Manager | 200 |
| DELETE | /api/brands/{id} | Admin | 204 |

### 8.2 CreateBrandRequest / UpdateBrandRequest

- name: string
- slug: string
- description: string?
- logoUrl: string?
- isActive: bool

### 8.3 BrandDto

- id: int
- name: string
- slug: string
- description: string?
- logoUrl: string?
- isActive: bool

## 9. Colors API

Controller: ColorsController

Base Route: /api/colors

### 9.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/colors | Public | 200 |
| GET | /api/colors/{id} | Public | 200 |
| GET | /api/colors/admin | Admin / Manager | 200 |
| GET | /api/colors/admin/{id} | Admin / Manager | 200 |
| POST | /api/colors | Admin / Manager | 201 |
| PUT | /api/colors/{id} | Admin / Manager | 200 |
| DELETE | /api/colors/{id} | Admin | 204 |

### 9.2 CreateColorRequest / UpdateColorRequest

- name: string
- hexCode: string
- isActive: bool

მოთხოვნის მაგალითი:

    {
      "name": "Beige",
      "hexCode": "#D8C3A5",
      "isActive": true
    }

### 9.3 ColorDto

- id: int
- name: string
- hexCode: string
- isActive: bool

## 10. Materials API

Controller: MaterialsController

Base Route: /api/materials

### 10.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/materials | Public | 200 |
| GET | /api/materials/{id} | Public | 200 |
| GET | /api/materials/admin | Admin / Manager | 200 |
| GET | /api/materials/admin/{id} | Admin / Manager | 200 |
| POST | /api/materials | Admin / Manager | 201 |
| PUT | /api/materials/{id} | Admin / Manager | 200 |
| DELETE | /api/materials/{id} | Admin | 204 |

### 10.2 CreateMaterialRequest / UpdateMaterialRequest

- name: string
- description: string?
- isActive: bool

### 10.3 MaterialDto

- id: int
- name: string
- description: string?
- isActive: bool

## 11. Products API

Controller: ProductsController

Base Route: /api/products

### 11.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/products | Public | 200 |
| GET | /api/products/{id} | Public | 200 |
| GET | /api/products/slug/{slug} | Public | 200 |
| GET | /api/products/{productId}/availability | Public | 200 |
| GET | /api/products/admin | Admin / Manager | 200 |
| GET | /api/products/admin/{id} | Admin / Manager | 200 |
| POST | /api/products | Admin / Manager | 201 |
| PUT | /api/products/{id} | Admin / Manager | 200 |
| DELETE | /api/products/{id} | Admin | 204 |

### 11.2 ProductQueryParams

| პარამეტრი | ტიპი | დანიშნულება |
|---|---|---|
| pageNumber | int | გვერდის ნომერი |
| pageSize | int | ელემენტების რაოდენობა |
| search | string? | ძიება |
| categoryId | int? | კატეგორია |
| brandId | int? | ბრენდი |
| materialId | int? | მასალა |
| colorId | int? | ფერი |
| minPrice | decimal? | მინიმალური ფასი |
| maxPrice | decimal? | მაქსიმალური ფასი |
| isFeatured | bool? | გამორჩეული პროდუქტები |
| sortBy | string | სორტირება |

sortBy-ის ნაგულისხმევი მნიშვნელობაა newest.

### 11.3 CreateProductRequest / UpdateProductRequest

| ველი | ტიპი |
|---|---|
| name | string |
| slug | string |
| sku | string |
| description | string |
| price | decimal |
| categoryId | int |
| brandId | int? |
| materialId | int? |
| colorId | int? |
| isActive | bool |
| isFeatured | bool |

მოთხოვნის მაგალითი:

    {
      "name": "Modern Armchair",
      "slug": "modern-armchair",
      "sku": "DMD-CHAIR-001",
      "description": "Modern furniture product",
      "price": 450.00,
      "categoryId": 1,
      "brandId": null,
      "materialId": null,
      "colorId": null,
      "isActive": true,
      "isFeatured": false
    }

### 11.4 ProductDto

ძირითადი ინფორმაცია:

- id: int
- name: string
- slug: string
- sku: string
- description: string
- price: decimal

ფასდაკლების ინფორმაცია:

- promotionId: int?
- promotionName: string?
- discountPercentage: decimal
- discountAmount: decimal
- finalPrice: decimal
- hasDiscount: bool

დაკავშირებული მონაცემები:

- categoryId: int
- categoryName: string
- brandId: int?
- brandName: string?
- materialId: int?
- materialName: string?
- colorId: int?
- colorName: string?
- hexCode: string?

დამატებითი ინფორმაცია:

- isActive: bool
- isFeatured: bool
- createdAt: DateTime
- updatedAt: DateTime?
- primaryImageUrl: string?
- images: ProductImageDto[]
- specifications: ProductSpecificationDto[]

### 11.5 ProductAvailabilityDto

- productId: int
- availableQuantity: int
- isInStock: bool
- isLowStock: bool
- isOutOfStock: bool

პროდუქტის ხელმისაწვდომობა მიიღება საწყობის მონაცემებიდან.

ფასდაკლებისა და საბოლოო ფასის გამოთვლა ხორციელდება Backend-ში.

## 12. Product Images API

Controller: ProductImagesController

Base Route: /api/products/{productId}/images

### 12.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/products/{productId}/images | Public | 200 |
| GET | /api/products/{productId}/images/{imageId} | Public | 200 |
| GET | /api/products/{productId}/images/admin | Admin / Manager | 200 |
| GET | /api/products/{productId}/images/admin/{imageId} | Admin / Manager | 200 |
| POST | /api/products/{productId}/images | Admin / Manager | 201 |
| PUT | /api/products/{productId}/images/{imageId} | Admin / Manager | 200 |
| PATCH | /api/products/{productId}/images/{imageId}/primary | Admin / Manager | 200 |
| DELETE | /api/products/{productId}/images/{imageId} | Admin / Manager | 204 |

### 12.2 ფოტოს ატვირთვა

Content-Type: multipart/form-data

| ველი | ტიპი |
|---|---|
| file | binary file |
| altText | string? |
| isPrimary | bool |
| sortOrder | int |

UploadProductImageRequest შეიცავს ფოტოს დამატებით მონაცემებს.

Controller-ის HTTP მოთხოვნისა და Multipart Body-ის
ზომის შეზღუდვა შეადგენს 6 MiB-ს.

ცარიელი ფაილის ატვირთვა დაუშვებელია.

### 12.3 UpdateProductImageRequest

- altText: string?
- isPrimary: bool
- sortOrder: int

### 12.4 ProductImageDto

- id: int
- productId: int
- imageUrl: string
- altText: string?
- isPrimary: bool
- sortOrder: int

პროდუქტს შეიძლება ჰქონდეს რამდენიმე ფოტო.

შესაძლებელია ძირითადი ფოტოს განსაზღვრა და
ფოტოების ჩვენების თანმიმდევრობის მართვა.

## 13. Product Specifications API

Controller: ProductSpecificationsController

Base Route: /api/products/{productId}/specifications

### 13.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/products/{productId}/specifications | Public | 200 |
| GET | /api/products/{productId}/specifications/{specificationId} | Public | 200 |
| GET | /api/products/{productId}/specifications/admin | Admin / Manager | 200 |
| GET | /api/products/{productId}/specifications/admin/{specificationId} | Admin / Manager | 200 |
| POST | /api/products/{productId}/specifications | Admin / Manager | 201 |
| PUT | /api/products/{productId}/specifications/{specificationId} | Admin / Manager | 200 |
| DELETE | /api/products/{productId}/specifications/{specificationId} | Admin / Manager | 204 |

### 13.2 CreateProductSpecificationRequest / UpdateProductSpecificationRequest

- name: string
- value: string
- unit: string?
- sortOrder: int

მოთხოვნის მაგალითი:

    {
      "name": "Width",
      "value": "120",
      "unit": "cm",
      "sortOrder": 1
    }

### 13.3 ProductSpecificationDto

- id: int
- productId: int
- name: string
- value: string
- unit: string?
- sortOrder: int

## 14. Inventories API

Controller: InventoriesController

Base Route: /api/inventories

### 14.1 Endpoints

ყველა Endpoint ხელმისაწვდომია Admin და Manager როლებისთვის.

| მეთოდი | Endpoint | კოდი |
|---|---|---|
| GET | /api/inventories | 200 |
| GET | /api/inventories/{productId} | 200 |
| POST | /api/inventories/{productId}/stock-in | 200 |
| POST | /api/inventories/{productId}/stock-out | 200 |
| POST | /api/inventories/{productId}/adjustment | 200 |
| PUT | /api/inventories/{productId}/minimum-stock | 200 |
| GET | /api/inventories/movements | 200 |

### 14.2 InventoryQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- isLowStock: bool?
- isOutOfStock: bool?
- sortBy: string

ნაგულისხმევი სორტირება: name_asc.

### 14.3 StockInRequest / StockOutRequest

- quantity: int
- reason: string?

მაგალითი:

    {
      "quantity": 10,
      "reason": "New stock received"
    }

### 14.4 StockAdjustmentRequest

- newQuantity: int?
- reason: string

### 14.5 UpdateMinimumStockRequest

- minimumStock: int?

### 14.6 InventoryDto

- id: int
- productId: int
- productName: string
- productSku: string
- quantity: int
- minimumStock: int
- isLowStock: bool
- isOutOfStock: bool
- updatedAt: DateTime

გამოთვლადი ველები:

    isLowStock = quantity <= minimumStock
    isOutOfStock = quantity == 0

### 14.7 InventoryMovementQueryParams

- pageNumber: int
- pageSize: int
- productId: int?
- userId: Guid?
- orderId: int?
- movementType: string?
- fromDate: DateTime?
- toDate: DateTime?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 14.8 InventoryMovementDto

- id: int
- inventoryId: int
- productId: int
- productName: string
- userId: Guid?
- userName: string?
- orderId: int?
- movementType: string
- quantity: int
- previousQuantity: int
- newQuantity: int
- reason: string?
- createdAt: DateTime

### 14.9 მოძრაობის ტიპები

| ტიპი | აღწერა |
|---|---|
| StockIn | მარაგის დამატება |
| StockOut | მარაგის შემცირება |
| Adjustment | მარაგის კორექტირება |
| Return | პროდუქტის მარაგში დაბრუნება |

საწყობის მოდული უზრუნველყოფს მარაგების კონტროლს,
მინიმალური რაოდენობის განსაზღვრასა და მოძრაობების ისტორიის აღრიცხვას.

## 15. Cart API

Controller: CartController

Base Route: /api/cart

### 15.1 Endpoints

ყველა Endpoint ხელმისაწვდომია Customer როლისთვის.

| მეთოდი | Endpoint | კოდი |
|---|---|---|
| GET | /api/cart | 200 |
| POST | /api/cart/items | 200 |
| PUT | /api/cart/items/{cartItemId} | 200 |
| DELETE | /api/cart/items/{cartItemId} | 200 |
| DELETE | /api/cart | 200 |

### 15.2 AddCartItemRequest

- productId: int
- quantity: int

მაგალითი:

    {
      "productId": 1,
      "quantity": 2
    }

### 15.3 UpdateCartItemRequest

- quantity: int

### 15.4 CartDto

- id: int
- userId: Guid
- items: CartItemDto[]
- totalItems: int
- totalQuantity: long
- subtotal: decimal
- discountAmount: decimal
- totalAmount: decimal
- hasUnavailableItems: bool
- createdAt: DateTime
- updatedAt: DateTime

### 15.5 CartItemDto

- id: int
- productId: int
- productName: string
- productSlug: string
- productSku: string
- imageUrl: string?
- unitPrice: decimal
- promotionId: int?
- promotionName: string?
- discountPercentage: decimal
- unitDiscountAmount: decimal
- finalUnitPrice: decimal
- totalDiscountAmount: decimal
- hasDiscount: bool
- quantity: int
- availableStock: int
- isProductActive: bool
- isAvailable: bool
- totalPrice: decimal
- addedAt: DateTime

### 15.6 ფასების გამოთვლა

    FinalUnitPrice = UnitPrice - UnitDiscountAmount

    TotalDiscountAmount = UnitDiscountAmount * Quantity

    TotalPrice = FinalUnitPrice * Quantity

    Subtotal = Sum(UnitPrice * Quantity)

    DiscountAmount = Sum(TotalDiscountAmount)

    TotalAmount = Subtotal - DiscountAmount

კალათაში პროდუქტი ხელმისაწვდომია, თუ:

- პროდუქტი აქტიურია.
- მოთხოვნილი რაოდენობა დადებითია.
- საწყობში არსებული რაოდენობა საკმარისია.

კალათაში პროდუქტის დამატება არ წარმოადგენს
შეკვეთის საბოლოო გაფორმებას.

## 16. Orders API

Controller: OrdersController

Base Route: /api/orders

### 16.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| POST | /api/orders | Customer | 201 |
| GET | /api/orders/my | Customer | 200 |
| GET | /api/orders/my/{orderId} | Customer | 200 |
| POST | /api/orders/my/{orderId}/cancel | Customer | 200 |
| GET | /api/orders | Admin | 200 |
| GET | /api/orders/{orderId} | Admin | 200 |
| PATCH | /api/orders/{orderId}/status | Admin | 200 |

### 16.2 CreateOrderRequest

| ველი | ტიპი |
|---|---|
| deliveryMethodId | int |
| recipientName | string |
| recipientPhone | string |
| shippingCity | string |
| shippingAddress | string |
| customerNote | string? |

მაგალითი:

    {
      "deliveryMethodId": 1,
      "recipientName": "Test Customer",
      "recipientPhone": "+995500000000",
      "shippingCity": "Tbilisi",
      "shippingAddress": "Example Street 10",
      "customerNote": null
    }

შეკვეთის შექმნისას პროდუქტები მიიღება მომხმარებლის კალათიდან.

### 16.3 OrderQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- status: string?
- userId: Guid?
- deliveryMethodId: int?
- fromDate: DateTime?
- toDate: DateTime?
- minTotalAmount: decimal?
- maxTotalAmount: decimal?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 16.4 UpdateOrderStatusRequest

- status: string
- comment: string?

მაგალითი:

    {
      "status": "Processing",
      "comment": "Order is being prepared"
    }

### 16.5 OrderDto

ძირითადი ინფორმაცია:

- id: int
- orderNumber: string
- userId: Guid
- customerName: string
- customerEmail: string
- deliveryMethodId: int
- deliveryMethodName: string
- status: string

მიწოდების ინფორმაცია:

- recipientName: string
- recipientPhone: string
- shippingCity: string
- shippingAddress: string
- customerNote: string?

ფინანსური ინფორმაცია:

- subtotal: decimal
- discountAmount: decimal
- deliveryFee: decimal
- taxAmount: decimal
- totalAmount: decimal

დამატებითი ინფორმაცია:

- createdAt: DateTime
- updatedAt: DateTime?
- items: OrderItemDto[]
- statusHistory: OrderStatusHistoryDto[]
- totalItems: int
- totalQuantity: long

### 16.6 OrderItemDto

- id: int
- productId: int
- productName: string
- productSku: string
- unitPrice: decimal
- quantity: int
- discountAmount: decimal
- totalPrice: decimal

### 16.7 OrderStatusHistoryDto

- id: int
- orderId: int
- changedByUserId: Guid?
- changedByUserName: string?
- previousStatus: string?
- newStatus: string
- comment: string?
- createdAt: DateTime

### 16.8 შეკვეთის სტატუსები

| სტატუსი | აღწერა |
|---|---|
| Pending | შეკვეთა მიღებულია |
| Paid | შეკვეთა გადახდილია |
| Processing | შეკვეთა მუშავდება |
| Shipped | შეკვეთა გაგზავნილია |
| Delivered | შეკვეთა მიწოდებულია |
| Cancelled | შეკვეთა გაუქმებულია |

### 16.9 ბიზნესწესები

- მომხმარებელს შეუძლია მხოლოდ საკუთარი შეკვეთების ნახვა.
- შეკვეთის ადმინისტრაციული მართვა ხელმისაწვდომია Admin როლისთვის.
- შეკვეთის თანხები გამოითვლება Backend-ში.
- შეკვეთის პროდუქტებში ინახება შეძენის მომენტში არსებული ინფორმაცია.
- სტატუსის ცვლილებები აღირიცხება ისტორიაში.
- შეკვეთის გაუქმება ექვემდებარება ბიზნესლოგიკის შეზღუდვებს.
- შეკვეთის დამუშავება დაკავშირებულია საწყობისა და გადახდის მოდულებთან.

## 17. Payments API

Controller: PaymentsController

Base Route: /api/payments

### 17.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| POST | /api/payments | Customer | 201 |
| GET | /api/payments/my | Customer | 200 |
| GET | /api/payments/my/order/{orderId} | Customer | 200 |
| GET | /api/payments | Admin / Manager | 200 |
| GET | /api/payments/{id} | Admin / Manager | 200 |
| GET | /api/payments/order/{orderId} | Admin / Manager | 200 |
| PATCH | /api/payments/{id}/status | Admin / Manager | 200 |

### 17.2 CreatePaymentRequest

- orderId: int
- paymentMethod: string

მაგალითი:

    {
      "orderId": 1,
      "paymentMethod": "TestOnlinePayment"
    }

### 17.3 UpdatePaymentStatusRequest

- status: string
- transactionId: string?

### 17.4 PaymentQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- orderId: int?
- userId: Guid?
- paymentMethod: string?
- status: string?
- minAmount: decimal?
- maxAmount: decimal?
- fromDate: DateTime?
- toDate: DateTime?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 17.5 PaymentDto

- id: int
- orderId: int
- orderNumber: string
- paymentMethod: string
- status: string
- amount: decimal
- currency: string
- transactionId: string?
- createdAt: DateTime
- paidAt: DateTime?
- updatedAt: DateTime?

### 17.6 გადახდის მეთოდები

| მეთოდი | აღწერა |
|---|---|
| CashOnDelivery | გადახდა მიწოდებისას |
| BankTransfer | საბანკო გადარიცხვა |
| TestOnlinePayment | სატესტო ონლაინ გადახდა |

### 17.7 გადახდის სტატუსები

| სტატუსი | აღწერა |
|---|---|
| Pending | გადახდის მოლოდინი |
| Completed | გადახდა დასრულებულია |
| Failed | გადახდა წარუმატებელია |
| Cancelled | გადახდა გაუქმებულია |
| Refunded | თანხა დაბრუნებულია |

სისტემაში რეალიზებულია გადახდების აღრიცხვა და სატესტო
ონლაინ გადახდის ფუნქციონალი.

რეალური საბანკო Payment Gateway ინტეგრირებული არ არის.

სისტემა არ ამუშავებს რეალური საბანკო ბარათის მონაცემებს.

## 18. Delivery Methods API

Controller: DeliveryMethodsController

Base Route: /api/delivery-methods

### 18.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/delivery-methods | Public | 200 |
| GET | /api/delivery-methods/{id} | Public | 200 |
| GET | /api/delivery-methods/admin | Admin / Manager | 200 |
| GET | /api/delivery-methods/admin/{id} | Admin / Manager | 200 |
| POST | /api/delivery-methods | Admin / Manager | 201 |
| PUT | /api/delivery-methods/{id} | Admin / Manager | 200 |
| DELETE | /api/delivery-methods/{id} | Admin | 204 |

### 18.2 CreateDeliveryMethodRequest / UpdateDeliveryMethodRequest

- name: string
- description: string?
- price: decimal
- estimatedMinDays: int
- estimatedMaxDays: int
- isActive: bool

### 18.3 DeliveryMethodDto

- id: int
- name: string
- description: string?
- price: decimal
- estimatedMinDays: int
- estimatedMaxDays: int
- isActive: bool
- createdAt: DateTime
- updatedAt: DateTime?

მიწოდების მეთოდი განსაზღვრავს მიწოდების საფასურსა
და სავარაუდო ვადას.

Public Endpoint-ები აბრუნებს აქტიურ მიწოდების მეთოდებს.

## 19. Addresses API

Controller: AddressesController

Base Route: /api/addresses

### 19.1 Endpoints

ყველა Endpoint ხელმისაწვდომია Customer როლისთვის.

| მეთოდი | Endpoint | კოდი |
|---|---|---|
| GET | /api/addresses | 200 |
| GET | /api/addresses/{id} | 200 |
| GET | /api/addresses/default | 200 |
| POST | /api/addresses | 201 |
| PUT | /api/addresses/{id} | 200 |
| PATCH | /api/addresses/{id}/default | 200 |
| DELETE | /api/addresses/{id} | 204 |

### 19.2 CreateAddressRequest / UpdateAddressRequest

- recipientName: string
- phoneNumber: string
- country: string
- city: string
- street: string
- buildingNumber: string
- apartment: string?
- postalCode: string?
- additionalInfo: string?
- isDefault: bool

### 19.3 AddressDto

- id: int
- userId: Guid
- recipientName: string
- phoneNumber: string
- country: string
- city: string
- street: string
- buildingNumber: string
- apartment: string?
- postalCode: string?
- additionalInfo: string?
- isDefault: bool
- createdAt: DateTime
- updatedAt: DateTime?

მომხმარებელს შეუძლია საკუთარი მისამართების შექმნა,
განახლება, წაშლა და ძირითადი მისამართის განსაზღვრა.

მომხმარებლის იდენტიფიკატორი მიიღება JWT Token-იდან.

## 20. Wishlist API

Controller: WishlistController

Base Route: /api/wishlist

### 20.1 Endpoints

ყველა Endpoint ხელმისაწვდომია Customer როლისთვის.

| მეთოდი | Endpoint | კოდი |
|---|---|---|
| GET | /api/wishlist | 200 |
| POST | /api/wishlist/{productId} | 200 |
| DELETE | /api/wishlist/{productId} | 200 |
| DELETE | /api/wishlist | 204 |
| GET | /api/wishlist/check/{productId} | 200 |

პროდუქტის დამატებისთვის Request Body არ არის საჭირო.

პროდუქტის იდენტიფიკატორი გადაეცემა URL-ის საშუალებით.

### 20.2 WishlistDto

- totalItems: int
- items: WishlistItemDto[]

### 20.3 WishlistItemDto

- id: int
- productId: int
- productName: string
- productSlug: string
- productSku: string
- imageUrl: string?
- price: decimal
- isActive: bool
- addedAt: DateTime

GET /api/wishlist/check/{productId} აბრუნებს boolean მნიშვნელობას.

Wishlist დამოუკიდებელია კალათისა და შეკვეთებისგან.

Wishlist-ში პროდუქტის დამატება არ ცვლის საწყობის მარაგს.

## 21. Reviews API

Controller: ReviewsController

Base Route: /api/reviews

### 21.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/reviews/product/{productId} | Public | 200 |
| GET | /api/reviews/product/{productId}/summary | Public | 200 |
| GET | /api/reviews/my | Customer | 200 |
| GET | /api/reviews/my/{id} | Customer | 200 |
| POST | /api/reviews | Customer | 201 |
| PUT | /api/reviews/my/{id} | Customer | 200 |
| DELETE | /api/reviews/my/{id} | Customer | 204 |
| GET | /api/reviews/admin | Admin / Manager | 200 |
| GET | /api/reviews/admin/{id} | Admin / Manager | 200 |
| PATCH | /api/reviews/admin/{id}/approval | Admin / Manager | 200 |
| DELETE | /api/reviews/admin/{id} | Admin | 204 |

### 21.2 CreateReviewRequest

- productId: int
- rating: int
- comment: string?

მაგალითი:

    {
      "productId": 1,
      "rating": 5,
      "comment": "Excellent product quality."
    }

### 21.3 UpdateReviewRequest

- rating: int
- comment: string?

### 21.4 UpdateReviewApprovalRequest

- isApproved: bool?

მაგალითი:

    {
      "isApproved": true
    }

### 21.5 ReviewQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- productId: int?
- userId: Guid?
- rating: int?
- isApproved: bool?
- fromDate: DateTime?
- toDate: DateTime?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 21.6 PublicReviewDto

- id: int
- productId: int
- authorName: string
- rating: int
- comment: string?
- createdAt: DateTime
- updatedAt: DateTime?

### 21.7 ReviewDto

- id: int
- productId: int
- productName: string
- userId: Guid
- userName: string
- rating: int
- comment: string?
- isApproved: bool
- createdAt: DateTime
- updatedAt: DateTime?

### 21.8 ReviewSummaryDto

- productId: int
- averageRating: double
- totalReviews: int
- fiveStarCount: int
- fourStarCount: int
- threeStarCount: int
- twoStarCount: int
- oneStarCount: int

### 21.9 ბიზნესწესები

- შეფასების მნიშვნელობა უნდა იყოს 1-დან 5-მდე.
- მომხმარებელს შეუძლია შეფასების დამატება შეძენილ და მიწოდებულ პროდუქტზე.
- ერთ მომხმარებელს ერთ პროდუქტზე შეუძლია ერთი შეფასების დამატება.
- საჯაროდ ნაჩვენებია დამტკიცებული შეფასებები.
- შეფასებების მოდერაცია ხელმისაწვდომია Admin და Manager როლებისთვის.
- ადმინისტრაციული წაშლა ხელმისაწვდომია მხოლოდ Admin როლისთვის.

## 22. Promotions API

Controller: PromotionsController

Base Route: /api/promotions

### 22.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/promotions | Public | 200 |
| GET | /api/promotions/{id} | Public | 200 |
| GET | /api/promotions/{id}/products | Public | 200 |
| GET | /api/promotions/admin | Admin / Manager | 200 |
| GET | /api/promotions/admin/{id} | Admin / Manager | 200 |
| GET | /api/promotions/admin/{id}/products | Admin / Manager | 200 |
| GET | /api/promotions/admin/product/{productId}/discount | Admin / Manager | 200 |
| POST | /api/promotions | Admin / Manager | 201 |
| PUT | /api/promotions/{id} | Admin / Manager | 200 |
| POST | /api/promotions/{id}/products | Admin / Manager | 200 |
| DELETE | /api/promotions/{id}/products/{productId} | Admin / Manager | 204 |
| DELETE | /api/promotions/{id} | Admin | 204 |

### 22.2 CreatePromotionRequest / UpdatePromotionRequest

- name: string
- description: string?
- discountPercentage: decimal
- startDate: DateTime
- endDate: DateTime
- bannerUrl: string?
- isActive: bool

მაგალითი:

    {
      "name": "Winter Sale",
      "description": "Seasonal furniture discounts",
      "discountPercentage": 20,
      "startDate": "2026-12-01T00:00:00Z",
      "endDate": "2026-12-31T23:59:59Z",
      "bannerUrl": null,
      "isActive": true
    }

### 22.3 AddPromotionProductRequest

- productId: int

### 22.4 PromotionQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- isActive: bool?
- isCurrentlyActive: bool?
- productId: int?
- minDiscountPercentage: decimal?
- maxDiscountPercentage: decimal?
- fromDate: DateTime?
- toDate: DateTime?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 22.5 PromotionDto

- id: int
- name: string
- description: string?
- discountPercentage: decimal
- startDate: DateTime
- endDate: DateTime
- bannerUrl: string?
- isActive: bool
- isCurrentlyActive: bool
- totalProducts: int
- createdAt: DateTime
- updatedAt: DateTime?

### 22.6 PromotionProductDto

- id: int
- promotionId: int
- productId: int
- productName: string
- productSlug: string
- productSku: string
- imageUrl: string?
- originalPrice: decimal
- discountPercentage: decimal
- discountAmount: decimal
- discountedPrice: decimal
- isProductActive: bool
- addedAt: DateTime

### 22.7 ProductDiscountDto

- productId: int
- promotionId: int?
- promotionName: string?
- originalPrice: decimal
- discountPercentage: decimal
- discountAmount: decimal
- finalPrice: decimal
- hasDiscount: bool

### 22.8 ბიზნესწესები

- აქციას გააჩნია დაწყებისა და დასრულების თარიღი.
- ფასდაკლება განისაზღვრება პროცენტული მნიშვნელობით.
- აქცია შეიძლება დაკავშირებული იყოს რამდენიმე პროდუქტთან.
- პროდუქტის ფასდაკლება გამოითვლება Backend-ის დონეზე.
- აქციის მოქმედება დამოკიდებულია მის სტატუსსა და მოქმედების პერიოდზე.
- ფასდაკლების ინფორმაცია გამოიყენება პროდუქტებისა და კალათის მოდულებში.

## 23. Users API

Controller: UsersController

Base Route: /api/users

### 23.1 Endpoints

| მეთოდი | Endpoint | წვდომა | კოდი |
|---|---|---|---|
| GET | /api/users/me | Authenticated | 200 |
| PUT | /api/users/me | Authenticated | 200 |
| PUT | /api/users/me/password | Authenticated | 204 |
| GET | /api/users | Admin | 200 |
| GET | /api/users/{id} | Admin | 200 |
| PATCH | /api/users/{id}/status | Admin | 200 |
| PUT | /api/users/{id}/roles | Admin | 200 |

მომხმარებლის ადმინისტრაციული იდენტიფიკატორი არის Guid.

### 23.2 UpdateProfileRequest

- firstName: string
- lastName: string
- phoneNumber: string?

### 23.3 ChangePasswordRequest

- currentPassword: string
- newPassword: string
- confirmNewPassword: string

### 23.4 UpdateUserStatusRequest

- isActive: bool?

მაგალითი:

    {
      "isActive": false
    }

### 23.5 UpdateUserRolesRequest

- roles: string[]

მაგალითი:

    {
      "roles": ["Manager"]
    }

### 23.6 UserQueryParams

- pageNumber: int
- pageSize: int
- search: string?
- role: string?
- isActive: bool?
- isLockedOut: bool?
- emailConfirmed: bool?
- fromDate: DateTime?
- toDate: DateTime?
- sortBy: string

ნაგულისხმევი სორტირება: newest.

### 23.7 UserManagementDto

- id: Guid
- firstName: string
- lastName: string
- email: string
- phoneNumber: string?
- emailConfirmed: bool
- isActive: bool
- isLockedOut: bool
- lockoutEnd: DateTimeOffset?
- createdAt: DateTime
- roles: string[]

მომხმარებლების ადმინისტრაციული მართვა ხელმისაწვდომია
მხოლოდ Admin როლისთვის.

პირადი პროფილის მართვა ხელმისაწვდომია ავტორიზებული მომხმარებლებისთვის.

## 24. როლების უფლებების შეჯამება

| ფუნქციონალი | Guest | Customer | Manager | Admin |
|---|---|---|---|---|
| საჯარო კატალოგის ნახვა | Yes | Yes | Yes | Yes |
| რეგისტრაცია და სისტემაში შესვლა | Yes | Yes | Yes | Yes |
| პირადი პროფილის მართვა | No | Yes | Yes | Yes |
| კალათის მართვა | No | Yes | No | No |
| საკუთარი შეკვეთების მართვა | No | Yes | No | No |
| საკუთარი გადახდების მართვა | No | Yes | No | No |
| მისამართების მართვა | No | Yes | No | No |
| Wishlist | No | Yes | No | No |
| შეფასების დამატება | No | Yes | No | No |
| პროდუქტების შექმნა და განახლება | No | No | Yes | Yes |
| პროდუქტების წაშლა | No | No | No | Yes |
| კატალოგის მონაცემების შექმნა და განახლება | No | No | Yes | Yes |
| კატალოგის მონაცემების წაშლა | No | No | No | Yes |
| ფოტოების მართვა | No | No | Yes | Yes |
| მახასიათებლების მართვა | No | No | Yes | Yes |
| საწყობის მართვა | No | No | Yes | Yes |
| შეკვეთების ადმინისტრაციული მართვა | No | No | No | Yes |
| გადახდების ადმინისტრაციული მართვა | No | No | Yes | Yes |
| მიწოდების მეთოდების შექმნა და განახლება | No | No | Yes | Yes |
| მიწოდების მეთოდების წაშლა | No | No | No | Yes |
| აქციების შექმნა და განახლება | No | No | Yes | Yes |
| აქციების წაშლა | No | No | No | Yes |
| შეფასებების მოდერაცია | No | No | Yes | Yes |
| შეფასებების ადმინისტრაციული წაშლა | No | No | No | Yes |
| მომხმარებლებისა და როლების მართვა | No | No | No | Yes |

ცხრილში უფლებები წარმოდგენილია თითოეული როლის დამოუკიდებლად განხილვით.

რამდენიმე როლის მქონე მომხმარებლის უფლებები განისაზღვრება
მისთვის მინიჭებული როლებისა და Endpoint-ის ავტორიზაციის წესებით.

## 25. შეკვეთის გაფორმების API პროცესი

შეკვეთის გაფორმების ძირითადი სცენარი მოიცავს შემდეგ ეტაპებს:

1. მომხმარებელი შედის სისტემაში.
2. Frontend იღებს JWT Token-ს.
3. მომხმარებელი ათვალიერებს პროდუქტების კატალოგს.
4. მოწმდება პროდუქტის ხელმისაწვდომობა.
5. პროდუქტი ემატება კალათაში.
6. მომხმარებელი ირჩევს მიწოდების მეთოდს.
7. მომხმარებელი ავსებს მიწოდების მისამართს.
8. Backend ქმნის შეკვეთას.
9. იქმნება შეკვეთასთან დაკავშირებული გადახდა.
10. მომხმარებელი იღებს შეკვეთის ინფორმაციას.
11. ადმინისტრატორი მართავს შეკვეთის სტატუსს.
12. მიწოდების შემდეგ მომხმარებელს შეუძლია პროდუქტის შეფასება.

ძირითადი API მოთხოვნების თანმიმდევრობა:

    POST /api/auth/login
    GET /api/products
    GET /api/products/{productId}/availability
    POST /api/cart/items
    GET /api/cart
    GET /api/delivery-methods
    GET /api/addresses
    POST /api/orders
    POST /api/payments
    GET /api/orders/my/{orderId}
    GET /api/payments/my/order/{orderId}

შეკვეთისა და გადახდის შექმნა წარმოადგენს ცალკეულ API ოპერაციებს.

## 26. Swagger / OpenAPI

Swagger / OpenAPI გამოიყენება REST API-ის ტექნიკური
დოკუმენტაციისა და Endpoint-ების შემოწმებისთვის.

Swagger UI ხელმისაწვდომია როგორც Development,
ასევე Production გარემოში.

### 26.1 Swagger-ის მისამართები

| გარემო | მისამართი |
|---|---|
| Development | http://localhost:5229/swagger/index.html |
| Production | https://dmd-studios-api.onrender.com/swagger/index.html |
| OpenAPI JSON | https://dmd-studios-api.onrender.com/swagger/v1/swagger.json |

### 26.2 Swagger-ის ფუნქციონალი

Swagger-ის საშუალებით შესაძლებელია:

- Endpoint-ების დათვალიერება.
- HTTP მეთოდების შემოწმება.
- Request და Response მოდელების ნახვა.
- Query Parameters-ის მითითება.
- JWT Token-ის გამოყენება.
- ავტორიზებული მოთხოვნების გაგზავნა.
- HTTP პასუხებისა და სტატუსის კოდების შემოწმება.
- Backend-ის ტესტირება Frontend-ისგან დამოუკიდებლად.

### 26.3 JWT ავტორიზაცია Swagger-ში

JWT ავთენტიფიკაციის გამოყენების ძირითადი პროცესი:

1. POST /api/auth/login მოთხოვნის შესრულება.
2. AuthResponse-იდან Token-ის მიღება.
3. Swagger-ის Authorize ფუნქციის გამოყენება.
4. JWT Access Token-ის მითითება.
5. დაცული Endpoint-ის არჩევა.
6. მოთხოვნის შესრულება შესაბამისი მომხმარებლის უფლებებით.

Swagger-ის საჯარო ხელმისაწვდომობა არ აუქმებს
API Endpoint-ების ავთენტიფიკაციისა და ავტორიზაციის მოთხოვნებს.

დაცულ Endpoint-ებზე წვდომა კვლავ დამოკიდებულია
JWT Token-სა და მომხმარებლის შესაბამის როლებზე.

### 26.4 Production გარემო

Swagger UI განთავსებულია Backend-ის საჯარო მისამართზე
და ხელმისაწვდომია HTTPS პროტოკოლის საშუალებით.

Backend-ის უფასო ჰოსტინგის სპეციფიკიდან გამომდინარე,
უმოქმედობის პერიოდის შემდეგ პირველ მოთხოვნას
შესაძლოა დამატებითი დრო დასჭირდეს.

## 27. API უსაფრთხოება

API უსაფრთხოების ძირითადი მექანიზმებია:

- JWT Authentication.
- Role-Based Authorization.
- ASP.NET Core Identity.
- პაროლების ჰეშირებული სახით შენახვა.
- მომხმარებლის იდენტიფიკაცია JWT Claim-ის საშუალებით.
- პირადი რესურსების მომხმარებლის მიხედვით დამუშავება.
- DTO მოდელების გამოყენება.
- მონაცემთა ვალიდაცია.
- ფაილების ატვირთვის ზომის შეზღუდვა.
- CORS კონფიგურაცია.
- კონფიდენციალური პარამეტრების ცალკე კონფიგურაცია.

JWT Signing Key, მონაცემთა ბაზის პაროლი და სხვა
კონფიდენციალური პარამეტრები არ უნდა განთავსდეს
საჯარო GitHub რეპოზიტორიაში.

Production გარემოში აუცილებელია HTTPS-ის გამოყენება.

## 28. API-ის კოდის სტრუქტურა

API Controllers განთავსებულია:

    DmdStudios.Api/Controllers/

ბიზნესფუნქციონალის ძირითადი კონტროლერებია:

- AuthController
- UsersController
- CategoriesController
- BrandsController
- ColorsController
- MaterialsController
- ProductsController
- ProductImagesController
- ProductSpecificationsController
- InventoriesController
- CartController
- OrdersController
- PaymentsController
- DeliveryMethodsController
- AddressesController
- WishlistController
- ReviewsController
- PromotionsController

WeatherForecastController წარმოადგენს ASP.NET Core-ის
საწყისი შაბლონის დემონსტრაციულ კონტროლერს და არ არის
DMD Studios-ის ბიზნესფუნქციონალის ნაწილი.

Controller-ები იყენებს შესაბამის სერვისებს Dependency Injection-ის საშუალებით.

სერვისების ინტერფეისები განთავსებულია:

    DmdStudios.Application/Interfaces/

DTO მოდელები განთავსებულია:

    DmdStudios.Application/DTOs/

მონაცემთა ბაზასთან დაკავშირებული ინფრასტრუქტურა
განთავსებულია DmdStudios.Infrastructure პროექტში.

## 29. სისტემის შეზღუდვები

მიმდინარე ვერსიის ფარგლებში:

- რეალური საბანკო Payment Gateway არ არის ინტეგრირებული.
- ონლაინ გადახდა წარმოდგენილია სატესტო ფუნქციონალით.
- პროდუქტის ფოტოების ატვირთვა ხორციელდება შესაბამისი API-ით.
- კატეგორიის სურათები, ბრენდის ლოგოები და აქციის ბანერები
  წარმოდგენილია URL ველებით.
- API-ის ყველა ოპერაციას აუცილებელი არ არის გააჩნდეს
  დამოუკიდებელი Frontend გვერდი.
- Backend განთავსებულია Render-ის უფასო Web Service-ზე.
- უმოქმედობის პერიოდის შემდეგ Backend-ის პირველი მოთხოვნის
  შესრულებას შესაძლოა დამატებითი დრო დასჭირდეს.
- ატვირთული ფაილების მუდმივი შენახვა არ არის გარანტირებული
  Backend სერვისის გადატვირთვის ან ხელახალი განთავსების შემთხვევაში.
- Production მონაცემთა ბაზა განთავსებულია Neon PostgreSQL-ზე.
- პროექტი განკუთვნილია სადიპლომო დემონსტრირებისთვის
  და არა რეალური კომერციული ტრანზაქციებისთვის.

სისტემის არქიტექტურა იძლევა მომავალში მუდმივი ფაილური
საცავის, რეალური გადახდის სისტემისა და დამატებითი
სერვისების ინტეგრაციის შესაძლებლობას.

## 30. დოკუმენტის სტატუსი

პროექტი: DMD Studios

დოკუმენტი: REST API Documentation

ვერსია: 1.0

თარიღი: 01.12.2026

სტატუსი: დასრულებული და განახლებული Production გარემოს მიხედვით.

დოკუმენტაცია ეფუძნება პროექტის Controller და DTO მოდელებს.

Backend განთავსებულია Render-ის ღრუბლოვან პლატფორმაზე.

Production მონაცემთა ბაზისთვის გამოიყენება Neon PostgreSQL.

API-ის დამატებითი ტექნიკური დეტალები წარმოდგენილია
Swagger / OpenAPI დოკუმენტაციაში.

საჯარო რესურსები:

- Frontend: https://dmd-studios.onrender.com
- Backend: https://dmd-studios-api.onrender.com
- Swagger: https://dmd-studios-api.onrender.com/swagger/index.html
- GitHub: https://github.com/LukaMacharadze/DMD-Studios-2

ბიზნესლოგიკის დეტალური რეალიზაცია ხელმისაწვდომია
პროექტის საწყის კოდში.