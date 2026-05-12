using System.Text;

namespace passwordManager.Helpers;


/// <summary>
/// Handles Based64 encoding and decoding of passwords(ASCII to Base64 and back)
/// </summary> text password to Base64
public static class PasswordEncryptionHelper{
    
    /// <summary>
    /// Encrypts a password by converting it to Base64
    /// </summary>
    public static string Encrypt(string plainTextPassword){
        var bytes = Encoding.UTF8.GetBytes(plainTextPassword);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Decodes a Base64 encoded password back to plain text
    /// </summary>
    public static string Decrypt(string encryptedPassword){
        var bytes = Convert.FromBase64String(encryptedPassword);
        return Encoding.ASCII.GetString(bytes);
    }
}