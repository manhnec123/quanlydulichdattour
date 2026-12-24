// Gửi biểu mẫu: khóa nút khi đang gửi, hiện lỗi ngay dưới từng ô.

export function showMessage(node, text, isError = false) {
  node.textContent = text;
  node.classList.toggle("error", isError);
  node.hidden = !text;
}

export function handleForm(form, submit) {
  const message = form.querySelector(".message");
  const button = form.querySelector("button[type=submit]");

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    showErrors(form, {});
    showMessage(message, "");
    button.disabled = true;
    try {
      const values = Object.fromEntries(new FormData(form));
      for (const [name, value] of Object.entries(values)) {
        const isPassword = form.elements[name].type === "password";
        values[name] = isPassword ? value : value.trim();
      }
      if (values.phone === "") values.phone = null;
      await submit(values, (text) => showMessage(message, text));
    } catch (error) {
      showErrors(form, error.errors ?? {});
      showMessage(message, error.message, true);
    } finally {
      button.disabled = false;
    }
  });
}

function showErrors(form, errors) {
  const byName = Object.fromEntries(Object.entries(errors).map(([key, list]) => [key.toLowerCase(), list[0]]));
  let first = null;
  for (const input of form.querySelectorAll("input[name], select[name], textarea[name]")) {
    const text = byName[input.name.toLowerCase()] ?? "";
    const note = document.getElementById(`${input.id}-error`);
    if (!note) continue;
    note.textContent = text;
    input.setAttribute("aria-invalid", text ? "true" : "false");
    if (text) first ??= input;
  }
  first?.focus();
}
