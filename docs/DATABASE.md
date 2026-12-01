# DMD Studios — მონაცემთა ბაზის დოკუმენტაცია

## 1. ზოგადი ინფორმაცია

DMD Studios-ის მონაცემთა ბაზა წარმოადგენს ელექტრონული კომერციის პლატფორმის მონაცემთა შენახვისა და მართვის ძირითად კომპონენტს.

მონაცემთა ბაზა ეფუძნება რელაციურ მოდელს და უზრუნველყოფს მომხმარებლების, პროდუქტების, შეკვეთების, გადახდების, საწყობის მარაგების, მიმოხილვებისა და მარკეტინგული კამპანიების მონაცემების შენახვას.

გამოყენებული ტექნოლოგიები:

- PostgreSQL;
- Entity Framework Core 10.0.0;
- Npgsql;
- ASP.NET Core Identity;
- C#;
- .NET 10;
- Entity Framework Core Migrations.

მონაცემთა ბაზის სტრუქტურა შექმნილია Code First მიდგომით.

დოკუმენტი განახლებულია ApplicationDbContextModelSnapshot.cs ფაილში აღწერილი მონაცემთა მოდელის შესაბამისად.

## 2. მონაცემთა ბაზის არქიტექტურა

მონაცემთა ბაზასთან კომუნიკაცია ხორციელდება Backend-ის Infrastructure შრის საშუალებით.

    Angular Frontend
          |
          v
    ASP.NET Core Web API
          |
          v
    Business Services
          |
          v
    ApplicationDbContext
          |
          v
    Entity Framework Core / Npgsql
          |
          v
    PostgreSQL

Frontend-ს არ აქვს მონაცემთა ბაზასთან პირდაპირი წვდომა.

მონაცემთა მიღება და ცვლილება ხორციელდება Backend REST API-ის საშუალებით.

### 2.1 ApplicationDbContext

ApplicationDbContext წარმოადგენს მონაცემთა ბაზასთან მუშაობის ძირითად კომპონენტს.

იგი ეფუძნება ASP.NET Core Identity-ის DbContext-ს და უზრუნველყოფს:

- Entity მოდელების რეგისტრაციას;
- მონაცემთა ბაზასთან კომუნიკაციას;
- მონაცემთა კავშირების კონფიგურაციას;
- მონაცემთა შეზღუდვების განსაზღვრას;
- მონაცემთა ცვლილებების აღრიცხვას;
- LINQ მოთხოვნების შესრულებას;
- მონაცემთა შენახვას;
- მიგრაციების მხარდაჭერას.

### 2.2 მონაცემთა მოდელების რაოდენობა

| კატეგორია | რაოდენობა |
|---|---:|
| ძირითადი Entity მოდელები | 22 |
| Identity-ის დამატებითი ცხრილები | 6 |
| ცხრილების საერთო რაოდენობა | 28 |

აღნიშნულ რაოდენობაში არ შედის Entity Framework Core-ის ტექნიკური მიგრაციების ისტორიის ცხრილი.

ApplicationUser მოდელი დაკავშირებულია AspNetUsers ცხრილთან და შედის 22 ძირითად მოდელში.

### 2.3 მონაცემთა ტიპები

| C# ტიპი | PostgreSQL ტიპი |
|---|---|
| int | integer |
| Guid | uuid |
| string | character varying / text |
| bool | boolean |
| decimal | numeric |
| DateTime | timestamp with time zone |
| DateTimeOffset | timestamp with time zone |

ფინანსური მონაცემებისთვის გამოიყენება numeric(18,2).

ფასდაკლების პროცენტისთვის გამოიყენება numeric(5,2).

თარიღებისა და დროის შესანახად გამოიყენება timestamp with time zone.

სტატუსებისა და შესაბამისი Enum მნიშვნელობების შესანახად გამოიყენება character varying(30).

### 2.4 ძირითადი აღნიშვნები

- PK — Primary Key;
- FK — Foreign Key;
- UQ — Unique;
- NULL — არასავალდებულო მნიშვნელობა;
- NOT NULL — სავალდებულო მნიშვნელობა;
- CHECK — მონაცემთა შეზღუდვა;
- DEFAULT — ნაგულისხმევი მნიშვნელობა.

თუ ველის აღწერაში მითითებული არ არის NULL, ველი სავალდებულოა.

## 3. ძირითადი მონაცემთა მოდელები

### 3.1 ApplicationUser

ცხრილი: AspNetUsers

დანიშნულება: მომხმარებელთა ანგარიშების, პირადი ინფორმაციისა და ავთენტიფიკაციის მონაცემების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | uuid | PK |
| FirstName | varchar(100) | NOT NULL |
| LastName | varchar(100) | NOT NULL |
| UserName | varchar(256) | NOT NULL |
| NormalizedUserName | varchar(256) | NULL, UQ |
| Email | varchar(256) | NOT NULL |
| NormalizedEmail | varchar(256) | NULL |
| PasswordHash | text | NULL |
| PhoneNumber | varchar(30) | NULL |
| EmailConfirmed | boolean | NOT NULL |
| PhoneNumberConfirmed | boolean | NOT NULL |
| IsActive | boolean | DEFAULT true |
| CreatedAt | timestamptz | NOT NULL |
| SecurityStamp | text | NULL |
| ConcurrencyStamp | text | NULL |
| TwoFactorEnabled | boolean | NOT NULL |
| LockoutEnabled | boolean | NOT NULL |
| LockoutEnd | timestamptz | NULL |
| AccessFailedCount | integer | NOT NULL |

ინდექსები:

- UserNameIndex — უნიკალური ინდექსი NormalizedUserName ველზე;
- EmailIndex — ინდექსი NormalizedEmail ველზე.

ConcurrencyStamp კონფიგურირებულია როგორც Concurrency Token.

სისტემის როლებია:

- Customer;
- Manager;
- Admin.

Guest წარმოადგენს არაავტორიზებულ ვიზიტორს და არა მონაცემთა ბაზაში შენახულ დამოუკიდებელ როლს.

კავშირები:

- One-to-One — Cart;
- One-to-Many — Address;
- One-to-Many — Order;
- One-to-Many — Review;
- One-to-Many — WishlistItem;
- One-to-Many — InventoryMovement;
- One-to-Many — OrderStatusHistory;
- Many-to-Many — IdentityRole.

პაროლების მართვა ხორციელდება ASP.NET Core Identity-ის საშუალებით.

პაროლები არ ინახება ღია ტექსტის სახით.

### 3.2 Category

ცხრილი: Categories

დანიშნულება: პროდუქტების კატეგორიებისა და ქვეკატეგორიების ორგანიზება.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(150) | NOT NULL |
| Slug | varchar(200) | UQ |
| Description | varchar(2000) | NULL |
| ImageUrl | varchar(500) | NULL |
| ParentId | integer | FK, NULL |
| IsActive | boolean | DEFAULT true |
| CreatedAt | timestamptz | NOT NULL |

კავშირები:

- Category → Category — One-to-Many;
- Category → Product — One-to-Many.

ParentId წარმოადგენს თვითრეფერენციულ გარე გასაღებს.

ParentId-ის NULL მნიშვნელობა მიუთითებს ძირითადი კატეგორიის არსებობაზე.

ინდექსები:

- Slug — უნიკალური;
- ParentId — ჩვეულებრივი ინდექსი.

