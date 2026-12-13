namespace ToolshopTests.TestData;

/// <summary>Demo accounts published by the Practice Software Testing site for testing.</summary>
public static class Users
{
    public const string CustomerEmail = "customer2@practicesoftwaretesting.com";
    public const string CustomerPassword = "welcome01";
    public const string CustomerName = "Jack Howe";

    /// <summary>
    /// Negative tests use an address with no account. The site locks a real account after
    /// repeated failed logins, which would break every other test that signs in with it.
    /// </summary>
    public const string UnknownEmail = "no-such-user@example.com";
}
