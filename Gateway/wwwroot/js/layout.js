// Khung dùng chung cho mọi trang: đầu trang, menu theo vai trò, chân trang và kiểm tra quyền xem.
// Trang nào có xử lý riêng thì: import { user, allowed } from "./layout.js"; if (allowed) { ... }
import { el } from "./dom.js";
import { ROLE_NAMES, clearSession, getSession, goToLogin } from "./auth.js";
import { PAGES, canView, homeOf } from "./menu.js";

const file = location.pathname.split("/").pop() || "index.html";
const page = PAGES.find((item) => item.file === file);
const role = getSession()?.user.role;

export const user = getSession()?.user ?? null;
export const allowed = !page || canView(page, role);

let main = document.querySelector("main");
const isStaff = Boolean(user) && role !== "Customer";
// Trang quản trị có "group" trong menu.js; hồ sơ thì hiện theo vai trò người xem
const isAdminArea = isStaff && (page?.group !== undefined || file === "ho-so.html");

if (!allowed && !user) {
  goToLogin();
} else {
  if (page) document.title = `${page.title} | Đặt tour du lịch`;
  if (!allowed) showDenied();
  else if (page?.todo) showTodo();
  document.body.classList.add(isAdminArea ? "admin" : "public");
  document.body.prepend(skipLink(), isAdminArea ? sidebar() : header());
  if (!isAdminArea) document.body.append(footer());
  main.id = "noi-dung";
  main.tabIndex = -1;
}

function link(href, text, className) {
  const node = el("a", text, className);
  node.href = href;
  if (href === (page?.parent ?? file)) node.setAttribute("aria-current", "page");
  return node;
}

function skipLink() {
  return link("#noi-dung", "Tới nội dung chính", "skip");
}

function menuItems(group) {
  return PAGES.filter((item) => item.menu && item.group === group && canView(item, role));
}

function logoutButton() {
  const button = el("button", "Đăng xuất", "small");
  button.type = "button";
  button.addEventListener("click", () => {
    clearSession();
    location.href = "index.html";
  });
  return button;
}

// Nút mở menu, chỉ hiện trên màn hình nhỏ
function toggleButton(target) {
  target.id = "menu";
  const button = el("button", "Menu", "small menu-toggle");
  button.type = "button";
  button.setAttribute("aria-controls", "menu");
  button.setAttribute("aria-expanded", "false");
  button.addEventListener("click", () => {
    const open = target.classList.toggle("open");
    button.setAttribute("aria-expanded", String(open));
  });
  return button;
}

// Đầu trang cho khách
function header() {
  const nav = el("nav");
  nav.setAttribute("aria-label", "Menu chính");
  nav.append(...menuItems(undefined).map((item) => link(item.file, item.title)));

  const account = el("div", undefined, "account");
  if (isStaff) account.append(link(homeOf(role), "Trang quản trị"));
  if (user) account.append(link("ho-so.html", user.full_name), logoutButton());
  else account.append(link("dang-nhap.html", "Đăng nhập"), link("dang-ky.html", "Đăng ký", "button primary"));

  const menu = el("div", undefined, "menu-body");
  menu.append(nav, account);

  const bar = el("div", undefined, "wrap");
  bar.append(link("index.html", "Đặt tour du lịch", "brand"), toggleButton(menu), menu);
  bar.firstChild.removeAttribute("aria-current");
  const node = el("header", undefined, "site-header");
  node.append(bar);
  return node;
}

// Cột menu cho nhân viên và Admin
function sidebar() {
  const nav = el("nav");
  nav.setAttribute("aria-label", "Menu quản trị");
  for (const group of ["", "Vận hành", "Báo cáo", "Hệ thống"]) {
    const items = menuItems(group);
    if (items.length === 0) continue;
    if (group) nav.append(el("p", group, "group"));
    nav.append(...items.map((item) => link(item.file, item.title)));
  }

  const account = el("div", undefined, "account");
  account.append(
    link("ho-so.html", user.full_name),
    el("span", ROLE_NAMES[role], "role"),
    link("index.html", "Xem trang khách"),
    logoutButton(),
  );

  const menu = el("div", undefined, "menu-body");
  menu.append(nav, account);

  const top = el("div", undefined, "sidebar-top");
  top.append(link(homeOf(role), "Đặt tour du lịch", "brand"), toggleButton(menu));
  top.firstChild.removeAttribute("aria-current");
  const node = el("header", undefined, "sidebar");
  node.append(top, menu);
  return node;
}

function footer() {
  const node = el("footer", undefined, "site-footer");
  node.append(el("p", "Đặt tour du lịch. Đồ án môn Phát triển phần mềm hướng dịch vụ.", "wrap"));
  return node;
}

function showDenied() {
  const back = el("p");
  back.append(link(homeOf(role), "Về trang chủ của bạn", "button"));
  // Giấu nội dung gốc thay vì xóa, để script của trang không lỗi khi tìm phần tử
  main.hidden = true;
  const notice = el("main");
  main.after(notice);
  main = notice;
  main.append(
    el("h1", "Bạn không có quyền xem trang này"),
    el("p", `Trang "${page.title}" không dành cho vai trò ${ROLE_NAMES[role]}.`, "lead"),
    back,
  );
}

function showTodo() {
  main.replaceChildren(
    el("h1", page.title),
    el("p", `Trang này chưa làm, thuộc mục ${page.todo} trong kế hoạch.`, "message"),
  );
}