წაშლის წესი:

- ParentId — Restrict;
- Product.CategoryId — Restrict.

### 3.3 Product

ცხრილი: Products

დანიშნულება: პროდუქტების ძირითადი ინფორმაციის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(200) | NOT NULL |
| Slug | varchar(250) | UQ |
| SKU | varchar(100) | UQ |
| Description | varchar(5000) | NOT NULL |
| Price | numeric(18,2) | CHECK |
| CategoryId | integer | FK |
| BrandId | integer | FK, NULL |
| MaterialId | integer | FK, NULL |
| ColorId | integer | FK, NULL |
| IsActive | boolean | DEFAULT true |
| IsFeatured | boolean | DEFAULT false |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

მონაცემთა ბაზის შეზღუდვები:

- SKU უნდა იყოს უნიკალური;
- Slug უნდა იყოს უნიკალური;
- Price >= 0.

ინდექსები:

- SKU;
- Slug;
- CategoryId;
- BrandId;
- MaterialId;
- ColorId.

კავშირები:

- Many-to-One — Category;
- Many-to-One — Brand;
- Many-to-One — Material;
- Many-to-One — Color;
- One-to-One — Inventory;
- One-to-Many — ProductImage;
- One-to-Many — ProductSpecification;
- One-to-Many — CartItem;
- One-to-Many — OrderItem;
- One-to-Many — Review;
- One-to-Many — WishlistItem;
- Many-to-Many — Promotion.

ფასდაკლებული ფასი გამოითვლება შესაბამისი ბიზნესლოგიკის საშუალებით.

პროდუქტის საწყისი ფასი ინახება Price ველში.

### 3.4 ProductImage

ცხრილი: ProductImages

დანიშნულება: პროდუქტის ფოტოების მისამართებისა და მეტამონაცემების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| ProductId | integer | FK |
| ImageUrl | varchar(500) | NOT NULL |
| AltText | varchar(250) | NULL |
| IsPrimary | boolean | DEFAULT false |
| SortOrder | integer | DEFAULT 0 |

კავშირი:

- Product → ProductImage — One-to-Many.

ProductId-ზე შექმნილია ფილტრირებული უნიკალური ინდექსი შემდეგი პირობით:

    "IsPrimary" = TRUE

ინდექსი უზრუნველყოფს, რომ თითოეულ პროდუქტს ჰქონდეს არაუმეტეს ერთი მთავარი ფოტო.

პროდუქტის წაშლისას შესაბამისი ProductImage ჩანაწერები იშლება Cascade წესით.

ფოტოების ორობითი მონაცემები არ ინახება ProductImages ცხრილში.

მონაცემთა ბაზაში ინახება ფოტოების მისამართები.

### 3.5 Brand

ცხრილი: Brands

დანიშნულება: პროდუქტის ბრენდების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(150) | NOT NULL |
| Slug | varchar(200) | UQ |
| Description | varchar(2000) | NULL |
| LogoUrl | varchar(500) | NULL |
| IsActive | boolean | DEFAULT true |

კავშირი:

- Brand → Product — One-to-Many.

Slug-ზე შექმნილია უნიკალური ინდექსი.

ბრენდის წაშლის შემთხვევაში დაკავშირებული პროდუქტის BrandId იღებს NULL მნიშვნელობას.

წაშლის წესი: SetNull.

### 3.6 Material

ცხრილი: Materials

დანიშნულება: პროდუქტების მასალების აღწერა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(150) | UQ |
| Description | varchar(2000) | NULL |
| IsActive | boolean | DEFAULT true |

კავშირი:

- Material → Product — One-to-Many.

Name-ზე შექმნილია უნიკალური ინდექსი.

მასალის წაშლის შემთხვევაში დაკავშირებული პროდუქტის MaterialId იღებს NULL მნიშვნელობას.

წაშლის წესი: SetNull.

### 3.7 Color

ცხრილი: Colors

დანიშნულება: პროდუქტის ფერებისა და მათი HEX მნიშვნელობების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(100) | UQ |
| HexCode | varchar(7) | CHECK |
| IsActive | boolean | DEFAULT true |

Name-ზე შექმნილია უნიკალური ინდექსი.

HexCode უნდა შეესაბამებოდეს შემდეგ ფორმატს:

    ^#[0-9A-Fa-f]{6}$

მაგალითები:

- #FFFFFF;
- #000000;
- #C4A484.

კავშირი:

- Color → Product — One-to-Many.

ფერის წაშლის შემთხვევაში დაკავშირებული პროდუქტის ColorId იღებს NULL მნიშვნელობას.

წაშლის წესი: SetNull.

### 3.8 ProductSpecification

ცხრილი: ProductSpecifications

დანიშნულება: პროდუქტის ტექნიკური მახასიათებლების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| ProductId | integer | FK |
| Name | varchar(150) | NOT NULL |
| Value | varchar(500) | NOT NULL |
| Unit | varchar(50) | NULL |
| SortOrder | integer | DEFAULT 0 |

ტექნიკური მახასიათებლების მაგალითები:

- Width;
- Height;
- Depth;
- Weight;
- Maximum Load.

შექმნილია შედგენილი უნიკალური ინდექსი:

    (ProductId, Name)

ინდექსი გამორიცხავს ერთი და იმავე დასახელების მახასიათებლის დუბლირებას კონკრეტული პროდუქტისთვის.

კავშირი:

- Product → ProductSpecification — One-to-Many.

წაშლის წესი: Cascade.

### 3.9 Inventory

ცხრილი: Inventories

დანიშნულება: პროდუქტის მიმდინარე საწყობის მარაგის აღრიცხვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| ProductId | integer | FK, UQ |
| Quantity | integer | DEFAULT 0, CHECK |
| MinimumStock | integer | DEFAULT 0, CHECK |
| UpdatedAt | timestamptz | NOT NULL |

მონაცემთა ბაზის შეზღუდვები:

- Quantity >= 0;
- MinimumStock >= 0.

ProductId-ზე შექმნილია უნიკალური ინდექსი.

კავშირები:

- Product → Inventory — One-to-One;
- Inventory → InventoryMovement — One-to-Many.

ProductId-ის უნიკალურობა უზრუნველყოფს, რომ თითოეულ პროდუქტს ჰქონდეს არაუმეტეს ერთი Inventory ჩანაწერი.

აპლიკაციის ბიზნესწესები:

- Quantity = 0 — პროდუქტი არ არის მარაგში;
- Quantity <= MinimumStock — დაბალი მარაგი;
- საწყობის რაოდენობის ცვლილება აღირიცხება შესაბამისი ბიზნესოპერაციების საშუალებით.

წაშლის წესი: Restrict.

### 3.10 InventoryMovement

ცხრილი: InventoryMovements

დანიშნულება: საწყობის მარაგების ცვლილებების ისტორიის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| InventoryId | integer | FK |
| UserId | uuid | FK, NULL |
| OrderId | integer | FK, NULL |
| MovementType | varchar(30) | CHECK |
| Quantity | integer | CHECK |
| PreviousQuantity | integer | CHECK |
| NewQuantity | integer | CHECK |
| Reason | varchar(1000) | NULL |
| CreatedAt | timestamptz | NOT NULL |

MovementType-ის დასაშვები მნიშვნელობები:

- StockIn;
- StockOut;
- Adjustment;
- Return.

