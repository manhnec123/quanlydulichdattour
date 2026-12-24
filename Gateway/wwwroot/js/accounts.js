import { api } from "./api.js";
import { ROLE_NAMES } from "./auth.js";
import { date, el } from "./dom.js";
import { handleForm, showMessage } from "./forms.js";
import { allowed, user as me } from "./layout.js";
import { createPager } from "./pager.js";

const filter = document.querySelector("#filter");
const rows = document.querySelector("#rows");
const message = document.querySelector("#list-message");
const pager = createPager(document.querySelector(".pager"), "tài khoản", () => load());

async function load(notice = "") {
  const body = {
    page: pager.page,
    pageSize: 20,
    keyword: filter.elements.search.value.trim(),
    role: filter.elements.role.value,
  };
  try {
    const result = await api("/api-admin/Users/search", { method: "POST", body });
    if (!pager.update(result)) return load(notice);
    rows.replaceChildren(...result.data.map(toRow));
    showMessage(message, notice || (result.totalItems === 0 ? "Không có tài khoản nào phù hợp." : ""));
  } catch (error) {
    showMessage(message, error.message, true);
  }
}

function toRow(user) {
  const row = el("tr");
  const name = el("th", user.full_name);
  name.scope = "row";

  const role = el("select");
  role.setAttribute("aria-label", `Vai trò của ${user.full_name}`);
  for (const [value, text] of Object.entries(ROLE_NAMES)) role.append(new Option(text, value, false, value === user.role));
  role.addEventListener("change", () => {
    const text = `Đổi vai trò của ${user.full_name} thành ${ROLE_NAMES[role.value]}?`;
    if (confirm(text)) update("/api-admin/Users/set-role", { user_id: user.user_id, role: role.value }, `Đã đổi vai trò của ${user.full_name}.`);
    else role.value = user.role;
  });

  const lock = el("button", user.is_locked ? "Mở khóa" : "Khóa", "small");
  lock.type = "button";
  lock.setAttribute("aria-label", `${lock.textContent} tài khoản ${user.full_name}`);
  lock.addEventListener("click", () => {
    if (!user.is_locked && !confirm(`Khóa tài khoản ${user.full_name}? Người này sẽ không đăng nhập được.`)) return;
    const notice = `Đã ${user.is_locked ? "mở khóa" : "khóa"} tài khoản ${user.full_name}.`;
    update("/api-admin/Users/set-lock", { user_id: user.user_id, is_locked: !user.is_locked }, notice);
  });

  // Admin không tự khóa hoặc hạ quyền chính mình
  role.disabled = lock.disabled = user.user_id === me.user_id;

  const cells = [
    el("td", user.email),
    el("td", user.phone ?? ""),
    el("td"),
    el("td", user.is_locked ? "Đang khóa" : "Hoạt động", user.is_locked ? "state-bad" : "state-ok"),
    el("td", date(user.created_at)),
    el("td"),
  ];
  cells[2].append(role);
  cells[5].append(lock);
  row.append(name, ...cells);
  return row;
}

async function update(path, body, notice) {
  try {
    await api(path, { method: "POST", body });
    await load(notice);
  } catch (error) {
    await load();
    showMessage(message, error.message, true);
  }
}

if (allowed) {
  filter.addEventListener("submit", (event) => {
    event.preventDefault();
    pager.reset();
    load();
  });

  const create = document.querySelector("#create");
  handleForm(create, async (values, done) => {
    const user = await api("/api-admin/Users/create-user", { method: "POST", body: values });
    create.reset();
    await load();
    done(`Đã tạo tài khoản cho ${user.full_name}.`);
  });

  load();
}
