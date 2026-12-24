// Mọi lời gọi API đi qua đây. Token đăng nhập được thêm ở đây.
import { clearSession, getSession, goToLogin } from "./auth.js";

export class ApiError extends Error {
  constructor(status, message, errors = {}) {
    super(message);
    this.status = status;
    this.errors = errors; // lỗi theo từng ô nhập, ví dụ { Email: ["..."] }
  }
}

const FALLBACK = {
  401: "Bạn cần đăng nhập để tiếp tục.",
  403: "Tài khoản của bạn không có quyền thực hiện việc này.",
  404: "Không tìm thấy dữ liệu.",
  502: "Dịch vụ đang tạm dừng, vui lòng thử lại sau.",
  503: "Dịch vụ đang tạm dừng, vui lòng thử lại sau.",
  504: "Dịch vụ phản hồi quá lâu, vui lòng thử lại sau.",
};

export async function api(path, { method = "GET", body, form } = {}) {
  const session = getSession();
  const headers = {};
  // Gửi file thì trình duyệt tự đặt Content-Type
  if (body !== undefined) headers["Content-Type"] = "application/json";
  if (session) headers.Authorization = `Bearer ${session.token}`;

  let response;
  try {
    response = await fetch(path, {
      method,
      headers,
      body: form ?? (body === undefined ? undefined : JSON.stringify(body)),
    });
  } catch {
    throw new ApiError(0, "Không kết nối được máy chủ.");
  }

  const isJson = (response.headers.get("content-type") ?? "").includes("json");
  const data = isJson ? await response.json() : null;

  if (!response.ok) {
    // Đang có phiên mà bị từ chối: phiên hết hạn hoặc tài khoản vừa bị khóa
    if (response.status === 401 && session) {
      clearSession();
      goToLogin();
    }
    const message = data?.message ?? FALLBACK[response.status] ?? `Yêu cầu không thành công (mã ${response.status}).`;
    throw new ApiError(response.status, message, data?.errors);
  }
  return data;
}
