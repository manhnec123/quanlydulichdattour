// Tạo phần tử bằng textContent nên dữ liệu có chứa thẻ HTML cũng không chạy được.
export function el(tag, text, className) {
  const node = document.createElement(tag);
  if (text !== undefined) node.textContent = text;
  if (className) node.className = className;
  return node;
}

export const money = (value) => `${new Intl.NumberFormat("vi-VN").format(value)} đ`;

export const date = (value) => new Intl.DateTimeFormat("vi-VN").format(new Date(value));

// Ảnh; thiếu ảnh hoặc ảnh hỏng thì hiện ô chữ thay thế.
export function photo(url, alt, className = "") {
  const empty = () => el("span", "Chưa có ảnh", `photo ${className}`);
  if (!url) return empty();
  const image = el("img", undefined, `photo ${className}`);
  image.alt = alt;
  image.loading = "lazy";
  image.addEventListener("error", () => image.replaceWith(empty()));
  image.src = url;
  return image;
}
