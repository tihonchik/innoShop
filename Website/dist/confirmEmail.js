const API_BASE = "https://localhost:8081";
document.addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    const urlParams = new URLSearchParams(window.location.search);
    const email = urlParams.get("Email");
    const code = urlParams.get("Code");
    const result = document.getElementById("result");
    if (!email || !code) {
        result.innerHTML = "Не правильная ссылка. Пожалуйста повторите позже";
        return;
    }
    const res = await fetch(`${API_BASE}/api/auth/confirmemail?Email=${email}&Code=${code}`);
    if (!res.ok) {
        result.innerHTML = "Не правильная ссылка. Пожалуйста повторите позже";
        return;
    }
    result.innerHTML = "Вы успешно подтвердили почту)";
});
//# sourceMappingURL=confirmEmail.js.map