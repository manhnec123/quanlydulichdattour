// Ngày khởi hành, số chỗ và giá (mục 3.3), nằm trong trang soạn tour
import { api } from "./api.js";
import { date, el, money } from "./dom.js";
import { handleForm, showMessage } from "./forms.js";

const STATUS = { Open: "Nhận khách", Closed: "Ngừng nhận", Cancelled: "Đã hủy", Completed: "Đã kết thúc" };

const section = document.querySelector("#departures");
const rows = section.querySelector("tbody");
const listMessage = section.querySelector("#departure-message");
const form = section.querySelector("form");
const title = section.querySelector("#departure-title");
const cancel = section.querySelector("#cancel-edit");

let tour = null;
let editing = null;

export async function showDepartures(newTour) {
  tour = newTour;
  section.hidden = tour.is_template;
  if (tour.is_template) return;
  if (!editing && !form.elements.capacity.value) form.elements.capacity.value = tour.default_capacity;
  await load();
}

async function load(notice = "") {
  try {
    const list = await api(`/api-admin/Departures/get-by-tour/${encodeURIComponent(tour.tour_id)}`);
    rows.replaceChildren(...list.map(toRow));
    showMessage(listMessage, notice || (list.length === 0 ? "Tour chưa có chuyến nào." : ""));
  } catch (error) {
    showMessage(listMessage, error.message, true);
  }
}

function toRow(item) {
  const row = el("tr");
  const day = el("th", date(item.start_date));
  day.scope = "row";
  const actions = el("div", undefined, "actions");
  const editable = ["Open", "Closed"].includes(item.status) && new Date(item.start_date) > new Date();
  if (editable) {
    actions.append(
      button("Sửa", item, () => edit(item)),
      item.status === "Open"
        ? button("Ngừng nhận", item, () => run("set-status", { departure_id: item.departure_id, status: "Closed" }))
        : button("Nhận khách", item, () => run("set-status", { departure_id: item.departure_id, status: "Open" })),
    );
  }
  if (item.seats_taken === 0) {
    actions.append(button("Xóa", item, () => {
      if (confirm(`Xóa chuyến ngày ${date(item.start_date)}?`)) run("delete-departure", { departure_id: item.departure_id });
    }));
  }
  const last = el("td");
  last.append(actions);
  row.append(
    day,
    el("td", date(item.end_date)),
    el("td", `${item.seats_taken}/${item.capacity}`),
    el("td", money(item.adult_price)),
    el("td", money(item.child_price)),
    el("td", STATUS[item.status], item.status === "Open" ? "state-ok" : undefined),
    last,
  );
  return row;
}

function button(text, item, onClick) {
  const node = el("button", text, "small");
  node.type = "button";
  node.setAttribute("aria-label", `${text} chuyến ngày ${date(item.start_date)}`);
  node.addEventListener("click", onClick);
  return node;
}

async function run(action, body) {
  try {
    const { message } = await api(`/api-admin/Departures/${action}`, { method: "POST", body });
    if (editing?.departure_id === body.departure_id) stopEditing();
    await load(message);
  } catch (error) {
    showMessage(listMessage, error.message, true);
  }
}

function edit(item) {
  editing = item;
  title.textContent = `Sửa chuyến ngày ${date(item.start_date)}`;
  cancel.hidden = false;
  form.elements.start_date.value = item.start_date.slice(0, 10);
  for (const name of ["capacity", "adult_price", "child_price"]) form.elements[name].value = item[name];
  showPrices();
  form.elements.start_date.focus();
}

function stopEditing() {
  editing = null;
  title.textContent = "Thêm chuyến";
  cancel.hidden = true;
  form.reset();
  form.elements.capacity.value = tour.default_capacity;
  showPrices();
}

// Hiện giá có dấu chấm ngay dưới ô nhập để dễ kiểm tra số 0
function showPrices() {
  for (const name of ["adult_price", "child_price"]) {
    const value = form.elements[name].value;
    form.querySelector(`#${name}-hint`).textContent = value === "" ? "" : money(value);
  }
}

form.addEventListener("input", showPrices);
cancel.addEventListener("click", stopEditing);

handleForm(form, async (values) => {
  const number = (value) => (value === "" ? null : Number(value));
  const body = {
    departure_id: editing?.departure_id,
    tour_id: tour.tour_id,
    start_date: values.start_date || null,
    capacity: number(values.capacity),
    adult_price: number(values.adult_price),
    child_price: number(values.child_price),
  };
  const { message } = await api(`/api-admin/Departures/${editing ? "update" : "create"}-departure`, { method: "POST", body });
  stopEditing();
  await load(message);
});