მონაცემთა ბაზის შეზღუდვები:

- Quantity > 0;
- PreviousQuantity >= 0;
- NewQuantity >= 0;
- MovementType უნდა შეესაბამებოდეს დასაშვებ მნიშვნელობებს.

ინდექსები:

- OrderId;
- UserId;
- (InventoryId, CreatedAt).

კავშირები:

- Many-to-One — Inventory;
- Many-to-One — ApplicationUser;
- Many-to-One — Order.

ყველა აღნიშნული კავშირის წაშლის წესია Restrict.

UserId და OrderId არასავალდებულო ველებია.

მოდელი უზრუნველყოფს მარაგის ცვლილებების ისტორიული ინფორმაციის შენახვას.

### 3.11 Cart

ცხრილი: Carts

დანიშნულება: მომხმარებლის კალათის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| UserId | uuid | FK, UQ |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NOT NULL |

კავშირები:

- ApplicationUser → Cart — One-to-One;
- Cart → CartItem — One-to-Many.

UserId-ზე შექმნილია უნიკალური ინდექსი.

თითოეულ მომხმარებელს შეიძლება ჰქონდეს არაუმეტეს ერთი კალათა.

მომხმარებლის წაშლის შემთხვევაში შესაბამისი კალათა იშლება Cascade წესით, თუ მომხმარებლის წაშლა სხვა შეზღუდვებით არ არის დაბლოკილი.

### 3.12 CartItem

ცხრილი: CartItems

დანიშნულება: კალათაში დამატებული პროდუქტების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| CartId | integer | FK |
| ProductId | integer | FK |
| Quantity | integer | CHECK |
| AddedAt | timestamptz | NOT NULL |

მონაცემთა ბაზის შეზღუდვა:

- Quantity > 0.

შედგენილი უნიკალური ინდექსი:

    (CartId, ProductId)

დამატებითი ინდექსი:

- ProductId.

კავშირები:

- Many-to-One — Cart;
- Many-to-One — Product.

წაშლის წესები:

- CartId — Cascade;
- ProductId — Restrict.

აპლიკაციის ბიზნესწესები:

- ერთი პროდუქტი კალათაში წარმოდგენილია ერთი ჩანაწერით;
- პროდუქტის რაოდენობა მოწმდება ხელმისაწვდომ მარაგთან მიმართებით;
- კალათაში დამატება არ ამცირებს საწყობის მარაგს.

### 3.13 Order

ცხრილი: Orders

დანიშნულება: მომხმარებელთა შეკვეთების ძირითადი ინფორმაციის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| OrderNumber | varchar(50) | UQ |
| UserId | uuid | FK |
| DeliveryMethodId | integer | FK |
| Status | varchar(30) | DEFAULT Pending, CHECK |
| RecipientName | varchar(200) | NOT NULL |
| RecipientPhone | varchar(30) | NOT NULL |
| ShippingCity | varchar(150) | NOT NULL |
| ShippingAddress | varchar(500) | NOT NULL |
| Subtotal | numeric(18,2) | CHECK |
| DiscountAmount | numeric(18,2) | CHECK |
| DeliveryFee | numeric(18,2) | CHECK |
| TaxAmount | numeric(18,2) | CHECK |
| TotalAmount | numeric(18,2) | CHECK |
| CustomerNote | varchar(2000) | NULL |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

შეკვეთის დასაშვები სტატუსები:

- Pending;
- Paid;
- Processing;
- Shipped;
- Delivered;
- Cancelled.

მონაცემთა ბაზის შეზღუდვები:

- Subtotal >= 0;
- DiscountAmount >= 0;
- DeliveryFee >= 0;
- TaxAmount >= 0;
- TotalAmount >= 0;
- Status უნდა შეესაბამებოდეს დასაშვებ მნიშვნელობებს.

შეკვეთის ჯამური ღირებულების ფორმულა:

    TotalAmount = Subtotal - DiscountAmount
                  + DeliveryFee + TaxAmount

ფორმულა დამატებით კონტროლდება მონაცემთა ბაზის CHECK Constraint-ის საშუალებით.

ინდექსები:

- OrderNumber — უნიკალური;
- DeliveryMethodId;
- (UserId, CreatedAt).

კავშირები:

- Many-to-One — ApplicationUser;
- Many-to-One — DeliveryMethod;
- One-to-Many — OrderItem;
- One-to-Many — OrderStatusHistory;
- One-to-One — Payment;
- One-to-Many — InventoryMovement.

შეკვეთებთან დაკავშირებულ აღნიშნულ კავშირებში გამოიყენება Restrict წაშლის წესი.

შეკვეთის მიწოდების მისამართი ინახება დამოუკიდებლად მომხმარებლის Address ჩანაწერისგან.

ეს მიდგომა უზრუნველყოფს ისტორიული მიწოდების ინფორმაციის შენარჩუნებას.

### 3.14 OrderItem

ცხრილი: OrderItems

დანიშნულება: შეკვეთაში არსებული პროდუქტების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| OrderId | integer | FK |
| ProductId | integer | FK |
| ProductName | varchar(250) | NOT NULL |
| ProductSku | varchar(100) | NOT NULL |
| UnitPrice | numeric(18,2) | CHECK |
| Quantity | integer | CHECK |
| DiscountAmount | numeric(18,2) | CHECK |
| TotalPrice | numeric(18,2) | CHECK |

მონაცემთა ბაზის შეზღუდვები:

- Quantity > 0;
- UnitPrice >= 0;
- DiscountAmount >= 0;
- TotalPrice >= 0;
- DiscountAmount <= UnitPrice * Quantity.

პროდუქტის ჯამური ღირებულების ფორმულა:

    TotalPrice = UnitPrice * Quantity - DiscountAmount

ფორმულა კონტროლდება CHECK Constraint-ის საშუალებით.

ინდექსები:

- OrderId;
- ProductId.

კავშირები:

- Many-to-One — Order;
- Many-to-One — Product.

წაშლის წესები:

- OrderId — Restrict;
- ProductId — Restrict.

ProductName, ProductSku და UnitPrice ინახება შეკვეთის შექმნის მომენტში არსებული მნიშვნელობებით.

ეს უზრუნველყოფს ისტორიული ინფორმაციის შენარჩუნებას პროდუქტის შემდგომი ცვლილების შემთხვევაში.

### 3.15 OrderStatusHistory

ცხრილი: OrderStatusHistories

დანიშნულება: შეკვეთის სტატუსების ცვლილებების ისტორიის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| OrderId | integer | FK |
| ChangedByUserId | uuid | FK, NULL |
| PreviousStatus | varchar(30) | NULL, CHECK |
| NewStatus | varchar(30) | CHECK |
| Comment | varchar(2000) | NULL |
| CreatedAt | timestamptz | NOT NULL |

PreviousStatus და NewStatus ველებისთვის გამოიყენება Order მოდელის სტატუსების დასაშვები მნიშვნელობები.

PreviousStatus შეიძლება იყოს NULL.

ინდექსები:

- ChangedByUserId;
- (OrderId, CreatedAt).

კავშირები:

- Many-to-One — Order;
- Many-to-One — ApplicationUser.

წაშლის წესები:

- OrderId — Restrict;
- ChangedByUserId — Restrict.

მოდელი უზრუნველყოფს შეკვეთის სტატუსების ისტორიული ინფორმაციის შენახვას.

