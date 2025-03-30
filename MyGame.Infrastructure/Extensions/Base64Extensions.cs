namespace MyGame.Infrastructure.Extensions;

public static class Base64Extensions
{
    public static byte[]? DeserializeBase64(this string? base64)
    {
        if (base64 == null) return null;

        Span<byte> buffer = new(new byte[base64.Length]);
        if (Convert.TryFromBase64String(base64, buffer, out _))
            return buffer.ToArray();

        return null;
    }
}
