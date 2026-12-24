using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BLL
{
    public static class TextTool
    {
        /// <summary>Viết thường, bỏ dấu tiếng Việt, bỏ ký tự đặc biệt: "Đà Nẵng!" thành "da nang".
        /// Dùng cho cả dữ liệu lưu và từ khóa tìm kiếm nên hai bên luôn khớp nhau.</summary>
        public static string ToSearchText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            var result = new StringBuilder();
            foreach (var letter in text.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark) result.Append(letter);
            }
            return Regex.Replace(result.ToString(), "[^a-z0-9-]+", " ").Trim();
        }
    }
}