სტატუსებს შორის დასაშვები გადასვლები წარმოადგენს აპლიკაციის ბიზნესლოგიკის პასუხისმგებლობას.

### 3.16 Address

ცხრილი: Addresses

დანიშნულება: მომხმარებლის შენახული მისამართების მართვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| UserId | uuid | FK |
| RecipientName | varchar(200) | NOT NULL |
| PhoneNumber | varchar(30) | NOT NULL |
| Country | varchar(100) | NOT NULL |
| City | varchar(150) | NOT NULL |
| Street | varchar(250) | NOT NULL |
| BuildingNumber | varchar(30) | NOT NULL |
| Apartment | varchar(30) | NULL |
| PostalCode | varchar(20) | NULL |
| AdditionalInfo | varchar(1000) | NULL |
| IsDefault | boolean | DEFAULT false |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

კავშირი:

- ApplicationUser → Address — One-to-Many.

ინდექსები:

- UserId;
- IX_Address_UserId_IsDefault.

IX_Address_UserId_IsDefault წარმოადგენს ფილტრირებულ უნიკალურ ინდექსს UserId ველზე შემდეგი პირობით:

    "IsDefault" = TRUE

ინდექსი უზრუნველყოფს, რომ თითოეულ მომხმარებელს ჰქონდეს არაუმეტეს ერთი ძირითადი მისამართი.

წაშლის წესი: Cascade.

### 3.17 Payment

ცხრილი: Payments

დანიშნულება: შეკვეთის გადახდის ინფორმაციის შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| OrderId | integer | FK, UQ |
| PaymentMethod | varchar(30) | CHECK |
| Status | varchar(30) | DEFAULT Pending, CHECK |
| Amount | numeric(18,2) | CHECK |
| Currency | varchar(3) | DEFAULT GEL |
| TransactionId | varchar(255) | NULL |
| CreatedAt | timestamptz | NOT NULL |
| PaidAt | timestamptz | NULL |
| UpdatedAt | timestamptz | NULL |

გადახდის დასაშვები მეთოდები:

- CashOnDelivery;
- BankTransfer;
- TestOnlinePayment.

გადახდის დასაშვები სტატუსები:

- Pending;
- Completed;
- Failed;
- Cancelled;
- Refunded.

მონაცემთა ბაზის შეზღუდვები:

- Amount >= 0;
- PaymentMethod უნდა შეესაბამებოდეს დასაშვებ მნიშვნელობებს;
- Status უნდა შეესაბამებოდეს დასაშვებ მნიშვნელობებს.

OrderId-ზე შექმნილია უნიკალური ინდექსი.

კავშირი:

- Order → Payment — One-to-One.

წაშლის წესი: Restrict.

Currency-ის ნაგულისხმევი მნიშვნელობაა GEL.

TransactionId წარმოადგენს არასავალდებულო ტრანზაქციის იდენტიფიკატორს.

პროექტში რეალური საბანკო გადახდის პროვაიდერი არ არის ინტეგრირებული.

### 3.18 DeliveryMethod

ცხრილი: DeliveryMethods

დანიშნულება: შეკვეთის მიწოდების მეთოდების მართვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(150) | UQ |
| Description | varchar(2000) | NULL |
| Price | numeric(18,2) | CHECK |
| EstimatedMinDays | integer | CHECK |
| EstimatedMaxDays | integer | CHECK |
| IsActive | boolean | DEFAULT true |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

მონაცემთა ბაზის შეზღუდვები:

- Price >= 0;
- EstimatedMinDays >= 0;
- EstimatedMaxDays >= EstimatedMinDays.

Name-ზე შექმნილია უნიკალური ინდექსი.

კავშირი:

- DeliveryMethod → Order — One-to-Many.

წაშლის წესი: Restrict.

აპლიკაციის ბიზნესწესის მიხედვით მომხმარებელს შეკვეთის გაფორმებისას შეუძლია აქტიური მიწოდების მეთოდის არჩევა.

### 3.19 Review

ცხრილი: Reviews

დანიშნულება: მომხმარებელთა შეფასებებისა და მიმოხილვების შენახვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| ProductId | integer | FK |
| UserId | uuid | FK |
| Rating | integer | CHECK |
| Comment | varchar(2000) | NULL |
| IsApproved | boolean | DEFAULT false |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

მონაცემთა ბაზის შეზღუდვა:

    Rating >= 1 AND Rating <= 5

შედგენილი უნიკალური ინდექსი:

    (UserId, ProductId)

დამატებითი შედგენილი ინდექსი:

    (ProductId, IsApproved)

კავშირები:

- Many-to-One — Product;
- Many-to-One — ApplicationUser.

წაშლის წესები:

- ProductId — Restrict;
- UserId — Restrict.

აპლიკაციის ბიზნესწესები:

- მომხმარებელს შეუძლია კონკრეტულ პროდუქტზე მხოლოდ ერთი მიმოხილვის შექმნა;
- მიმოხილვის შექმნა შესაძლებელია შესაბამისი პროდუქტის მიღების შემდეგ;
- შეკვეთას უნდა ჰქონდეს Delivered სტატუსი;
- საჯაროდ ნაჩვენებია მხოლოდ დამტკიცებული მიმოხილვები;
- Admin და Manager როლებს შეუძლიათ მიმოხილვების მოდერაცია;
- ადმინისტრაციული წაშლის უფლება აქვს Admin როლს.

### 3.20 WishlistItem

ცხრილი: WishlistItems

დანიშნულება: მომხმარებლის სურვილების სიაში შენახული პროდუქტების აღრიცხვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| UserId | uuid | FK |
| ProductId | integer | FK |
| CreatedAt | timestamptz | NOT NULL |

შედგენილი უნიკალური ინდექსი:

    (UserId, ProductId)

დამატებითი ინდექსი:

- ProductId.

კავშირები:

- Many-to-One — ApplicationUser;
- Many-to-One — Product.

წაშლის წესები:

- UserId — Cascade;
- ProductId — Cascade.

ერთი მომხმარებლის სურვილების სიაში კონკრეტული პროდუქტი შეიძლება არსებობდეს მხოლოდ ერთხელ.

სურვილების სიაში პროდუქტის დამატება არ ცვლის საწყობის მარაგს.

### 3.21 Promotion

ცხრილი: Promotions

დანიშნულება: მარკეტინგული კამპანიებისა და ფასდაკლებების მართვა.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| Name | varchar(200) | NOT NULL |
| Description | varchar(2000) | NULL |
| DiscountPercentage | numeric(5,2) | CHECK |
| StartDate | timestamptz | NOT NULL |
| EndDate | timestamptz | CHECK |
| BannerUrl | varchar(2048) | NULL |
| IsActive | boolean | DEFAULT true |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

მონაცემთა ბაზის შეზღუდვები:

    DiscountPercentage > 0
    DiscountPercentage <= 100
    EndDate > StartDate

შედგენილი ინდექსი:

    (IsActive, StartDate, EndDate)

კავშირები:

- Promotion → PromotionProduct — One-to-Many;
- Promotion ↔ Product — Many-to-Many.

აპლიკაციის ბიზნესლოგიკა განსაზღვრავს ფასდაკლების მოქმედებას აქციის აქტიური სტატუსისა და მოქმედების პერიოდის მიხედვით.

