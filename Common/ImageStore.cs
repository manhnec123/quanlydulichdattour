using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Model;

namespace Common
{
    /// <summary>Lưu ảnh tải lên vào thư mục uploads ở gốc solution. AdminAPI ghi, Gateway đọc để hiển thị.</summary>
    public static class ImageStore
    {
        private const long MaxBytes = 5 * 1024 * 1024;

        public static string GetFolder(IHostEnvironment environment)
        {
            var root = Directory.GetParent(environment.ContentRootPath)?.FullName ?? environment.ContentRootPath;
            return Directory.CreateDirectory(Path.Combine(root, "uploads")).FullName;
        }

        /// <returns>Đường dẫn dùng trên trang web, ví dụ /uploads/abc.jpg</returns>
        public static async Task<string> SaveAsync(IFormFile file, IHostEnvironment environment)
        {
            if (file == null || file.Length == 0) throw new BusinessException("Vui lòng chọn ảnh.");
            if (file.Length > MaxBytes) throw new BusinessException("Ảnh tối đa 5 MB.");

            using var memory = new MemoryStream();
            await file.CopyToAsync(memory);
            var bytes = memory.ToArray();

            // Xét nội dung thật của file, không tin tên file hay kiểu file do trình duyệt gửi
            var extension = GetExtension(bytes) ?? throw new BusinessException("Chỉ nhận ảnh JPG, PNG hoặc WEBP.");

            // Tự đặt tên mới để không trùng và không ghi ra ngoài thư mục uploads
            var name = $"{Guid.NewGuid():N}{extension}";
            await File.WriteAllBytesAsync(Path.Combine(GetFolder(environment), name), bytes);
            return $"/uploads/{name}";
        }

        private static string GetExtension(ReadOnlySpan<byte> bytes)
        {
            if (bytes.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
            if (bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return ".png";
            if (bytes.Length > 12 && bytes.StartsWith("RIFF"u8) && bytes.Slice(8, 4).SequenceEqual("WEBP"u8)) return ".webp";
            return null;
        }
    }
}
