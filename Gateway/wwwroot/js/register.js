import { ApiError, api } from "./api.js";
import { returnPage, saveSession } from "./auth.js";
import { handleForm } from "./forms.js";
import { user } from "./layout.js";

if (user) location.replace(returnPage(user.role));

document.querySelector("#other").search = location.search;

handleForm(document.querySelector("form"), async ({ repeat, ...values }) => {
  if (values.password !== repeat)
    throw new ApiError(400, "Hai mật khẩu chưa giống nhau.", { repeat: ["Nhập lại đúng mật khẩu ở trên."] });
  const session = await api("/api-nguoidung/Users/register", { method: "POST", body: values });
  saveSession(session);
  location.replace(returnPage(session.user.role));
});