პროდუქტების ფასდაკლებული ღირებულება გამოითვლება შესაბამისი სერვისის საშუალებით.

### 3.22 PromotionProduct

ცხრილი: PromotionProducts

დანიშნულება: პროდუქტებისა და მარკეტინგული კამპანიების დაკავშირება.

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | integer | PK |
| PromotionId | integer | FK |
| ProductId | integer | FK |
| CreatedAt | timestamptz | NOT NULL |

შედგენილი უნიკალური ინდექსი:

    (PromotionId, ProductId)

დამატებითი ინდექსი:

- ProductId.

კავშირები:

- Many-to-One — Promotion;
- Many-to-One — Product.

წაშლის წესები:

- PromotionId — Cascade;
- ProductId — Cascade.

PromotionProduct წარმოადგენს Many-to-Many კავშირის დამაკავშირებელ Entity მოდელს.

ერთი პროდუქტი კონკრეტულ აქციასთან შეიძლება დაკავშირებული იყოს მხოლოდ ერთხელ.

## 4. ASP.NET Core Identity

მომხმარებელთა ანგარიშებისა და როლების სამართავად გამოიყენება ASP.NET Core Identity.

Identity-ის მომხმარებლისა და როლის ძირითადი იდენტიფიკატორებისთვის გამოიყენება Guid ტიპი.

### 4.1 Identity ცხრილები

| ცხრილი | დანიშნულება |
|---|---|
| AspNetUsers | მომხმარებელთა ანგარიშები |
| AspNetRoles | მომხმარებელთა როლები |
| AspNetUserRoles | მომხმარებლებისა და როლების კავშირი |
| AspNetUserClaims | მომხმარებელთა Claims |
| AspNetRoleClaims | როლების Claims |
| AspNetUserLogins | გარე ავტორიზაციის მონაცემების ინფრასტრუქტურა |
| AspNetUserTokens | მომხმარებელთა ტოკენების ინფრასტრუქტურა |

Identity-ის სტანდარტული ცხრილების არსებობა არ ნიშნავს, რომ სისტემაში ყველა შესაბამისი დამატებითი ფუნქცია, მაგალითად გარე ავტორიზაცია ან ორფაქტორიანი ავთენტიფიკაცია, სრულად არის რეალიზებული.

### 4.2 AspNetRoles

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| Id | uuid | PK |
| Name | varchar(256) | NULL |
| NormalizedName | varchar(256) | NULL, UQ |
| ConcurrencyStamp | text | NULL |

NormalizedName-ზე შექმნილია RoleNameIndex უნიკალური ინდექსი.

### 4.3 AspNetUserRoles

| ველი | მონაცემთა ტიპი | შეზღუდვა |
|---|---|---|
| UserId | uuid | PK, FK |
| RoleId | uuid | PK, FK |

შედგენილი პირველადი გასაღები:

    (UserId, RoleId)

ცხრილი უზრუნველყოფს მომხმარებლებსა და როლებს შორის Many-to-Many კავშირს.

### 4.4 დამატებითი Identity ცხრილები

| ცხრილი | პირველადი გასაღები |
|---|---|
| AspNetUserClaims | Id |
| AspNetRoleClaims | Id |
| AspNetUserLogins | LoginProvider, ProviderKey |
| AspNetUserTokens | UserId, LoginProvider, Name |

Identity-ის აღნიშნულ დამხმარე კავშირებში გამოიყენება Cascade წაშლის წესი.

## 5. მონაცემთა მოდელების ურთიერთკავშირები

### 5.1 One-to-One კავშირები

| ძირითადი მოდელი | დაკავშირებული მოდელი | გარე გასაღები |
|---|---|---|
| ApplicationUser | Cart | UserId |
| Product | Inventory | ProductId |
| Order | Payment | OrderId |

One-to-One კავშირები უზრუნველყოფილია უნიკალური გარე გასაღების ინდექსებით.

დაკავშირებული ჩანაწერის არსებობის აუცილებლობა ძირითადი მოდელის თითოეული ჩანაწერისთვის დამატებით განისაზღვრება აპლიკაციის ბიზნესლოგიკით.

### 5.2 One-to-Many კავშირები

| ძირითადი მოდელი | დაკავშირებული მოდელი |
|---|---|
| Category | Category |
| Category | Product |
| Brand | Product |
| Material | Product |
| Color | Product |
| Product | ProductImage |
| Product | ProductSpecification |
| Product | CartItem |
| Product | OrderItem |
| Product | Review |
| Product | WishlistItem |
| Product | PromotionProduct |
| ApplicationUser | Address |
| ApplicationUser | Order |
| ApplicationUser | Review |
| ApplicationUser | WishlistItem |
| ApplicationUser | InventoryMovement |
| ApplicationUser | OrderStatusHistory |
| Inventory | InventoryMovement |
| Cart | CartItem |
| Order | OrderItem |
| Order | OrderStatusHistory |
| Order | InventoryMovement |
| DeliveryMethod | Order |
| Promotion | PromotionProduct |

### 5.3 Many-to-Many კავშირები

| პირველი მოდელი | მეორე მოდელი | დამაკავშირებელი ცხრილი |
|---|---|---|
| ApplicationUser | IdentityRole | AspNetUserRoles |
| Product | Promotion | PromotionProducts |

Many-to-Many კავშირები რეალიზებულია დამაკავშირებელი ცხრილების საშუალებით.

## 6. მონაცემთა მთლიანობა

მონაცემთა მთლიანობის უზრუნველსაყოფად გამოყენებულია:

- Primary Keys;
- Foreign Keys;
- Unique Indexes;
- Composite Indexes;
- Filtered Unique Indexes;
- NOT NULL Constraints;
- CHECK Constraints;
- Default Values;
- Delete Behaviors.

### 6.1 Primary Keys

ძირითადი ბიზნესმოდელების უმეტესობაში გამოიყენება integer ტიპის პირველადი გასაღები.

integer ტიპის იდენტიფიკატორებისთვის გამოყენებულია PostgreSQL Identity By Default Columns.

ApplicationUser და IdentityRole მოდელებში გამოიყენება uuid ტიპის პირველადი გასაღები.

Identity-ის ზოგიერთ დამხმარე ცხრილში გამოიყენება შედგენილი პირველადი გასაღები.

### 6.2 უნიკალური ინდექსები

| ცხრილი | უნიკალური ველი ან ველების კომბინაცია |
|---|---|
| Categories | Slug |
| Products | SKU |
| Products | Slug |
| Brands | Slug |
| Materials | Name |
| Colors | Name |
| Inventories | ProductId |
| Carts | UserId |
| CartItems | CartId, ProductId |
| Orders | OrderNumber |
| Payments | OrderId |
| DeliveryMethods | Name |
| Reviews | UserId, ProductId |
| WishlistItems | UserId, ProductId |
| PromotionProducts | PromotionId, ProductId |
| ProductSpecifications | ProductId, Name |
| AspNetUsers | NormalizedUserName |
| AspNetRoles | NormalizedName |

AspNetUsers ცხრილის NormalizedEmail ველზე შექმნილია ჩვეულებრივი ინდექსი და არა უნიკალური ინდექსი.

### 6.3 ფილტრირებული უნიკალური ინდექსები

| ცხრილი | ველი | პირობა |
|---|---|---|
| Addresses | UserId | IsDefault = TRUE |
| ProductImages | ProductId | IsPrimary = TRUE |

