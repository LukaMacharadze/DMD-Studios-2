namespace DmdStudios.Tests.Helpers;

public static class TestUsers
{
    public const string Password = "IntegrationTest!2026";

    public static class Admin
    {
        public const string Email = "admin@integration.test";
        public const string FirstName = "Test";
        public const string LastName = "Administrator";
        public const string Role = "Admin";
    }

    public static class Manager
    {
        public const string Email = "manager@integration.test";
        public const string FirstName = "Test";
        public const string LastName = "Manager";
        public const string Role = "Manager";
    }

    public static class Customer
    {
        public const string Email = "customer@integration.test";
        public const string FirstName = "Test";
        public const string LastName = "Customer";
        public const string Role = "Customer";
    }

    public static class SecondCustomer
    {
        public const string Email = "customer2@integration.test";
        public const string FirstName = "Second";
        public const string LastName = "Customer";
        public const string Role = "Customer";
    }
}