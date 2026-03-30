using System;

namespace LoginTask
{
    public class InvalidUsernameException : Exception
    {
        public InvalidUsernameException() : base("Username bos ola bilmz veya uc simvoldan az olmamalıdır.") {
        }
        public InvalidUsernameException(string message) : base(message) { }
    }

    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() : base("Password boş ola bilmez veya alti simvoldan az olmamalıdır.") { }
        public InvalidPasswordException(string message) : base(message) { }
    }

    public class UserNotFoundException : Exception
    {
        public UserNotFoundException() : base("İstifadeci tapılmadı.") {
        }
        public UserNotFoundException(string username) : base($"Sistemde '{username}' adlı istifadeci mövcud deyil.") 
        { }
    }

    public class IncorrectPasswordException : Exception
    {
        public int AttemptsLeft { get; }
        public IncorrectPasswordException(int attemptsLeft)
            : base($"Şifre yanlışdır. qlan cehd saylari: {attemptsLeft}")
        {
            AttemptsLeft = attemptsLeft;
        }
    }

    public class AccountLockedException : Exception
    {
        public AccountLockedException() : base("Hesab çox sayda uğursuz cehde görə bloklanıb.") { }
    }
}