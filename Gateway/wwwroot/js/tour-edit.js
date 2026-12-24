// Thêm và sửa thông tin chung của tour
import { api } from "./api.js";
import { el, photo } from "./dom.js";
import { handleForm, showMessage } from "./forms.js";
import { allowed } from "./layout.js";
import { parseCoordinates } from "./coordinates.js";
import { showDepartures } from "./tour-departures.js";
import { showItinerary } from "./tour-itinerary.js";
import { TOUR_STATUS } from "./tour-status.js";

const MAX_IMAGES = 10;
const params = new URLSearchParams(location.search);
const form = document.querySelector("#tour");
const message = form.querySelector(".message");
const publish = document.querySelector("#publish");
const publishMessage = document.querySelector("#publish-message");
const list = document.querySelector("#images");
const picker = document.querySelector("#file");
const pickerError = document.querySelector("#file-error");
let tourId = params.get("id");
let status = "Draft";
let images = []; // danh sách đường dẫn, ảnh đầu là ảnh bìa

const toNumber = (value) => (value === "" ? null : Number(value));

function show(tour) {
  document.querySelector("h1").textContent = tour.tour_name;
  showStatus(tour);
  for (const name of ["tour_code", "tour_name", "location", "description", "duration_days", "default_capacity", "latitude", "longitude"])
    form.elements[name].value = tour[name] ?? "";
  form.elements.is_template.checked = tour.is_template;
  images = (tour.listjson_images ?? []).map((image) => image.image_url);
  showImages();
  showItinerary(tour);
  showDepartures(tour);
}

function showStatus(tour) {
  status = tour.status;
  document.querySelector("#state").textContent = tour.is_template ? "Tour mẫu" : TOUR_STATUS[status];
  publish.hidden = tour.is_template;
  publish.textContent = status === "Published" ? "Ẩn tour" : "Mở bán";
}

function showImages() {
  list.replaceChildren(...images.map((url, index) => {
    const item = el("li");
    const actions = el("div", undefined, "actions");
    if (index === 0) actions.append(el("strong", "Ảnh bìa"));
    else actions.append(imageButton("Làm bìa", index, () => images.unshift(...images.splice(index, 1))));
    actions.append(imageButton("Bỏ", index, () => images.splice(index, 1)));
    item.append(photo(url, `Ảnh ${index + 1} của tour`), actions);
    return item;
  }));
  picker.disabled = images.length >= MAX_IMAGES;
}

function imageButton(text, index, change) {
  const button = el("button", text);
  button.type = "button";
  button.setAttribute("aria-label", `${text} ảnh ${index + 1}`);
  button.addEventListener("click", () => {
    change();
    showImages();
  });
  return button;
}

async function upload() {
  const submit = form.querySelector("button[type=submit]");
  pickerError.textContent = "";
  submit.disabled = true; // chờ tải ảnh xong mới cho lưu
  try {
    for (const file of [...picker.files].slice(0, MAX_IMAGES - images.length)) {
      const data = new FormData();
      data.append("file", file);
      const { image_url } = await api("/api-admin/Tours/upload", { method: "POST", form: data });
      images.push(image_url);
      showImages();
    }
  } catch (error) {
    pickerError.textContent = error.message;
  } finally {
    picker.value = "";
    submit.disabled = false;
  }
}

async function start() {
  picker.addEventListener("change", upload);

  // Dán "16.0544, 108.2022" vào ô vĩ độ thì tự tách sang ô kinh độ
  form.elements.latitude.addEventListener("paste", (event) => {
    const point = parseCoordinates(event.clipboardData.getData("text"));
    if (!point) return;
    event.preventDefault();
    form.elements.latitude.value = point.latitude;
    form.elements.longitude.value = point.longitude;
  });

  publish.addEventListener("click", async () => {
    publish.disabled = true;
    try {
      const body = { tour_id: tourId, status: status === "Published" ? "Hidden" : "Published" };
      showStatus(await api("/api-admin/Tours/set-status", { method: "POST", body }));
      showMessage(publishMessage, status === "Published" ? "Tour đã mở bán, khách nhìn thấy ngay." : "Đã ẩn tour.");
    } catch (error) {
      showMessage(publishMessage, error.message, true);
    } finally {
      publish.disabled = false;
    }
  });

  handleForm(form, async (values, done) => {
    const body = {
      ...values,
      tour_id: tourId,
      duration_days: toNumber(values.duration_days),
      default_capacity: toNumber(values.default_capacity),
      latitude: toNumber(values.latitude),
      longitude: toNumber(values.longitude),
      is_template: form.elements.is_template.checked,
      listjson_images: images.map((image_url) => ({ image_url })),
    };
    const tour = await api(`/api-admin/Tours/${tourId ? "update-tour" : "create-tour"}`, { method: "POST", body });
    const isNew = !tourId;
    tourId = tour.tour_id;
    history.replaceState(null, "", `?id=${encodeURIComponent(tourId)}`);
    show(tour);
    done(isNew ? "Đã tạo tour ở trạng thái nháp." : "Đã lưu tour.");
    message.scrollIntoView({ block: "center" });
  });

  if (!tourId) return;
  try {
    show(await api(`/api-admin/Tours/get-by-id/${encodeURIComponent(tourId)}`));
  } catch (error) {
    form.replaceChildren(message);
    showMessage(message, error.message, true);
  }
}

if (allowed) start();
