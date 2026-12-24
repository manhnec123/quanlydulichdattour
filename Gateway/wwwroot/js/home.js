// Trang tìm tour (mục 4.1, 4.2). Điều kiện lọc nằm trên địa chỉ trang nên gửi link hoặc bấm Quay lại vẫn giữ nguyên.
import { api } from "./api.js";
import { date, el, money, photo } from "./dom.js";
import { showMessage } from "./forms.js";
import "./layout.js";
import { createPager } from "./pager.js";

const params = new URLSearchParams(location.search);
const form = document.querySelector("#search");
const message = document.querySelector("#message");
const list = document.querySelector("#tours");
const pagerBox = document.querySelector(".pager");

for (const input of form.elements) if (input.name) input.value = params.get(input.name) ?? "";

// Bỏ các ô trống để địa chỉ trang gọn
form.addEventListener("submit", () => {
  for (const input of form.elements) if (input.name && !input.value) input.disabled = true;
  addEventListener("pageshow", () => [...form.elements].forEach((input) => { input.disabled = false; }), { once: true });
});

const pager = createPager(pagerBox, "tour", () => {
  params.set("trang", pager.page);
  location.search = params;
}, Math.max(1, Number.parseInt(params.get("trang"), 10) || 1));

function toCard(tour) {
  const card = el("li", undefined, "card tour");
  const title = el("h2");
  const link = el("a", tour.tour_name);
  link.href = `chi-tiet-tour.html?id=${encodeURIComponent(tour.tour_id)}`;
  title.append(link);
  const seats = tour.seats_left > 5 ? `còn ${tour.seats_left} chỗ` : tour.seats_left > 0 ? `chỉ còn ${tour.seats_left} chỗ` : "hết chỗ";
  const body = el("div");
  body.append(
    title,
    el("p", `${tour.location}, ${tour.duration_days} ngày`),
    el("p", `Đi ${date(tour.next_start_date)}, ${seats}`, tour.seats_left <= 5 ? "few" : undefined),
    el("p", `Từ ${money(tour.price_from)}`, "price"),
  );
  card.append(photo(tour.cover_url, ""), body);
  return card;
}

try {
  const number = (name) => (params.get(name) ? Number(params.get(name)) : null);
  const result = await api("/api-nguoidung/Tours/search", {
    method: "POST",
    body: {
      page: pager.page,
      pageSize: 12,
      keyword: params.get("tu-khoa"),
      price_from: number("gia-tu"),
      price_to: number("gia-den"),
      start_from: params.get("tu-ngay") || null,
      sort: params.get("sap-xep"),
    },
  });
  pager.update(result);
  pagerBox.hidden = result.totalItems <= result.pageSize;
  list.append(...result.data.map(toCard));
  showMessage(message, result.totalItems > 0 ? "" : "Không có tour nào phù hợp. Thử đổi địa điểm hoặc nới khoảng giá.");
} catch (error) {
  const detail = Object.values(error.errors ?? {}).flat()[0];
  showMessage(message, detail ?? error.message, true);
}
