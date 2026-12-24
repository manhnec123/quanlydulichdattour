// Lưu phiên đăng nhập trong trình duyệt. Đây chỉ để hiển thị cho đúng;
// quyền thật do Gateway và API kiểm tra trên token.

import { homeOf } from "./menu.js";

const KEY = "tour-booking-session";

export const ROLE_NAMES = { Customer: "Khách hàng", Staff: "Nhân viên", Admin: "Admin" };

export function getSession() {
  try {
    const session = JSON.parse(localStorage.getItem(KEY));
    if (session && new Date(session.expires_at) > new Date()) return session;
  } catch {
    // Dữ liệu hỏng thì coi như chưa đăng nhập
  }
  localStorage.removeItem(KEY);
  return null;
}

export function saveSession(session) {
  localStorage.setItem(KEY, JSON.stringify(session));
}

export function updateSessionUser(user) {
  const session = getSession();
  if (session) saveSession({ ...session, user });
}

export function clearSession() {
  localStorage.removeItem(KEY);
}

// Chuyển tới trang đăng nhập, đăng nhập xong thì quay lại trang đang xem.
export function goToLogin() {
  const page = location.pathname.split("/").pop() || "index.html";
  location.replace(`dang-nhap.html?ve=${encodeURIComponent(page + location.search)}`);
}

// Trang cần quay lại sau khi đăng nhập, không có thì về trang chủ của vai trò.
// Chỉ nhận tên trang trong website, tránh bị lợi dụng để chuyển sang web khác.
export function returnPage(role) {
  const page = new URLSearchParams(location.search).get("ve") ?? "";
  return /^[a-z0-9-]+\.html(\?[^#]*)?$/.test(page) ? page : homeOf(role);
}
