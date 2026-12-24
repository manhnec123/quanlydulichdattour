import { api } from "./api.js";
import { returnPage, saveSession } from "./auth.js";
import { handleForm } from "./forms.js";
import { user } from "./layout.js";

if (user) location.replace(returnPage(user.role));

// Đăng ký xong hoặc chuyển qua lại vẫn nhớ trang cần quay về
document.querySelector("#other").search = location.search;

handleForm(document.querySelector("form"), async (values) => {
  const session = await api("/api/login", { method: "POST", body: values });
  saveSession(session);
  location.replace(returnPage(session.user.role));
});
