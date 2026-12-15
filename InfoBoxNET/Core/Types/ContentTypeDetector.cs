namespace InfoBoxNET.Core.Types
{
    using System;


    public enum ContentType
    {
        Unknown,
        Pdf,
        Jpeg,
        Png,
        Gif,
        Bmp,
        Tiff,
        WebP,
        Zip,
        Rar,
        SevenZip,
        Xml
    }

    public static class ContentTypeDetector
    {
        public static ContentType Detect(ReadOnlySpan<byte> data)
        {
            if (data.Length >= 4 && data[..4].SequenceEqual("%PDF"u8))
            {
                return ContentType.Pdf;
            }

            if (data.Length >= 3 &&
                data[..3].SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF }))
            {
                return ContentType.Jpeg;
            }
            if (data.Length >= 8 && data[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            {
                return ContentType.Png;
            }

            if (data.Length >= 6 && (data[..6].SequenceEqual("GIF87a"u8) || data[..6].SequenceEqual("GIF89a"u8)))
            {
                return ContentType.Gif;
            }

            if (data.Length >= 2 && data[..2].SequenceEqual("BM"u8))
            {
                return ContentType.Bmp;
            }

            if (data.Length >= 4 && (data[..4].SequenceEqual(new byte[] { 0x49, 0x49, 0x2A, 0x00 }) || data[..4].SequenceEqual(new byte[] { 0x4D, 0x4D, 0x00, 0x2A })))
            {
                return ContentType.Tiff;
            }

            if (data.Length >= 12 && data[..4].SequenceEqual("RIFF"u8) && data.Slice(8, 4).SequenceEqual("WEBP"u8))
            {
                return ContentType.WebP;
            }

            if (data.Length >= 4 && data[..4].SequenceEqual(new byte[] { 0x50, 0x4B, 0x03, 0x04 }))
            {
                return ContentType.Zip;
            }

            if (data.Length >= 7 && data[..7].SequenceEqual("Rar!\x1A\x07"u8))
            {
                return ContentType.Rar;
            }

            if (data.Length >= 6 && data[..6].SequenceEqual(new byte[] { 0x37, 0x7A, 0xBC, 0xAF, 0x27, 0x1C }))
            {
                return ContentType.SevenZip;
            }

            if (data.Length >= 5 && data[..5].SequenceEqual("<?xml"u8))
            {
                return ContentType.Xml;
            }

            return ContentType.Unknown;
        }
    }


    public static class ContentTypeExtensions
    {
        public static string GetMimeType(this ContentType type)
        {
            return type switch
            {
                ContentType.Pdf => "application/pdf",
                ContentType.Jpeg => "image/jpeg",
                ContentType.Png => "image/png",
                ContentType.Gif => "image/gif",
                ContentType.Bmp => "image/bmp",
                ContentType.Tiff => "image/tiff",
                ContentType.WebP => "image/webp",
                ContentType.Zip => "application/zip",
                ContentType.Rar => "application/vnd.rar",
                ContentType.SevenZip => "application/x-7z-compressed",
                ContentType.Xml => "application/xml",
                _ => "application/octet-stream"
            };
        }
    }

}
