const API_BASE = "https://localhost:8081/api";
function GetAuthToken() {
    return localStorage.getItem("authToken");
}
async function CheckAuthTokenAndRedirectToLogin() {
    const authToken = GetAuthToken();
    if (!authToken) {
        redirectToLogin();
        return null;
    }
    const isValid = await checkAuth(authToken);
    if (!isValid)
        redirectToLogin();
    return authToken;
}
async function checkAuth(authToken) {
    try {
        const res = await fetch(`${API_BASE}/auth/check`, {
            method: "GET",
            headers: {
                Authorization: `Bearer ${authToken}`,
            },
        });
        return res.ok;
    }
    catch {
        return false;
    }
}
function showMessages(errors, conteinerId) {
    const container = document.getElementById(conteinerId);
    if (errors.length === 0) {
        container.innerHTML = "";
    }
    else {
        const list = errors.map((e) => `<li>${e}</li>`).join("");
        container.innerHTML = list;
    }
}
function redirectToLogin() {
    localStorage.removeItem("authToken");
    window.location.href = "index.html";
}
function validatePassword(password) {
    const errors = [];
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
async function AddForgotPasswordSendEmailBtn() {
    const authToken = await CheckAuthTokenAndRedirectToLogin();
    if (!authToken)
        return;
    const forgotPasswordSendEmailBtn = document.querySelector("#forgot-password-send-email-btn");
    forgotPasswordSendEmailBtn.addEventListener("click", async (e) => {
        e.preventDefault();
        forgotPasswordSendEmailBtn.disabled = true;
        forgotPasswordSendEmailBtn.classList.add("loading");
        const res = await fetch(`${API_BASE}/auth/forgotpasswordauth`, {
            method: "POST",
            headers: {
                Authorization: `Bearer ${authToken}`,
            },
        });
        forgotPasswordSendEmailBtn.disabled = false;
        forgotPasswordSendEmailBtn.classList.remove("loading");
        if (!res.ok) {
            showMessages(["Ошибка отправления email"], "send-email-errors");
            return;
        }
        showMessages(["Email отправлен"], "send-email-success");
    });
}
async function AddEventForgotPasswordForm() {
    const authToken = await CheckAuthTokenAndRedirectToLogin();
    if (!authToken)
        return;
    const forgotPasswordForm = document.getElementById("forgot-password-form");
    forgotPasswordForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        const code = document.getElementById("code").value;
        const password = document.getElementById("new-password").value;
        const repeatPassword = document.getElementById("repeat-password").value;
        showMessages([], "forgot-password-errors");
        showMessages([], "forgot-password-success");
        if (password != repeatPassword) {
            showMessages(["Пароли не совпадают"], "forgot-password-errors");
            return;
        }
        const errors = validatePassword(password);
        if (errors.length > 0) {
            showMessages(errors, "forgot-password-errors");
            return;
        }
        const payload = {
            code: code,
            newPassword: password,
        };
        const button = forgotPasswordForm.querySelector('button[type="submit"]');
        button.disabled = true;
        button.classList.add("loading");
        const res = await fetch(`${API_BASE}/auth/resetpasswordauth`, {
            method: "PATCH",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${authToken}`,
            },
            body: JSON.stringify(payload),
        });
        button.disabled = false;
        button.classList.remove("loading");
        if (!res.ok) {
            showMessages(["Ошибка изменения пароля"], "forgot-password-errors");
            return;
        }
        alert("Пароль успешно изменён!");
        redirectToLogin();
    });
}
async function AddConfirmEmailBtn() {
    const authToken = await CheckAuthTokenAndRedirectToLogin();
    if (!authToken)
        return;
    const confirmEmailBtn = document.getElementById("send-confirm-email-btn");
    confirmEmailBtn.addEventListener("click", async (e) => {
        e.preventDefault();
        showMessages([], "confirm-email-errors");
        showMessages([], "confirm-email-success");
        confirmEmailBtn.disabled = true;
        confirmEmailBtn.classList.add("loading");
        const res1 = await fetch(`${API_BASE}/auth/checkEmailConfirmanion`, {
            method: "GET",
            headers: {
                Authorization: `Bearer ${authToken}`,
            },
        });
        if (!res1.ok) {
            showMessages(["Вы уже подтвердили свою почту"], "confirm-email-errors");
            confirmEmailBtn.disabled = false;
            confirmEmailBtn.classList.remove("loading");
            return;
        }
        const res2 = await fetch(`${API_BASE}/auth/resendconfirmemaillink`, {
            method: "GET",
            headers: {
                Authorization: `Bearer ${authToken}`,
            },
        });
        confirmEmailBtn.disabled = false;
        confirmEmailBtn.classList.remove("loading");
        if (!res2.ok) {
            showMessages(["Ошибка отправки подтверждающего письма"], "confirm-email-errors");
            return;
        }
        showMessages(["Письмо успешно отправлено"], "confirm-email-success");
    });
}
document.addEventListener("DOMContentLoaded", async () => {
    await CheckAuthTokenAndRedirectToLogin();
    const logoutBtn = document.getElementById("logout-btn");
    logoutBtn.addEventListener("click", (e) => {
        e.preventDefault();
        redirectToLogin();
    });
    await AddConfirmEmailBtn();
    await AddEventForgotPasswordForm();
    await AddForgotPasswordSendEmailBtn();
    //Дальше загружаем данные
});
//# sourceMappingURL=app.js.map