აღნიშნული ინდექსები უზრუნველყოფს არაუმეტეს ერთი ძირითადი მისამართისა და არაუმეტეს ერთი მთავარი ფოტოს არსებობას შესაბამისი მომხმარებლისა და პროდუქტისთვის.

### 6.4 CHECK Constraints

| ცხრილი | შეზღუდვა |
|---|---|
| Products | Price >= 0 |
| Colors | HexCode-ის ფორმატის კონტროლი |
| Inventories | Quantity >= 0 |
| Inventories | MinimumStock >= 0 |
| InventoryMovements | Quantity > 0 |
| InventoryMovements | PreviousQuantity >= 0 |
| InventoryMovements | NewQuantity >= 0 |
| InventoryMovements | MovementType-ის დასაშვები მნიშვნელობები |
| CartItems | Quantity > 0 |
| Orders | ფინანსური მნიშვნელობები >= 0 |
| Orders | Status-ის დასაშვები მნიშვნელობები |
| Orders | TotalAmount-ის გამოთვლის ფორმულა |
| OrderItems | Quantity > 0 |
| OrderItems | ფინანსური მნიშვნელობები >= 0 |
| OrderItems | მაქსიმალური ფასდაკლების კონტროლი |
| OrderItems | TotalPrice-ის გამოთვლის ფორმულა |
| OrderStatusHistories | სტატუსების დასაშვები მნიშვნელობები |
| Payments | Amount >= 0 |
| Payments | PaymentMethod-ის დასაშვები მნიშვნელობები |
| Payments | Status-ის დასაშვები მნიშვნელობები |
| DeliveryMethods | Price >= 0 |
| DeliveryMethods | EstimatedMinDays >= 0 |
| DeliveryMethods | EstimatedMaxDays >= EstimatedMinDays |
| Reviews | Rating 1-დან 5-მდე |
| Promotions | DiscountPercentage 0-ზე მეტი და მაქსიმუმ 100 |
| Promotions | EndDate > StartDate |

CHECK Constraints უზრუნველყოფს შესაბამისი მონაცემების ვალიდაციას უშუალოდ PostgreSQL-ის დონეზე.

## 7. მონაცემთა წაშლის წესები

Entity Framework Core-ის კონფიგურაციაში გამოყენებულია სამი ძირითადი Delete Behavior:

- Cascade;
- Restrict;
- SetNull.

### 7.1 Cascade Delete

Cascade უზრუნველყოფს დაკავშირებული ჩანაწერების ავტომატურ წაშლას ძირითადი ჩანაწერის წაშლის შემთხვევაში.

| ძირითადი ცხრილი | დაკავშირებული ცხრილი |
|---|---|
| AspNetUsers | Addresses |
| AspNetUsers | Carts |
| AspNetUsers | WishlistItems |
| Carts | CartItems |
| Products | ProductImages |
| Products | ProductSpecifications |
| Products | WishlistItems |
| Products | PromotionProducts |
| Promotions | PromotionProducts |

Cascade ასევე გამოიყენება Identity-ის შესაბამის დამხმარე ცხრილებში.

### 7.2 Restrict Delete

Restrict ზღუდავს ძირითადი ჩანაწერის წაშლას, როდესაც მასთან დაკავშირებული ჩანაწერები არსებობს.

| ძირითადი ცხრილი | დაკავშირებული ცხრილი |
|---|---|
| Categories | Categories |
| Categories | Products |
| Products | Inventories |
| Products | CartItems |
| Products | OrderItems |
| Products | Reviews |
| Inventories | InventoryMovements |
| AspNetUsers | InventoryMovements |
| AspNetUsers | Orders |
| AspNetUsers | OrderStatusHistories |
| AspNetUsers | Reviews |
| Orders | InventoryMovements |
| Orders | OrderItems |
| Orders | OrderStatusHistories |
| Orders | Payments |
| DeliveryMethods | Orders |

Restrict ხელს უწყობს მონაცემთა მთლიანობისა და ისტორიული ინფორმაციის დაცვას.

### 7.3 SetNull

SetNull უზრუნველყოფს არასავალდებულო გარე გასაღების NULL მნიშვნელობით ჩანაცვლებას ძირითადი ჩანაწერის წაშლის შემთხვევაში.

| ძირითადი ცხრილი | დაკავშირებული ცხრილი | ველი |
|---|---|---|
| Brands | Products | BrandId |
| Materials | Products | MaterialId |
| Colors | Products | ColorId |

SetNull-ის გამოყენება შესაძლებელია შესაბამისი გარე გასაღების არასავალდებულო ტიპის გამო.

### 7.4 მონაცემთა წაშლის ბიზნესწესები

მონაცემთა ბაზის Delete Behavior და ადმინისტრირების პანელიდან რესურსის წაშლის უფლება განსხვავებული ცნებებია.

Backend დამატებით აკონტროლებს:

- მომხმარებლის როლს;
- ოპერაციის დასაშვებობას;
- დაკავშირებული მონაცემების არსებობას;
- შესაბამის ბიზნესწესებს.

IsActive ველი გამოიყენება შესაბამისი რესურსების გააქტიურებისა და დეაქტივაციისთვის.

ყველა მოდელისთვის ერთიანი Soft Delete მექანიზმის არსებობა არ იგულისხმება.

## 8. მონაცემთა ბაზის ინდექსები და წარმადობა

ინდექსები გამოიყენება მონაცემთა ძიების, ფილტრაციისა და დაკავშირებული ჩანაწერების მიღების მხარდასაჭერად.

### 8.1 პროდუქტების ინდექსები

- CategoryId;
- BrandId;
- MaterialId;
- ColorId;
- SKU;
- Slug.

აღნიშნული ინდექსები გამოიყენება პროდუქტების იდენტიფიკაციისა და კატალოგის შესაბამისი მოთხოვნების მხარდასაჭერად.

### 8.2 შეკვეთების ინდექსები

- OrderNumber;
- DeliveryMethodId;
- (UserId, CreatedAt).

UserId და CreatedAt ველების შედგენილი ინდექსი ხელს უწყობს მომხმარებლის შეკვეთების ისტორიის მიღებას.

### 8.3 ისტორიული მონაცემების ინდექსები

InventoryMovements:

    (InventoryId, CreatedAt)

OrderStatusHistories:

    (OrderId, CreatedAt)

ინდექსები ხელს უწყობს შესაბამისი ისტორიული ჩანაწერების მოძიებას.

### 8.4 მიმოხილვების ინდექსები

    (ProductId, IsApproved)

ინდექსი ხელს უწყობს კონკრეტული პროდუქტის დამტკიცებული მიმოხილვების მოძიებას.

### 8.5 მარკეტინგული კამპანიების ინდექსები

    (IsActive, StartDate, EndDate)

ინდექსი ხელს უწყობს აქტიური კამპანიებისა და მოქმედების პერიოდის მიხედვით მონაცემების მოძიებას.

### 8.6 წარმადობის დამატებითი მიდგომები

აპლიკაციის დონეზე გამოიყენება:

- Pagination;
- Filtering;
- Sorting;
- ასინქრონული მონაცემთა ბაზის ოპერაციები;
- DTO მოდელები;
- შესაბამისი მონაცემების მოთხოვნა REST API-ის საშუალებით.

