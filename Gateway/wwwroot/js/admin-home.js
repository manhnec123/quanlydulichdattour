// Trang tổng quan: lối tắt tới các trang mà vai trò này được dùng.
import { el } from "./dom.js";
import { allowed, user } from "./layout.js";
import { PAGES, canView } from "./menu.js";

if (allowed) {
  document.querySelector("h1").textContent = `Chào ${user.full_name}`;
  const list = document.querySelector("#shortcuts");
  for (const page of PAGES.filter((item) => item.menu && item.group && canView(item, user.role))) {
    const card = el("li", undefined, "card");
    const title = el("h2");
    const link = el("a", page.title);
    link.href = page.file;
    title.append(link);
    card.append(title, el("p", page.note));
    if (page.todo) card.append(el("p", `Chưa làm (mục ${page.todo})`, "tag"));
    list.append(card);
  }
}
