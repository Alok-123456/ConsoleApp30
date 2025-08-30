using System;

class UserProfile
{
    
    private string username;
    private string password;
    private string email;

    public UserProfile(string username, string password, string email)
    {
        Username = username;
        Password = password;
        Email = email;
    }

   
    public string Username
    {
        get { return username; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                username = value;
            else
                Console.WriteLine("❌ Invalid username. It cannot be empty.");
        }
    }

    
    public string Password
    {
        get { return "******"; } 
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length >= 6)
                password = value;
            else
                Console.WriteLine("❌ Password must be at least 6 characters long.");
        }
    }

    public string Email
    {
        get { return email; }
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Contains("@"))
                email = value;
            else
                Console.WriteLine("❌ Invalid email address.");
        }
    }

    public void DisplayProfile()
    {
        Console.WriteLine($"Username: {username}");
        Console.WriteLine($"Password: {Password}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine("--------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        UserProfile user1 = new UserProfile("Alice", "secret123", "alice@example.com");
        user1.DisplayProfile();

       
        UserProfile user2 = new UserProfile("Bob", "123", "bobexample.com");
        user2.DisplayProfile();

        
        user2.Password = "mypassword";
        user2.Email = "bob@example.com";
        user2.DisplayProfile();

        Console.ReadLine();
    }
}