ინდექსების არსებობა არ წარმოადგენს კონკრეტული დატვირთვის პირობებში წარმადობის გარანტიას.

წარმადობის გაფართოებული შეფასებისთვის საჭიროა დატვირთვის ტესტირება და SQL მოთხოვნების შესრულების გეგმების ანალიზი.

## 9. ფინანსური მონაცემები და გამოთვლები

ფინანსური მონაცემებისთვის გამოიყენება numeric(18,2), რაც უზრუნველყოფს ფიქსირებული ათწილადი სიზუსტით მნიშვნელობების შენახვას.

ფასდაკლების პროცენტისთვის გამოიყენება numeric(5,2).

### 9.1 პროდუქტის ფასი

Product.Price წარმოადგენს პროდუქტის საწყის ფასს.

მოქმედი აქციის შემთხვევაში ფასდაკლებული ფასი გამოითვლება Backend-ის ბიზნესლოგიკის საშუალებით.

ფასდაკლების ზოგადი ფორმულა:

    DiscountAmount = OriginalPrice * DiscountPercentage / 100

    FinalPrice = OriginalPrice - DiscountAmount

### 9.2 შეკვეთის პროდუქტის ღირებულება

    TotalPrice = UnitPrice * Quantity - DiscountAmount

აღნიშნული ფორმულა კონტროლდება OrderItems ცხრილის CHECK Constraint-ის საშუალებით.

### 9.3 შეკვეთის ჯამური ღირებულება

    TotalAmount = Subtotal - DiscountAmount
                  + DeliveryFee + TaxAmount

აღნიშნული ფორმულა კონტროლდება Orders ცხრილის CHECK Constraint-ის საშუალებით.

### 9.4 ვალუტა

Payment.Currency ველის ნაგულისხმევი მნიშვნელობაა GEL.

ფინანსური გამოთვლების საბოლოო კონტროლი წარმოადგენს Backend-ის პასუხისმგებლობას.

## 10. ბიზნესწესები და ტრანზაქციები

მონაცემთა ბაზის შეზღუდვები უზრუნველყოფს მონაცემთა სტრუქტურულ მთლიანობას.

რთული ბიზნესოპერაციების მართვა ხორციელდება Backend-ის სერვისების დონეზე.

### 10.1 შეკვეთის შექმნა

შეკვეთის შექმნის ბიზნესპროცესი მოიცავს:

1. მომხმარებლის იდენტიფიკაციას;
2. კალათის მონაცემების მიღებას;
3. პროდუქტების ხელმისაწვდომობის შემოწმებას;
4. ფასებისა და ფასდაკლებების გამოთვლას;
5. მიწოდების მეთოდის შემოწმებას;
6. შეკვეთის შექმნას;
7. OrderItem ჩანაწერების შექმნას;
8. გადახდის ინფორმაციის შექმნას;
9. საწყობის მარაგების განახლებას;
10. სტატუსის ისტორიის აღრიცხვას;
11. კალათის შესაბამის განახლებას.

დაკავშირებული მონაცემთა ცვლილებების თანმიმდევრულობა მნიშვნელოვანია მონაცემთა მთლიანობის შესანარჩუნებლად.

### 10.2 შეკვეთის გაუქმება

შეკვეთის გაუქმების ბიზნესპროცესი ითვალისწინებს:

- შეკვეთის მიმდინარე სტატუსის შემოწმებას;
- მომხმარებლის უფლებების შემოწმებას;
- შეკვეთის სტატუსის ცვლილებას;
- გადახდის მდგომარეობის შესაბამის განახლებას;
- საწყობის მარაგის შესაბამის განახლებას;
- სტატუსის ისტორიის შენახვას.

გაუქმების დასაშვებობა განისაზღვრება Backend-ის ბიზნესწესებით.

### 10.3 საწყობის მართვა

საწყობის მარაგების მართვა დაკავშირებულია შემდეგ მოდელებთან:

- Inventory;
- InventoryMovement;
- Product;
- Order;
- ApplicationUser.

Inventory ინახავს მიმდინარე რაოდენობას.

InventoryMovement ინახავს რაოდენობის ცვლილებების ისტორიულ ინფორმაციას.

მონაცემთა ბაზის CHECK Constraints არ იძლევა უარყოფითი მარაგის შენახვის შესაძლებლობას.

### 10.4 მიმოხილვების მართვა

მონაცემთა ბაზა აკონტროლებს:

- შეფასების დასაშვებ დიაპაზონს;
- მომხმარებლისა და პროდუქტის კავშირის უნიკალურობას;
- მომხმარებლისა და პროდუქტის არსებობას.

Backend-ის ბიზნესლოგიკა დამატებით აკონტროლებს:

- პროდუქტის შეძენის ფაქტს;
- შეკვეთის Delivered სტატუსს;
- მიმოხილვის ავტორის უფლებებს;
- მიმოხილვის მოდერაციას.

### 10.5 ტრანზაქციები და კონკურენტული წვდომა

Entity Framework Core და PostgreSQL უზრუნველყოფს მონაცემთა ბაზის ტრანზაქციების მხარდაჭერას.

მრავალი დაკავშირებული ჩანაწერის ცვლილებისას საჭიროა ოპერაციების ატომურობისა და თანმიმდევრულობის უზრუნველყოფა.

Identity-ის მომხმარებლისა და როლის ConcurrencyStamp ველები კონფიგურირებულია როგორც Concurrency Token.

ModelSnapshot აღწერს მონაცემთა ბაზის სტრუქტურას, თუმცა არ განსაზღვრავს ბიზნესსერვისებში გამოყენებული ყველა ტრანზაქციის საზღვარსა და იზოლაციის დონეს.

ამიტომ კონკრეტული ბიზნესოპერაციების ტრანზაქციული რეალიზაცია უნდა შეფასდეს შესაბამისი სერვისების კოდის მიხედვით.

## 11. მონაცემთა ბაზის უსაფრთხოება

მონაცემთა ბაზის უსაფრთხოებისთვის გათვალისწინებულია შემდეგი მიდგომები:

- Backend-ის საშუალებით მონაცემთა ბაზასთან წვდომა;
- ASP.NET Core Identity;
- პაროლების ჰეშირება;
- JWT Authentication;
- Role-Based Authorization;
- მონაცემთა სერვერული ვალიდაცია;
- მომხმარებლის პირად რესურსებზე წვდომის კონტროლი;
- Entity Framework Core-ის პარამეტრიზებული მოთხოვნები;
- კონფიდენციალური კონფიგურაციის განცალკევება.

მონაცემთა ბაზასთან კავშირის კონფიგურაცია არ უნდა შეიცავდეს საჯარო რეპოზიტორიაში გამოქვეყნებულ პაროლებს.

ლოკალურ გარემოში კონფიდენციალური მონაცემებისთვის გამოიყენება .NET User Secrets.

Production გარემოში გათვალისწინებულია Environment Variables-ის გამოყენება.

მომხმარებელთა როლები წარმოადგენს აპლიკაციის ავტორიზაციის როლებს და არა PostgreSQL-ის დამოუკიდებელ მონაცემთა ბაზის როლებს.

## 12. Entity Framework Core Migrations

მონაცემთა ბაზის სტრუქტურის მართვისთვის გამოიყენება Entity Framework Core Migrations.

მიგრაციები უზრუნველყოფს მონაცემთა მოდელის ცვლილებების ვერსიებად ორგანიზებას.

