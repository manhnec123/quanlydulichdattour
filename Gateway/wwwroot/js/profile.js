import { ApiError, api } from "./api.js";
import { updateSessionUser } from "./auth.js";
import { handleForm, showMessage } from "./forms.js";
import { allowed } from "./layout.js";

const profile = document.querySelector("#profile");
const password = document.querySelector("#password");

if (allowed) {
  handleForm(profile, async ({ full_name, phone, address }, done) => {
    updateSessionUser(await api("/api-nguoidung/Users/update-profile", { method: "POST", body: { full_name, phone, address } }));
    done("Đã lưu hồ sơ.");
  });

  handleForm(password, async ({ repeat, ...values }, done) => {
    if (values.new_password !== repeat)
      throw new ApiError(400, "Hai mật khẩu mới chưa giống nhau.", { repeat: ["Nhập lại đúng mật khẩu mới."] });
    await api("/api-nguoidung/Users/change-password", { method: "POST", body: values });
    password.reset();
    done("Đã đổi mật khẩu.");
  });

  try {
    const me = await api("/api-nguoidung/Users/me");
    profile.elements.email.value = me.email;
    profile.elements.full_name.value = me.full_name;
    profile.elements.phone.value = me.phone ?? "";
    profile.elements.address.value = me.address ?? "";
    // Chỉ khách hàng có địa chỉ
    profile.elements.address.closest(".field").hidden = me.role !== "Customer";
  } catch (error) {
    showMessage(profile.querySelector(".message"), error.message, true);
  }
}
