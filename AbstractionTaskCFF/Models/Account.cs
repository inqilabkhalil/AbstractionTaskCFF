namespace AbstractionTaskCFF.Models;

public abstract class Account
{
    public static bool CheckPassword(string password)
    {
        string newPassword = password;
        bool lengthPass = newPassword.Length >= 8;
        bool hasUpper = newPassword.Any(char.IsUpper);
        bool hasLower = newPassword.Any(char.IsLower);
        bool hasDigit = newPassword.Any(char.IsDigit);
        if (lengthPass && hasLower && hasUpper && hasLower && hasDigit)
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }
    
}