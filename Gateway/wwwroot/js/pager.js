// Nút chuyển trang dùng chung cho các bảng. Trong .html cần: <div class="pager"></div>
import { el } from "./dom.js";

export function createPager(node, unit, onChange, start = 1) {
  let page = start;
  const info = el("span", "");
  info.id = "page-info";
  const button = (text, step) => {
    const item = el("button", text, "small");
    item.type = "button";
    item.addEventListener("click", () => {
      page += step;
      onChange();
    });
    return item;
  };
  const previous = button("Trang trước", -1);
  const next = button("Trang sau", 1);
  node.append(previous, info, next);

  return {
    get page() { return page; },
    reset() { page = 1; },
    // Trả về false nếu trang hiện tại đã trống (vừa xóa dòng cuối) và cần tải lại trang trước.
    update({ totalItems, pageSize, data }) {
      if (data.length === 0 && page > 1) {
        page -= 1;
        return false;
      }
      const pages = Math.max(1, Math.ceil(totalItems / pageSize));
      info.textContent = `Trang ${page}/${pages}, tổng ${totalItems} ${unit}`;
      previous.disabled = page <= 1;
      next.disabled = page >= pages;
      return true;
    },
  };
}
