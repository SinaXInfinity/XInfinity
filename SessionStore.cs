using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace XInfinity;

/// <summary>
/// Stores a server-issued session token encrypted with Windows DPAPI.
/// This class deliberately does not store passwords.
/// The authentication API should call Save only after successful sign-in,
/// and Clear after sign-out or a rejected/revoked session.
/// </summary>
internal static class SessionStore
{
    private static readonly string SessionPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "XInfinity",
        "session.bin");

    public static void Save(string sessionToken)
    {
        if (string.IsNullOrWhiteSpace(sessionToken))
            throw new ArgumentException("A non-empty session token is required.", nameof(sessionToken));

        byte[] plainBytes = Encoding.UTF8.GetBytes(sessionToken);
        byte[] protectedBytes = ProtectedData.Protect(
            plainBytes, optionalEntropy: null, scope: DataProtectionScope.CurrentUser);

        string? directory = Path.GetDirectoryName(SessionPath);
        if (directory is null)
            throw new InvalidOperationException("Could not resolve the session directory.");

        Directory.CreateDirectory(directory);
        string temporaryPath = SessionPath + ".tmp";

        try
        {
            File.WriteAllBytes(temporaryPath, protectedBytes);
            if (File.Exists(SessionPath))
                File.Delete(SessionPath);
            File.Move(temporaryPath, SessionPath);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);

            CryptographicOperations.ZeroMemory(plainBytes);
        }
    }

    public static string? Load()
    {
        if (!File.Exists(SessionPath))
            return null;

        try
        {
            byte[] protectedBytes = File.ReadAllBytes(SessionPath);
            byte[] plainBytes = ProtectedData.Unprotect(
                protectedBytes, optionalEntropy: null, scope: DataProtectionScope.CurrentUser);

            try
            {
                string token = Encoding.UTF8.GetString(plainBytes);
                return string.IsNullOrWhiteSpace(token) ? null : token;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plainBytes);
            }
        }
        catch (CryptographicException)
        {
            // The token may belong to another Windows user or be corrupted.
            Clear();
            return null;
        }
        catch (IOException)
        {
            return null;
        }
    }

    public static void Clear()
    {
        try
        {
            if (File.Exists(SessionPath))
                File.Delete(SessionPath);
        }
        catch (IOException)
        {
            // A later cleanup attempt can remove a locked session file.
        }
        catch (UnauthorizedAccessException)
        {
            // Do not crash the application during sign-out.
        }
    }
}
