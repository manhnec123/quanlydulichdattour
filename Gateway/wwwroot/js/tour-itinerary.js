// Soạn lịch trình theo ngày (mục 3.2), nằm trong trang soạn tour
import { ApiError, api } from "./api.js";
import { formatCoordinates, parseCoordinates } from "./coordinates.js";
import { el } from "./dom.js";
import { showMessage } from "./forms.js";

const section = document.querySelector("#itinerary");
const list = section.querySelector("ol");
const message = section.querySelector(".message");
const count = section.querySelector("#day-count");
const add = section.querySelector("#add-day");
const save = section.querySelector("#save-itinerary");

let tour = null;

export function showItinerary(newTour) {
  const isSame = tour?.tour_id === newTour.tour_id;
  tour = newTour;
  section.hidden = false;
  // Lưu thông tin chung thì giữ nguyên lịch trình đang soạn dở
  if (!isSame) list.replaceChildren(...(tour.listjson_itineraries ?? []).map(createDay));
  refresh();
}

function createDay(day = {}) {
  const item = el("li");
  const box = el("fieldset");
  box.append(
    el("legend"),
    field("title", "Tiêu đề", el("input"), day.title),
    field("place_name", "Địa điểm (không bắt buộc)", el("input"), day.place_name),
    field("latitude", "Tọa độ (không bắt buộc)", el("input"), formatCoordinates(day),
      "Trên Google Maps, bấm chuột phải vào địa điểm rồi bấm dòng số để sao chép, dán vào đây."),
    field("activities", "Hoạt động trong ngày", el("textarea"), day.activities),
  );

  const actions = el("div", undefined, "actions");
  actions.append(
    button("Lên", () => item.previousElementSibling?.before(item)),
    button("Xuống", () => item.nextElementSibling?.after(item)),
    button("Xóa ngày", () => {
      const filled = [...item.querySelectorAll("input, textarea")].some((input) => input.value.trim());
      if (!filled || confirm("Xóa ngày này khỏi lịch trình?")) item.remove();
    }),
  );
  box.append(actions);
  item.append(box);
  return item;
}

let nextId = 0;
function field(name, label, input, value, hint) {
  const id = `day-field-${nextId++}`;
  const node = el("div", undefined, "field");
  const title = el("label", label);
  title.htmlFor = input.id = id;
  input.dataset.name = name;
  input.value = value ?? "";
  const error = el("small", "", "error-text");
  error.id = `${id}-error`;
  input.setAttribute("aria-describedby", error.id);
  node.append(title, input);
  if (hint) node.append(el("small", hint));
  node.append(error);
  return node;
}

function button(text, onClick) {
  const node = el("button", text, "small");
  node.type = "button";
  node.addEventListener("click", () => {
    onClick();
    refresh();
  });
  return node;
}

function refresh() {
  [...list.children].forEach((item, index) => {
    item.querySelector("legend").textContent = `Ngày ${index + 1}`;
  });
  count.textContent = `Đã soạn ${list.children.length}/${tour.duration_days} ngày. Đủ ngày thì tour mới mở bán được.`;
  add.disabled = list.children.length >= tour.duration_days;
}

function read(item) {
  const day = {};
  for (const input of item.querySelectorAll("[data-name]")) day[input.dataset.name] = input.value.trim() || null;
  const text = day.latitude;
  const point = text ? parseCoordinates(text) : null;
  return { ...day, latitude: point?.latitude ?? null, longitude: point?.longitude ?? null, invalid: Boolean(text && !point) };
}

function showErrors(errors) {
  let first = null;
  [...list.children].forEach((item, index) => {
    for (const input of item.querySelectorAll("[data-name]")) {
      const key = `listjson_itineraries[${index}].${input.dataset.name}`;
      const text = (errors[key] ?? (input.dataset.name === "latitude" ? errors[key.replace("latitude", "longitude")] : null))?.[0] ?? "";
      document.getElementById(`${input.id}-error`).textContent = text;
      input.setAttribute("aria-invalid", String(Boolean(text)));
      if (text) first ??= input;
    }
  });
  first?.focus();
}

add.addEventListener("click", () => {
  const item = createDay();
  list.append(item);
  refresh();
  item.querySelector("input").focus();
});

save.addEventListener("click", async () => {
  save.disabled = true;
  try {
    const days = [...list.children].map(read);
    const wrong = Object.fromEntries(days.flatMap((day, index) =>
      day.invalid ? [[`listjson_itineraries[${index}].latitude`, ["Tọa độ có dạng 16.0544, 108.2022."]]] : []));
    if (Object.keys(wrong).length > 0) throw new ApiError(400, "Có tọa độ chưa đúng dạng.", wrong);

    const body = { tour_id: tour.tour_id, listjson_itineraries: days.map(({ invalid, ...day }) => day) };
    await api("/api-admin/Tours/save-itinerary", { method: "POST", body });
    showErrors({});
    showMessage(message, "Đã lưu lịch trình.");
  } catch (error) {
    showErrors(error.errors ?? {});
    showMessage(message, error.message, true);
  } finally {
    save.disabled = false;
  }
});