მიგრაციების ძირითადი მდებარეობა:

    backend/
      DmdStudios.Infrastructure/
        Data/
          Migrations/

მოდელის Snapshot ფაილი:

    ApplicationDbContextModelSnapshot.cs

ModelSnapshot შეიცავს ბოლო მიგრაციასთან დაკავშირებული მოდელის აღწერას:

- ცხრილებს;
- ველებს;
- მონაცემთა ტიპებს;
- პირველად გასაღებებს;
- გარე გასაღებებს;
- ინდექსებს;
- CHECK Constraints;
- Default Values;
- Delete Behaviors.

### 12.1 მიგრაციების გამოყენება

Backend საქაღალდიდან მიგრაციების სიის ნახვა:

    dotnet ef migrations list --project DmdStudios.Infrastructure --startup-project DmdStudios.Api

მონაცემთა ბაზის განახლება:

    dotnet ef database update --project DmdStudios.Infrastructure --startup-project DmdStudios.Api

SQL სკრიპტის გენერირება:

    dotnet ef migrations script --idempotent --project DmdStudios.Infrastructure --startup-project DmdStudios.Api

ბრძანებების შესრულებისთვის საჭიროა შესაბამისი .NET SDK, Entity Framework CLI და მონაცემთა ბაზასთან კავშირის კონფიგურაცია.

### 12.2 მიგრაციების ისტორია

Entity Framework Core იყენებს ტექნიკურ ცხრილს:

    __EFMigrationsHistory

ცხრილი გამოიყენება მონაცემთა ბაზაში გამოყენებული მიგრაციების აღრიცხვისთვის.

იგი არ წარმოადგენს პროექტის დამოუკიდებელ ბიზნესმოდელს.

## 13. მონაცემთა ბაზის ტესტირება

მონაცემთა მოდელებისა და ბიზნესოპერაციების ხარისხის კონტროლი დაკავშირებულია პროექტის ავტომატურ და ხელით ტესტირებასთან.

Backend-ის ავტომატური ტესტირების პროექტი:

    DmdStudios.Tests

ტესტირების ტექნოლოგია:

    xUnit

Backend-ის საერთო ავტომატური ტესტირების შედეგები:

| მაჩვენებელი | შედეგი |
|---|---|
| ტესტების საერთო რაოდენობა | 277 |
| წარმატებული ტესტები | 277 |
| წარუმატებელი ტესტები | 0 |
| გამოტოვებული ტესტები | 0 |

აღნიშნული შედეგები წარმოადგენს Backend-ის საერთო ტესტირების შედეგებს და არა მხოლოდ PostgreSQL მონაცემთა ბაზის დამოუკიდებელი ინტეგრაციული ტესტების რაოდენობას.

მონაცემთა ბაზის სქემის აღწერა დამატებით გადამოწმებულია ApplicationDbContextModelSnapshot.cs ფაილის მიხედვით.

რეალურ მონაცემთა ბაზაში გამოყენებული მიგრაციების მდგომარეობა შესაძლებელია დამოუკიდებლად გადამოწმდეს Entity Framework Core-ის ინსტრუმენტებით.

## 14. ER დიაგრამა

მონაცემთა ბაზის ვიზუალური აღწერისთვის გათვალისწინებულია Entity Relationship Diagram (ERD).

ER დიაგრამა ასახავს:

- მონაცემთა ძირითად მოდელებს;
- ცხრილების სახელებს;
- პირველად გასაღებებს;
- გარე გასაღებებს;
- One-to-One კავშირებს;
- One-to-Many კავშირებს;
- Many-to-Many კავშირებს.

დიაგრამის ძირითადი ფუნქციური ჯგუფებია:

### მომხმარებლები

- ApplicationUser;
- Address;
- IdentityRole;
- Identity-ის დამხმარე ცხრილები.

### პროდუქტების კატალოგი

- Category;
- Product;
- Brand;
- Material;
- Color;
- ProductImage;
- ProductSpecification.

### საწყობი

- Inventory;
- InventoryMovement.

### ელექტრონული კომერცია

- Cart;
- CartItem;
- Order;
- OrderItem;
- OrderStatusHistory;
- Payment;
- DeliveryMethod.

### მომხმარებლის დამატებითი ფუნქციონალი

- Review;
- WishlistItem.

### მარკეტინგი

- Promotion;
- PromotionProduct.

ER დიაგრამის საბოლოო ვიზუალური ვერსია მომზადდება რეალიზებული მონაცემთა მოდელის შესაბამისად.

## 15. SQL სკრიპტები

პროექტის ჩაბარებისთვის გათვალისწინებულია მონაცემთა ბაზის SQL სკრიპტების მომზადება.

SQL სკრიპტები უნდა ასახავდეს:

- ცხრილების შექმნას;
- მონაცემთა ტიპებს;
- პირველად გასაღებებს;
- გარე გასაღებებს;
- ინდექსებს;
- მონაცემთა შეზღუდვებს;
- ნაგულისხმევ მნიშვნელობებს;
- მიგრაციების ისტორიას.

SQL სკრიპტების გენერირება შესაძლებელია Entity Framework Core Migrations-ის საშუალებით.

სკრიპტები განთავსდება პროექტის database საქაღალდეში.

SQL სკრიპტებში არ უნდა იყოს წარმოდგენილი კონფიდენციალური პაროლები ან სხვა საიდუმლო კონფიგურაციის მონაცემები.

## 16. მონაცემთა ბაზის სამომავლო განვითარება

მონაცემთა ბაზის შემდგომი განვითარების შესაძლო მიმართულებებია:

- გაყიდვების გაფართოებული ანალიტიკა;
- მომხმარებლის აქტივობის ისტორია;
- პერსონალიზებული რეკომენდაციები;
- გადახდის პროვაიდერებთან ინტეგრაცია;
- მონაცემთა ცვლილებების გაფართოებული აუდიტი;
- ავტომატური სარეზერვო ასლების შექმნა;
- წარმადობის მონიტორინგი;
- მონაცემთა ბაზის დატვირთვის ტესტირება.

აღნიშნული მიმართულებები წარმოადგენს სამომავლო განვითარების შესაძლებლობებს და არა მიმდინარე ვერსიის სრულად რეალიზებულ ფუნქციონალს.

## 17. დოკუმენტის სტატუსი

- პროექტი: DMD Studios
- დოკუმენტი: Database Documentation
- ვერსია: 1.0
- შექმნის თარიღი: 28.11.2026
- განახლების თარიღი: 01.12.2026
- დოკუმენტის ენა: ქართული
- მონაცემთა ბაზა: PostgreSQL
- ORM: Entity Framework Core 10.0.0
- ძირითადი Entity მოდელების რაოდენობა: 22
- დამატებითი Identity ცხრილების რაოდენობა: 6
- მოდელის ცხრილების საერთო რაოდენობა: 28
- სტატუსი: რეალიზებული მონაცემთა მოდელის მიხედვით განახლებული დოკუმენტი.

დოკუმენტი აღწერს DMD Studios-ის მონაცემთა ბაზის სტრუქტურას, Entity მოდელებს, მონაცემთა ტიპებს, ურთიერთკავშირებს, ინდექსებს, შეზღუდვებს, ბიზნესწესებსა და მიგრაციების მართვის პროცესს.