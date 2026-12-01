
# DMD Studios — მონაცემთა ბაზა

## 1. ზოგადი ინფორმაცია

DMD Studios-ის მონაცემთა ბაზა რეალიზებულია PostgreSQL-ისა
და Entity Framework Core-ის გამოყენებით.

მონაცემთა ბაზის სტრუქტურა ეფუძნება Code First მიდგომას.

## 2. მონაცემთა ბაზის სტრუქტურა

| კომპონენტი | რაოდენობა |
|---|---:|
| ძირითადი Entity მოდელები | 22 |
| დამატებითი Identity ცხრილები | 6 |
| მიგრაციების ისტორიის ცხრილი | 1 |
| ცხრილების საერთო რაოდენობა | 29 |

## 3. SQL სკრიპტი

schema.sql შეიცავს მონაცემთა ბაზის შექმნისთვის საჭირო
SQL ბრძანებებს.

სკრიპტი გენერირებულია Entity Framework Core Migrations-ის
საშუალებით და მოიცავს:

- ცხრილების შექმნას;
- მონაცემთა ტიპებს;
- პირველად გასაღებებს;
- გარე გასაღებებს;
- უნიკალურ ინდექსებს;
- შედგენილ ინდექსებს;
- ფილტრირებულ ინდექსებს;
- CHECK Constraints;
- Default Values;
- მონაცემთა წაშლის წესებს;
- მიგრაციების ისტორიას.

სკრიპტი გენერირებულია Idempotent რეჟიმში.

## 4. მიგრაციები

მონაცემთა ბაზის საწყისი მიგრაცია:

    20261128174746_InitialCreate

მიგრაციების მდებარეობა:

    backend/DmdStudios.Infrastructure/Data/Migrations/

### 4.1 მიგრაციების სიის ნახვა

backend საქაღალდიდან:

    dotnet ef migrations list --project DmdStudios.Infrastructure --startup-project DmdStudios.Api

### 4.2 მონაცემთა ბაზის განახლება

    dotnet ef database update --project DmdStudios.Infrastructure --startup-project DmdStudios.Api

### 4.3 SQL სკრიპტის გენერირება

    dotnet ef migrations script --idempotent --project DmdStudios.Infrastructure --startup-project DmdStudios.Api --output ../database/schema.sql

## 5. საწყისი მონაცემები — Seed Data

საწყისი მონაცემების ინიციალიზაცია ხორციელდება
Backend-ის Seeder კლასების საშუალებით.

Seeder კლასების მდებარეობა:

    backend/DmdStudios.Infrastructure/Data/Seed/

| კლასი | დანიშნულება |
|---|---|
| DatabaseSeeder | ინიციალიზაციის პროცესის მართვა |
| RoleSeeder | მომხმარებლის როლების შექმნა |
| AdminSeeder | ადმინისტრატორის ანგარიშის შექმნა |
| CategorySeeder | საწყისი კატეგორიები |
| BrandSeeder | საწყისი ბრენდები |
| MaterialSeeder | საწყისი მასალები |
| ColorSeeder | საწყისი ფერები |
| DeliveryMethodSeeder | მიწოდების მეთოდები |
| ProductSeeder | პროდუქტები და საწყობის მონაცემები |

ინიციალიზაციის პროცესში გამოიყენება:

- Dependency Injection;
- ASP.NET Core Identity;
- IConfiguration;
- Database Transaction;
- Commit;
- Rollback.

DatabaseSeeder აერთიანებს საწყისი მონაცემების
ინიციალიზაციის ოპერაციებს ერთ ტრანზაქციაში.

შეცდომის შემთხვევაში ხორციელდება ტრანზაქციის Rollback.

## 6. საწყისი მონაცემების ინიციალიზაცია

Program.cs ფაილში DatabaseSeeder-ის ავტომატური გაშვება
კონფიგურირებულია Development გარემოსთვის.

ინიციალიზაციამდე მონაცემთა ბაზის სტრუქტურა უნდა შეიქმნას
შესაბამისი მიგრაციის გამოყენებით.

Backend-ის გაშვება:

    dotnet run --project DmdStudios.Api

ცალკე seed.sql სკრიპტი არ გამოიყენება, რადგან საწყისი
მონაცემების ინიციალიზაცია რეალიზებულია Backend-ში.

Production გარემოში საწყისი მონაცემების უსაფრთხო
ინიციალიზაცია საჭიროებს დამატებით კონფიგურაციას.

## 7. უსაფრთხოება

მონაცემთა ბაზასთან კავშირის პარამეტრები და სხვა
კონფიდენციალური მონაცემები არ უნდა გამოქვეყნდეს
საჯარო GitHub რეპოზიტორიაში.

Development გარემოში კონფიდენციალური კონფიგურაციისთვის
გამოიყენება .NET User Secrets.

Production გარემოში გათვალისწინებულია Environment
Variables-ის გამოყენება.

SQL სკრიპტი არ წარმოადგენს მომხმარებელთა რეალური
მონაცემების სარეზერვო ასლს.

## 8. შემოწმების შედეგები

| პარამეტრი | შედეგი |
|---|---|
| Backend Build | წარმატებული |
| PostgreSQL კავშირი | წარმატებული |
| საწყისი მიგრაცია | გამოყენებულია |
| SQL სკრიპტის გენერირება | წარმატებული |
| CREATE TABLE ბრძანებები | 29 |
| schema.sql ზომა | 35 626 ბაიტი |

SQL სკრიპტის სტრუქტურა შემოწმებულია გენერაციისა და
ცხრილების შექმნის ბრძანებების რაოდენობის მიხედვით.

ცალკე ცარიელ მონაცემთა ბაზაზე სკრიპტის შესრულების
ტესტირება ამ შემოწმების ფარგლებში არ ჩატარებულა.

## 9. დამატებითი დოკუმენტაცია

მონაცემთა ბაზის მოდელების, კავშირების, ინდექსებისა
და შეზღუდვების დეტალური აღწერა ხელმისაწვდომია:

    docs/DATABASE.md

არქიტექტურის აღწერა:

    docs/ARCHITECTURE.md

REST API დოკუმენტაცია:

    docs/API.md

## 10. დოკუმენტის ინფორმაცია

- პროექტი: DMD Studios
- მონაცემთა ბაზა: PostgreSQL
- ORM: Entity Framework Core
- ვერსია: 1.0
- თარიღი: 01.12.2026
