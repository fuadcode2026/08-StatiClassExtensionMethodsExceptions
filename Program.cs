using System;

namespace LoginTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LoginSystem system = new LoginSystem();

            while (true)
            {
                try
                {
                    Console.Write("Username daxil edin: ");
                    string username = Console.ReadLine();

                    Console.Write("Password daxil edin: ");
                    string password = Console.ReadLine();

                    if (system.Login(username, password))
                    {
                        break; // eger ugurlu dovr olsa dovru dayandiririq
                    }
                }
                catch (InvalidUsernameException ex)
                {
                    Console.WriteLine($"ERROR: {ex.Message}");
                }
                catch (InvalidPasswordException ex)
                {
                    Console.WriteLine($"ERROR: {ex.Message}");
                }
                catch (UserNotFoundException ex)
                {
                    Console.WriteLine($"ERROR: {ex.Message}");
                    system.ShowAvailableUsers();
                }
                catch (IncorrectPasswordException ex)
                {
                    Console.WriteLine($"WARNING: {ex.Message}");
                }
                catch (AccountLockedException ex)
                {
                    Console.WriteLine($"CRITICAL: {ex.Message}. Please contact admin.");
                    break; // Hesab bloklandığı üçün proqramı dayandırirq
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"UNEXPECTED ERROR: {ex.Message}");
                }
            }

            Console.WriteLine("Sistemden cixmaq ucun duymeye basiriq");
            Console.ReadKey();
        }
    }
}