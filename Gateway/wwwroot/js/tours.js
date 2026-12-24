// Danh sách tour cho nhân viên và Admin
import { api } from "./api.js";
import { el, photo } from "./dom.js";
import { showMessage } from "./forms.js";
import { allowed } from "./layout.js";
import { createPager } from "./pager.js";
import { TOUR_STATUS } from "./tour-status.js";

const filter = document.querySelector("#filter");
const rows = document.querySelector("#rows");
const message = document.querySelector("#list-message");
const pager = createPager(document.querySelector(".pager"), "tour", () => load());

async function load(notice = "") {
  const { keyword, status, kind } = filter.elements;
  try {
    const result = await api("/api-admin/Tours/search", {
      method: "POST",
      body: {
        page: pager.page,
        pageSize: 20,
        keyword: keyword.value.trim(),
        status: status.value,
        is_template: kind.value === "" ? null : kind.value === "template",
      },
    });
    if (!pager.update(result)) return load(notice);
    rows.replaceChildren(...result.data.map(toRow));
    showMessage(message, notice || (result.totalItems === 0 ? "Không có tour nào phù hợp." : ""));
  } catch (error) {
    showMessage(message, error.message, true);
  }
}

function toRow(tour) {
  const row = el("tr");
  const name = el("th", undefined, "wrap-text");
  name.scope = "row";
  const link = el("a", tour.tour_name);
  link.href = `ql-tour-sua.html?id=${encodeURIComponent(tour.tour_id)}`;
  name.append(link, el("small", `${tour.tour_code}, ${tour.location}`));

  const image = el("td");
  image.append(photo(tour.cover_url, "", "thumb"));

  const actions = el("div", undefined, "actions");
  if (!tour.is_template) {
    actions.append(tour.status === "Published"
      ? action("Ẩn", tour, () => setStatus(tour, "Hidden", `Đã ẩn tour ${tour.tour_name}.`))
      : action("Mở bán", tour, () => setStatus(tour, "Published", `Đã mở bán tour ${tour.tour_name}.`)));
  }
  actions.append(action("Xóa", tour, () => {
    if (confirm(`Xóa hẳn tour ${tour.tour_name} cùng lịch trình và các chuyến của tour?`))
      run("/api-admin/Tours/delete-tour", { tour_id: tour.tour_id }, `Đã xóa tour ${tour.tour_name}.`);
  }));
  const last = el("td");
  last.append(actions);

  row.append(
    image,
    name,
    el("td", `${tour.duration_days} ngày`),
    el("td", tour.is_template ? "" : String(tour.open_departures)),
    el("td", tour.is_template ? "Tour mẫu" : TOUR_STATUS[tour.status], tour.status === "Published" ? "state-ok" : undefined),
    last,
  );
  return row;
}

function action(text, tour, onClick) {
  const button = el("button", text, "small");
  button.type = "button";
  button.setAttribute("aria-label", `${text} ${tour.tour_name}`);
  button.addEventListener("click", onClick);
  return button;
}

const setStatus = (tour, status, notice) => run("/api-admin/Tours/set-status", { tour_id: tour.tour_id, status }, notice);

async function run(path, body, notice) {
  try {
    await api(path, { method: "POST", body });
    await load(notice);
  } catch (error) {
    showMessage(message, error.message, true);
  }
}

if (allowed) {
  filter.addEventListener("submit", (event) => {
    event.preventDefault();
    pager.reset();
    load();
  });
  load();
}
