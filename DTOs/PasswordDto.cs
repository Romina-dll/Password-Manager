

namespace passwordManager.DTOs;

/// <summary>
/// Adding new password entry(password encrypted before storage)
/// </summary>
public record AddPasswordDto(
    int UserId,
    string Category,
    string App,
    string Username,
    string Password
);

///<summary>
/// Payload the client sends when updating an existing password entry
///</summary>
public record UpdatePasswordEntryDto(
    string Category,
    string App,
    string Username,
    string Password
);

/// <summary>
/// Response (password returned encrypted)
/// </summary>
public record PasswordEntryResponseDto(
    int Id,
    int UserId,
    string Category,
    string App,
    string Username,
    string EncryptPassword
);

/// <summary>
/// Response (password returned decrypted)
/// with explicite request via the /decrypt endpoint
/// </summary>
public record PasswordEntryDecryptedResponseDto(
    int Id,
    int UserId,
    string Category,
    string App,
    string Username,
    string EncryptPassword,
    string DecryptPassword
);

