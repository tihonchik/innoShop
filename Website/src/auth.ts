const API_BASE = "https://localhost:8081/api";

async function login(email: string, password: string): Promise<Result> {
  try {
    const res = await fetch(
      `${API_BASE}/auth/login?email=${email}&password=${password}`
    );

    if (!res.ok) throw new Error("Неверный логин или пароль");
    const jwt: string = await res.text();
    localStorage.setItem("authToken", jwt);
    const result: Result = {
      successed: true,
      error: "",
    };
    return result;
  } catch (err) {
    const result: Result = {
      successed: false,
      error:
        "Ошибка входа: " +
        (err instanceof Error ? err.message : "Неизвестная ошибка"),
    };
    return result;
  }
}

async function signup(email: string, password: string): Promise<Result> {
  const payload: RegisterRequest = { email, password };
  try {
    const res = await fetch(`${API_BASE}/auth/register`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });
    if (!res.ok) throw new Error("Пользователь с таким email уже существует");
    const result: Result = { successed: true, error: "" };
    return result;
  } catch (err) {
    const result: Result = {
      successed: false,
      error:
        "Ошибка регистрации: " +
        (err instanceof Error ? err.message : "Неизвестная ошибка"),
    };
    return result;
  }
}

function validatePassword(password: string): string[] {
  const errors: string[] = [];

  if (password.length < 6)
    errors.push("Пароль должен быть не короче 6 символов");
  if (!/[0-9]/.test(password))
    errors.push("Пароль должен содержать одну цифру");
  if (/[а-яА-Я]/.test(password)) {
    errors.push("Пароль должен содержать только буквы латинского языка");
    return errors;
  }
  if (!/[A-Z]/.test(password))
    errors.push("Пароль должен содержать одну заглавную букву");
  if (!/[a-z]/.test(password))
    errors.push("Пароль должен содержать одну прописную букву");
  if (!/[^A-Za-z0-9]/.test(password))
    errors.push("Пароль должен содержать один спец символ");

  return errors;
}

function showMessages(errors: string[], conteinerId: string, type?: string) {
  const container = document.getElementById(conteinerId) as HTMLElement;
  if (type) {
    container.classList.add(type);
  }

  if (errors.length === 0) {
    container.innerHTML = "";
  } else {
    const list = errors.map((e) => `<li>${e}</li>`).join("");
    container.innerHTML = list;
  }
}

async function AddEventForgotPasswordForm() {
  const forgotPasswordForm = document.getElementById(
    "forgot-password-form"
  ) as HTMLElement;
  forgotPasswordForm.addEventListener("submit", async (e) => {
    e.preventDefault();

    const code = (document.getElementById("code") as HTMLInputElement).value;
    const password = (
      document.getElementById("new-password") as HTMLInputElement
    ).value;
    const repeatPassword = (
      document.getElementById("repeat-password") as HTMLInputElement
    ).value;
    const email: string = (
      document.getElementById("forgot-password-form-email") as HTMLInputElement
    ).value;

    const payload = { code: code, newPassword: password, email: email };

    showMessages([], "forgot-password-message");

    if (password != repeatPassword) {
      showMessages(["Пароли не совпадают"], "forgot-password-message", "error");
      return;
    }

    const errors: string[] = validatePassword(password);
    if (errors.length > 0) {
      showMessages(errors, "forgot-password-message", "error");
      return;
    }

    const button = forgotPasswordForm.querySelector(
      'button[type="submit"]'
    ) as HTMLButtonElement;
    button.disabled = true;
    button.classList.add("loading");

    const res = await fetch(`${API_BASE}/auth/resetpassword`, {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(payload),
    });

    button.disabled = false;
    button.classList.remove("loading");

    if (!res.ok) {
      showMessages(
        ["Ошибка изменения пароля"],
        "forgot-password-message",
        "error"
      );
      return;
    }
    showMessages(
      ["Пароль успешно изменён!"],
      "forgot-password-message",
      "success"
    );
  });
}

async function AddForgotPasswordSendEmailBtn() {
  const forgotPasswordSendEmailBtn = document.querySelector(
    "#forgot-password-send-email-btn"
  ) as HTMLButtonElement;

  forgotPasswordSendEmailBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    showMessages([], "send-email-message");

    const email: string = (
      document.getElementById("forgot-password-form-email") as HTMLInputElement
    ).value;

    if (!email) {
      showMessages(["Введите почту"], "send-email-message", "error");
      return;
    }

    forgotPasswordSendEmailBtn.disabled = true;
    forgotPasswordSendEmailBtn.classList.add("loading");

    const res = await fetch(`${API_BASE}/auth/forgotpassword?email=${email}`);

    forgotPasswordSendEmailBtn.disabled = false;
    forgotPasswordSendEmailBtn.classList.remove("loading");

    if (!res.ok) {
      showMessages(["Ошибка отправления email"], "send-email-message", "error");
      return;
    }
    showMessages(["Email отправлен"], "send-email-message", "success");
  });
}

async function AddSigninForm() {
  const signupForm = document.getElementById("signup-form") as HTMLFormElement;
  signupForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    const email = (document.getElementById("signup-email") as HTMLInputElement)
      .value;
    const password = (
      document.getElementById("signup-password") as HTMLInputElement
    ).value;
    const repeatPassword = (
      document.getElementById("signup-repeat-password") as HTMLInputElement
    ).value;

    showMessages([], "signup-message");

    if (password != repeatPassword) {
      showMessages(["Пароли не совпадают"], "signup-message", "error");
      return;
    }

    const errors: string[] = validatePassword(password);
    if (errors.length > 0) {
      showMessages(errors, "signup-message", "error");
      return;
    }

    const button = signupForm.querySelector("button")!;

    button.disabled = true;
    button.classList.add("loading");

    const result = await signup(email, password);

    button.disabled = false;
    button.classList.remove("loading");

    if (result.successed) {
      showMessages(
        ["Регистрация проведена успешно!"],
        "signup-message",
        "success"
      );
      return;
    }
    showMessages([result.error], "signup-message", "error");
  });
}

async function AddLoginForm() {
  const loginForm = document.getElementById("login-form") as HTMLFormElement;
  loginForm?.addEventListener("submit", async (e) => {
    e.preventDefault();
    const email = (document.getElementById("login-email") as HTMLInputElement)
      .value;
    const password = (
      document.getElementById("login-password") as HTMLInputElement
    ).value;

    const errors: string[] = validatePassword(password);
    if (errors.length > 0) {
      showMessages(errors, "login-message", "error");
      return;
    }

    const button = loginForm.querySelector("button")!;

    button.disabled = true;
    button.classList.add("loading");

    const result: Result = await login(email, password);

    button.disabled = false;
    button.classList.remove("loading");

    if (result.successed) {
      window.location.href = "app.html";
      return;
    }
    showMessages([result.error], "login-message", "error");
  });
}

document.addEventListener("DOMContentLoaded", async () => {
  await AddLoginForm();
  await AddSigninForm();
  await AddForgotPasswordSendEmailBtn();
  await AddEventForgotPasswordForm();
});
