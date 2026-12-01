# DMD Studios

ავეჯის ელექტრონული კომერციის პლატფორმა

**სადიპლომო პროექტი | Full-Stack Web Application | 2026**

---

## საჯარო ბმულები

| რესურსი | ბმული |
|---|---|
| ვებგვერდი | [DMD Studios](https://dmd-studios.onrender.com) |
| Backend API | [Products API](https://dmd-studios-api.onrender.com/api/products) |
| Swagger UI | [API Documentation](https://dmd-studios-api.onrender.com/swagger/index.html) |
| GitHub | [Source Code](https://github.com/LukaMacharadze/DMD-Studios-2) |

## 1. პროექტის შესახებ

DMD Studios წარმოადგენს ავეჯის ონლაინ მაღაზიას, რომელიც
აერთიანებს მომხმარებლის ვებგვერდს, ადმინისტრაციულ პანელს,
REST API-სა და რელაციურ მონაცემთა ბაზას.

პროექტის მიზანია ელექტრონული კომერციის თანამედროვე,
უსაფრთხო და გაფართოებადი სისტემის შექმნა, რომელიც
უზრუნველყოფს პროდუქციის კატალოგის, შეკვეთების,
მარაგების, მომხმარებლებისა და ფასდაკლებების მართვას.

## 2. პროექტის ძირითადი ფუნქციონალი

### მომხმარებლის ნაწილი — Storefront

- მთავარი გვერდი;
- პროდუქციის კატალოგი;
- პროდუქტების ძიება, ფილტრაცია და სორტირება;
- პროდუქტის დეტალური გვერდი;
- რეგისტრაცია და ავტორიზაცია;
- საყიდლების კალათა;
- სასურველი პროდუქტების სია (Wishlist);
- შეკვეთის გაფორმება (Checkout);
- მიწოდების მეთოდის არჩევა;
- გადახდის მეთოდის არჩევა;
- შეკვეთების ისტორია;
- შეკვეთის სტატუსის ნახვა;
- შეკვეთის გაუქმება შესაბამისი პირობებით;
- პირადი პროფილის მართვა;
- მიწოდების მისამართების მართვა;
- პროდუქტის შეფასება და მიმოხილვა;
- აქტიური ფასდაკლებების ჩვენება.

### ადმინისტრაციული ნაწილი — Administration

- Dashboard და ძირითადი სტატისტიკა;
- პროდუქტების მართვა;
- პროდუქტის სურათების ატვირთვა;
- პროდუქტის მახასიათებლების მართვა;
- კატეგორიებისა და ქვეკატეგორიების მართვა;
- ბრენდების მართვა;
- ფერებისა და მასალების მართვა;
- შეკვეთების მართვა;
- შეკვეთების სტატუსების ისტორია;
- საწყობის მარაგების მართვა;
- მარაგების მოძრაობის ისტორია;
- დაბალი მარაგის შესახებ გაფრთხილებები;
- მიწოდების მეთოდების მართვა;
- მომხმარებლებისა და როლების მართვა;
- აქციებისა და ფასდაკლებების მართვა;
- მომხმარებელთა მიმოხილვების მოდერაცია.

## 3. ტექნოლოგიური სტეკი

### Frontend

| ტექნოლოგია | დანიშნულება |
|---|---|
| Angular 20 | მომხმარებლის ინტერფეისი |
| TypeScript | პროგრამირების ენა |
| HTML5 | გვერდების სტრუქტურა |
| SCSS | დიზაინი და სტილიზაცია |
| Angular Router | ნავიგაცია |
| Angular Signals | მდგომარეობის მართვა |
| RxJS | ასინქრონული ოპერაციები |
| Lucide Icons | ინტერფეისის ხატულები |

### Backend

| ტექნოლოგია | დანიშნულება |
|---|---|
| .NET 10 | პროგრამული პლატფორმა |
| ASP.NET Core Web API | REST API |
| C# | პროგრამირების ენა |
| Entity Framework Core | ORM |
| ASP.NET Core Identity | მომხმარებლებისა და როლების მართვა |
| JWT | ავთენტიფიკაცია |
| Swagger / OpenAPI | API დოკუმენტაცია |
| xUnit | ავტომატური ტესტირება |

### Database

| ტექნოლოგია | დანიშნულება |
|---|---|
| PostgreSQL | რელაციური მონაცემთა ბაზა |
| EF Core Migrations | მონაცემთა ბაზის ვერსიების მართვა |
| pgAdmin 4 | მონაცემთა ბაზის ადმინისტრირება |
| SQL | მონაცემთა ბაზის სკრიპტები |

## 4. სისტემის არქიტექტურა

პროექტი აგებულია მრავალშრიანი არქიტექტურის პრინციპით.

Frontend წარმოადგენს Single Page Application-ს (SPA),
რომელიც Backend-თან ურთიერთობს REST API-ის საშუალებით.

Backend პასუხისმგებელია ბიზნესლოგიკაზე, მონაცემთა
ვალიდაციაზე, უსაფრთხოებაზე და მონაცემთა ბაზასთან
ურთიერთობაზე.

სისტემის ძირითადი კომპონენტებია:

- Angular Frontend;
- ASP.NET Core Web API;
- PostgreSQL Database;
- File Storage.

არქიტექტურის დეტალური აღწერა წარმოდგენილია
ARCHITECTURE.md დოკუმენტში.

სისტემის ვიზუალური მოდელირება შესრულებულია
C4 Model-ის პირველი და მეორე დონეების გამოყენებით:

- Level 1 — System Context Diagram;
- Level 2 — Container Diagram.

## 5. პროექტის სტრუქტურა

```text
DMD-Studios/
│
├── backend/
│   ├── DmdStudios.Core/
│   ├── DmdStudios.Application/
│   ├── DmdStudios.Infrastructure/
│   ├── DmdStudios.Api/
│   └── DmdStudios.Tests/
│
├── frontend/
│   ├── public/
│   ├── src/
│   ├── angular.json
│   └── package.json
│
├── database/
│   ├── schema.sql
│   ├── ERD.pgerd
│   ├── ERD.png
│   ├── ERD.svg
│   └── README.md
│
├── docs/
│   ├── REQUIREMENTS.md
│   ├── ARCHITECTURE.md
│   ├── DATABASE.md
│   └── API.md
│
├── .gitignore
└── README.md
```

### Backend-ის შრეები

| პროექტი | პასუხისმგებლობა |
|---|---|
| DmdStudios.Core | დომენური მოდელები და ბიზნესდომენის საფუძველი |
| DmdStudios.Application | ბიზნესლოგიკა, DTO-ები და ინტერფეისები |
| DmdStudios.Infrastructure | მონაცემთა ბაზა, Identity და სერვისების იმპლემენტაცია |
| DmdStudios.Api | კონტროლერები, HTTP მოთხოვნები და კონფიგურაცია |
| DmdStudios.Tests | ავტომატური ტესტები |

## 6. მომხმარებლის როლები

სისტემაში გამოყენებულია Role-Based Access Control (RBAC).

### Admin

- სისტემის ადმინისტრირება;
- პროდუქტებისა და კატალოგის მართვა;
- შეკვეთების მართვა;
- მომხმარებლებისა და როლების მართვა;
- მარაგებისა და ფასდაკლებების მართვა;
- მიმოხილვების მოდერაცია.

### Manager

- პროდუქტებისა და კატალოგის მართვა;
- მარაგების მართვა;
- მიწოდების მეთოდების მართვა;
- აქციებისა და ფასდაკლებების მართვა;
- მიმოხილვების მოდერაცია.

### Customer

- პირადი პროფილის მართვა;
- კალათისა და სასურველი პროდუქტების მართვა;
- შეკვეთების გაფორმება;
- საკუთარი შეკვეთების ისტორიის ნახვა;
- მისამართების მართვა;
- პროდუქტების შეფასება.

არაავტორიზებულ მომხმარებელს შეუძლია საჯარო
კატალოგისა და პროდუქტის ინფორმაციის ნახვა.

## 7. მონაცემთა ბაზა

მონაცემთა ბაზა შექმნილია PostgreSQL-ისა და
Entity Framework Core Code First მიდგომის გამოყენებით.

პროექტი შეიცავს 22 ძირითად მოდელს.

| № | Entity |
|---|---|
| 1 | ApplicationUser |
| 2 | Category |
| 3 | Product |
| 4 | ProductImage |
| 5 | Brand |
| 6 | Material |
| 7 | Color |
| 8 | ProductSpecification |
| 9 | Inventory |
| 10 | InventoryMovement |
| 11 | Cart |
| 12 | CartItem |
| 13 | Order |
| 14 | OrderItem |
| 15 | OrderStatusHistory |
| 16 | Address |
| 17 | Payment |
| 18 | DeliveryMethod |
| 19 | Review |
| 20 | WishlistItem |
| 21 | Promotion |
| 22 | PromotionProduct |

მონაცემთა ბაზაში ასევე არსებობს ASP.NET Core Identity-ის
დამხმარე ცხრილები და EF Core-ის მიგრაციების ისტორიის
ცხრილი.

მონაცემთა ბაზის დიზაინი მოიცავს:

- Primary Keys;
- Foreign Keys;
- Unique Constraints;
- Check Constraints;
- Indexes;
- One-to-One Relationships;
- One-to-Many Relationships;
- Many-to-Many Relationships.

### ER Diagram

![DMD Studios ER Diagram](database/ERD.svg)

### მონაცემთა ბაზის ფაილები

- [SQL Schema](database/schema.sql)
- [ER Diagram — PNG](database/ERD.png)
- [ER Diagram — SVG](database/ERD.svg)
- [pgAdmin ERD Project](database/ERD.pgerd)
- [Database README](database/README.md)

## 8. პროექტის ლოკალურად გაშვება

### 8.1. აუცილებელი პროგრამები

პროექტის გასაშვებად საჭიროა:

- .NET 10 SDK;
- Node.js — Angular 20-თან თავსებადი ვერსია;
- npm;
- PostgreSQL;
- Git;
- Entity Framework Core CLI;
- Visual Studio Code ან სხვა IDE.

pgAdmin 4 რეკომენდებულია მონაცემთა ბაზის
ადმინისტრირებისთვის.

### 8.2. პროექტის ჩამოტვირთვა

ჩამოტვირთეთ პროექტის GitHub რეპოზიტორია ან გამოიყენეთ Git Clone:

```powershell
git clone https://github.com/LukaMacharadze/DMD-Studios-2.git
cd DMD-Studios-2
```

შემდეგ გახსენით პროექტის ძირითადი საქაღალდე.

### 8.3. Backend-ის დამოკიდებულებების აღდგენა

პროექტის ძირითადი საქაღალდიდან:

```powershell
cd backend
dotnet restore
```

საჭიროების შემთხვევაში დააყენეთ EF Core CLI:

```powershell
dotnet tool install --global dotnet-ef --version "10.*"
```

### 8.4. PostgreSQL-ის კონფიგურაცია

PostgreSQL-ში შექმენით ცარიელი მონაცემთა ბაზა:

```sql
CREATE DATABASE "DmdStudiosDb";
```

მონაცემთა ბაზის კავშირის პარამეტრები უნდა შეესაბამებოდეს
თქვენს ლოკალურ PostgreSQL სერვერს.

### 8.5. კონფიდენციალური პარამეტრების კონფიგურაცია

Backend იყენებს .NET User Secrets მექანიზმს
Development გარემოში.

შემდეგი ბრძანებები შეასრულეთ backend საქაღალდიდან.

```powershell
dotnet user-secrets init --project DmdStudios.Api
```

მონაცემთა ბაზასთან კავშირი:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=DmdStudiosDb;Username=postgres;Password=YOUR_DATABASE_PASSWORD" --project DmdStudios.Api
```

JWT Secret Key:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$jwtKey = [Convert]::ToBase64String($bytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:SecretKey" "$jwtKey" --project DmdStudios.Api
Remove-Variable jwtKey, bytes
```

ადმინისტრატორის ელფოსტა:

```powershell
dotnet user-secrets set "Admin:Email" "admin@example.com" --project DmdStudios.Api
```

ადმინისტრატორის პაროლი:

```powershell
dotnet user-secrets set "Admin:Password" "YOUR_STRONG_ADMIN_PASSWORD" --project DmdStudios.Api
```

მაგალითებში მითითებული მნიშვნელობები უნდა შეიცვალოს
რეალური ლოკალური კონფიგურაციით.

JWT გასაღები უნდა იყოს კრიპტოგრაფიულად შემთხვევითი
და Base64 ფორმატში კოდირებული, დეკოდირების შემდეგ მინიმუმ 32 ბაიტის სიგრძით.

ადმინისტრატორის პაროლი უნდა აკმაყოფილებდეს
ASP.NET Core Identity-ის პაროლის მოთხოვნებს.

რეალური პაროლები და საიდუმლო გასაღებები არ უნდა
განთავსდეს GitHub რეპოზიტორიაში.

### 8.6. მონაცემთა ბაზის მიგრაციები

backend საქაღალდიდან შეასრულეთ:

```powershell
dotnet ef database update --project DmdStudios.Infrastructure --startup-project DmdStudios.Api
```

ბრძანება გამოიყენებს არსებულ EF Core მიგრაციებს
და შექმნის მონაცემთა ბაზის შესაბამის სტრუქტურას.

ალტერნატიულად შესაძლებელია database/schema.sql
სკრიპტის გამოყენება შესაბამის PostgreSQL მონაცემთა ბაზაზე.

### 8.7. Backend-ის გაშვება

PowerShell-ში შეასრულეთ:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project DmdStudios.Api
```

Development გარემოში DatabaseSeeder უზრუნველყოფს
საწყისი მონაცემების ინიციალიზაციას:

- მომხმარებლის როლები;
- ადმინისტრატორი;
- კატეგორიები;
- ბრენდები;
- მასალები;
- ფერები;
- მიწოდების მეთოდები;
- პროდუქტები.

ადმინისტრატორის შექმნისთვის აუცილებელია
Admin:Email და Admin:Password პარამეტრების მითითება.

Backend-ის ლოკალური მისამართი:

http://localhost:5229

Swagger UI:

http://localhost:5229/swagger/index.html

პორტის განსხვავების შემთხვევაში გამოიყენეთ
ტერმინალში მითითებული მისამართი.

### 8.8. Frontend-ის გაშვება

გახსენით ახალი ტერმინალი პროექტის ძირითად საქაღალდეში.

```powershell
cd frontend
npm ci
npm start
```

Frontend-ის ლოკალური მისამართი:

http://localhost:4200

Frontend-ის API კონფიგურაცია უნდა შეესაბამებოდეს
გაშვებული Backend-ის მისამართს.

## 9. REST API და Swagger

Backend უზრუნველყოფს REST API-ს, რომელიც გამოიყენება
Frontend-სა და მონაცემთა ბაზას შორის ურთიერთობისთვის.

გამოყენებულია HTTP მეთოდები:

- GET — მონაცემების მიღება;
- POST — მონაცემების შექმნა;
- PUT — მონაცემების განახლება;
- PATCH — მონაცემების ნაწილობრივი განახლება;
- DELETE — მონაცემების წაშლა.

API-ის ძირითადი რესურსებია:

| რესურსი | მისამართი |
|---|---|
| Authentication | /api/auth |
| Users | /api/users |
| Products | /api/products |
| Categories | /api/categories |
| Brands | /api/brands |
| Materials | /api/materials |
| Colors | /api/colors |
| Inventory | /api/inventories |
| Cart | /api/cart |
| Orders | /api/orders |
| Addresses | /api/addresses |
| Delivery Methods | /api/delivery-methods |
| Reviews | /api/reviews |
| Wishlist | /api/wishlist |
| Promotions | /api/promotions |

დაცულ API Endpoint-ებზე წვდომისთვის გამოიყენება
JWT Bearer Token.

API-ის სრული დოკუმენტაცია:

[API Documentation](docs/API.md)

ინტერაქტიული API დოკუმენტაცია ხელმისაწვდომია
Swagger UI-ის საშუალებით: [Production Swagger](https://dmd-studios-api.onrender.com/swagger/index.html).

## 10. უსაფრთხოება

პროექტში გამოყენებულია უსაფრთხოების შემდეგი მექანიზმები:

- JWT Authentication;
- Role-Based Authorization;
- ASP.NET Core Identity;
- პაროლების ჰეშირება;
- მოთხოვნების ვალიდაცია;
- მომხმარებლის მონაცემებზე წვდომის კონტროლი;
- Angular Route Guards;
- HTTP Interceptors;
- კონფიდენციალური პარამეტრების განცალკევება;
- მონაცემთა ბაზის მთლიანობის კონტროლი;
- ფაილების ტიპისა და ზომის ვალიდაცია.

პროდუქტის სურათების მაქსიმალური ზომაა 5 MB.

დაშვებული ფორმატებია:

- JPG;
- JPEG;
- PNG;
- WEBP.

JWT Access Token-ის მოქმედების დრო არსებული
კონფიგურაციით შეადგენს 30 წუთს.

Production გარემოში საიდუმლო პარამეტრები უნდა
განისაზღვროს უსაფრთხო გარემოს ცვლადებით ან
საიდუმლოებების მართვის შესაბამისი მექანიზმით.

## 11. ტესტირება

პროექტში გამოყენებულია xUnit ავტომატური ტესტირებისთვის.

ტესტების გასაშვებად backend საქაღალდიდან შეასრულეთ:

```powershell
dotnet test
```

### ტესტირების დაფიქსირებული შედეგები

| მაჩვენებელი | შედეგი |
|---|---:|
| ტესტების საერთო რაოდენობა | 277 |
| წარმატებული ტესტები | 277 |
| წარუმატებელი ტესტები | 0 |
| გამოტოვებული ტესტები | 0 |
| წარმატების მაჩვენებელი | 100% |

ტესტების გაშვებამდე საჭიროა სატესტო გარემოს შესაბამისი
კონფიგურაცია.

ასევე განხორციელდა ძირითადი ფუნქციონალის
ხელით შემოწმება მომხმარებლისა და ადმინისტრაციული
ინტერფეისების გამოყენებით.

## 12. Production Build

### Backend

backend საქაღალდიდან:

```powershell
dotnet build --configuration Release
```

### Frontend

frontend საქაღალდიდან:

```powershell
npm run build -- --configuration production
```

Frontend-ის Production კონფიგურაცია იყენებს საჯარო Backend API-ს, ხოლო Development კონფიგურაცია — ლოკალურ API-ს. Production განთავსების დეტალები მოცემულია მე-14 განყოფილებაში.

## 13. პროექტის დოკუმენტაცია

| დოკუმენტი | აღწერა |
|---|---|
| [REQUIREMENTS.md](docs/REQUIREMENTS.md) | ფუნქციური და არაფუნქციური მოთხოვნები |
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | სისტემის არქიტექტურა |
| [DATABASE.md](docs/DATABASE.md) | მონაცემთა ბაზის მოდელები და კავშირები |
| [API.md](docs/API.md) | REST API დოკუმენტაცია |
| [Database README](database/README.md) | მონაცემთა ბაზის კონფიგურაცია |
| [schema.sql](database/schema.sql) | მონაცემთა ბაზის SQL სკრიპტი |
| [ERD.svg](database/ERD.svg) | Entity Relationship Diagram |

პროექტისთვის ასევე მომზადებულია:

- ტექნიკური დოკუმენტაცია — PDF;
- C4 Architecture Model — PDF;
- პროექტის პრეზენტაცია — PDF.

## 14. Deployment

პროექტი განთავსებულია საჯარო ღრუბლოვან გარემოში.

| კომპონენტი | პლატფორმა | კონფიგურაცია |
|---|---|---|
| Frontend | Render Static Site | Angular Production Build |
| Backend | Render Web Service | Docker / ASP.NET Core .NET 10 |
| Database | Neon | PostgreSQL |
| Source Code | GitHub | main branch |

### 14.1. Frontend

- Root Directory: `frontend`
- Build Command: `npm ci && npm run build -- --configuration production`
- Publish Directory: `dist/dmd-studios/browser`
- Node.js: `22.16.0`
- SPA Rewrite: `/*` → `/index.html`
- საჯარო მისამართი: https://dmd-studios.onrender.com

### 14.2. Backend

Backend განთავსებულია Docker კონტეინერში Render-ის Web Service-ის გამოყენებით.

- API: https://dmd-studios-api.onrender.com/api
- Swagger: https://dmd-studios-api.onrender.com/swagger/index.html
- გარემო: Production
- HTTPS უზრუნველყოფილია ჰოსტინგის პლატფორმის მიერ.

კონფიდენციალური პარამეტრები ინახება Render-ის Environment Variables-ში. ძირითადი კონფიგურაციის გასაღებებია:

- `ConnectionStrings__DefaultConnection`
- `Jwt__SecretKey`
- `Frontend__Url` — Frontend-ის საჯარო მისამართისთვის, თუ გამოიყენება კონფიგურაციით განსაზღვრული CORS.

რეალური საიდუმლო მნიშვნელობები დოკუმენტაციაში არ ქვეყნდება.

### 14.3. მონაცემთა ბაზა

Production გარემოში გამოიყენება Neon-ის ღრუბლოვანი PostgreSQL მონაცემთა ბაზა. Backend უკავშირდება მას გარემოს ცვლადით განსაზღვრული კავშირის სტრიქონის საშუალებით. მონაცემთა ბაზის სტრუქტურა ეფუძნება EF Core მიგრაციებს. საწყისი მონაცემები ინიციალიზებულია.

### 14.4. Production შემოწმება

საჯარო გარემოში ხელით შემოწმდა:

- პროდუქციის კატალოგის ჩატვირთვა;
- ადმინისტრატორის ავტორიზაცია და Dashboard;
- მომხმარებლის მიერ შეკვეთის გაფორმება;
- შეკვეთის დადასტურება და შეკვეთების ისტორიაში გამოჩენა.

ეს შემოწმება წარმოადგენს ძირითადი ფუნქციონალის შემოწმებას და არა ყველა ფუნქციის სრულ განმეორებით ტესტირებას.

## 15. პროექტის შეზღუდვები

DMD Studios წარმოადგენს სადიპლომო პროექტს.

გადახდის ფუნქციონალი მოიცავს სატესტო გადახდის
მექანიზმს და არ წარმოადგენს რეალურ საბანკო
ტრანზაქციებთან ინტეგრირებულ გადახდის სისტემას.

პროექტი არ ინახავს მომხმარებლის საბანკო ბარათის
კონფიდენციალურ მონაცემებს.

Render-ის უფასო Backend სერვისი უმოქმედობის შემდეგ შეიძლება დროებით შეჩერდეს. პირველი მოთხოვნის შესრულებას შესაძლოა 50 წამი ან მეტი დასჭირდეს.

Render-ის უფასო Web Service-ის ლოკალური ფაილური სისტემა არ უზრუნველყოფს ატვირთული სურათების მუდმივ შენახვას სერვისის გადატვირთვის ან ხელახალი განთავსების შემთხვევაში. მუდმივი შენახვისთვის საჭიროა შესაბამისი გარე საცავი ან მუდმივი დისკი.

პროექტი განკუთვნილია დემონსტრირებისთვის და არა რეალური კომერციული შეკვეთების მისაღებად.

სისტემის არქიტექტურა იძლევა მომავალში დამატებითი
ფუნქციონალისა და გარე სერვისების ინტეგრაციის
შესაძლებლობას.

## 16. პროექტის ინფორმაცია

- პროექტი: DMD Studios
- ტიპი: E-Commerce Platform
- მიმართულება: Full-Stack Development
- ძირითადი მოდელები: 22
- ავტომატური ტესტები: 277
- არქიტექტურული მოდელი: C4 Level 1 და Level 2
- დოკუმენტაციის ენა: ქართული
- ვერსია: 1.0
- წელი: 2026

---

**DMD Studios — Designed for Living.**