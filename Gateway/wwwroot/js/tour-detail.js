// Trang chi tiết tour cho khách (mục 4.3, 4.4)
import { api } from "./api.js";
import { date, el, money, photo } from "./dom.js";
import { showMessage } from "./forms.js";
import { user } from "./layout.js";
import { showMap } from "./map.js";

const $ = (selector) => document.querySelector(selector);
const isStaff = Boolean(user) && user.role !== "Customer";

function showGallery(images, name) {
  const gallery = $("#gallery");
  if (images.length === 0) return gallery.append(photo(null, ""));
  gallery.append(photo(images[0].image_url, name));
  if (images.length === 1) return;

  const thumbs = el("div", undefined, "actions");
  images.forEach((image, index) => {
    const button = el("button", undefined, "thumb-button");
    button.type = "button";
    button.setAttribute("aria-label", `Xem ảnh ${index + 1}`);
    button.setAttribute("aria-pressed", String(index === 0));
    button.append(photo(image.image_url, "", "thumb"));
    button.addEventListener("click", () => {
      const next = photo(image.image_url, `${name}, ảnh ${index + 1}`);
      gallery.firstChild.replaceWith(next);
      for (const item of thumbs.children) item.setAttribute("aria-pressed", String(item === button));
    });
    thumbs.append(button);
  });
  gallery.append(thumbs);
}

function toDepartureRow(item) {
  const row = el("tr");
  const day = el("th", date(item.start_date));
  day.scope = "row";
  const action = el("td");
  if (item.seats_left === 0) action.textContent = "Hết chỗ";
  else if (isStaff) action.textContent = "Dành cho khách";
  else {
    const link = el("a", "Đặt tour", "button primary small");
    link.href = `dat-tour.html?chuyen=${encodeURIComponent(item.departure_id)}`;
    link.setAttribute("aria-label", `Đặt chuyến ngày ${date(item.start_date)}`);
    action.append(link);
  }
  row.append(day, el("td", date(item.end_date)), el("td", money(item.adult_price)), el("td", money(item.child_price)),
    el("td", String(item.seats_left), item.seats_left <= 5 ? "few" : undefined), action);
  return row;
}

function toDay(day) {
  const item = el("li");
  item.append(el("h3", `Ngày ${day.day_number}: ${day.title}`));
  if (day.place_name) item.append(el("p", day.place_name, "place"));
  item.append(el("p", day.activities, "prose"));
  return item;
}

function toReview(review) {
  const item = el("li");
  item.append(el("strong", `${review.full_name}, ${review.rating}/5 sao`), el("small", date(review.created_at)));
  if (review.comment) item.append(el("p", review.comment, "prose"));
  if (review.reply) item.append(el("p", `Công ty phản hồi: ${review.reply}`, "reply"));
  return item;
}

// Ưu tiên các điểm trong lịch trình; không có thì dùng tọa độ chung của tour
function getPoints(tour) {
  const points = (tour.listjson_itineraries ?? [])
    .filter((day) => day.latitude != null)
    .map((day) => ({ lat: day.latitude, lng: day.longitude, label: day.day_number, title: day.place_name ?? day.title }));
  if (points.length === 0 && tour.latitude != null)
    points.push({ lat: tour.latitude, lng: tour.longitude, label: 1, title: tour.location });
  return points;
}

function show(tour) {
  document.title = `${tour.tour_name} | Đặt tour du lịch`;
  $("#tour h1").textContent = tour.tour_name;
  const rating = tour.review_count > 0
    ? `, ${tour.average_rating.toLocaleString("vi-VN", { maximumFractionDigits: 1 })}/5 sao từ ${tour.review_count} đánh giá`
    : "";
  $("#summary").textContent = `${tour.location}, ${tour.duration_days} ngày${rating}`;
  $("#description").textContent = tour.description ?? "";
  showGallery(tour.listjson_images ?? [], tour.tour_name);

  const departures = tour.listjson_departures ?? [];
  $("#departures").append(...departures.map(toDepartureRow));
  $("#departure-box").hidden = departures.length === 0;
  $("#no-departure").hidden = departures.length > 0;

  $("#days").append(...(tour.listjson_itineraries ?? []).map(toDay));

  const reviews = tour.listjson_reviews ?? [];
  $("#reviews").append(...(reviews.length > 0 ? reviews.map(toReview) : [el("li", "Chưa có đánh giá nào.")]));

  const points = getPoints(tour);
  $("#map-section").hidden = points.length === 0;
  if (points.length > 0) showMap($("#map"), points);
  $("#tour").hidden = false;
}

// Đến từ trang tìm tour thì quay lại đúng kết quả đang xem
if (document.referrer.startsWith(`${location.origin}/index.html?`)) $("#back").href = document.referrer;

const id = new URLSearchParams(location.search).get("id");
try {
  show(await api(`/api-nguoidung/Tours/get-by-id/${encodeURIComponent(id || "khong-co")}`));
  showMessage($("#message"), "");
} catch (error) {
  showMessage($("#message"), error.message, true);
}
