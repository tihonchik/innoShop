const API_BASE = "https://localhost:8081";
document.addEventListener("DOMContentLoaded", async () => {
    const urlParams = new URLSearchParams(window.location.search);
    const email = urlParams.get("Email");
    const code = urlParams.get("Code");
    const result = document.getElementById("result");
    if (!email || !code) {
        result.innerHTML = "Не правильная ссылка. Пожалуйста повторите позже";
        return;
    }
    const payload = { code: code, email: email };
    const res = await fetch(`${API_BASE}/api/auth/confirmemail`, {
        method: "PATCH",
        headers: {
            "Content-type": "application/json",
        },
        body: JSON.stringify(payload),
    });
    if (!res.ok) {
        result.innerHTML = "Не правильная ссылка. Пожалуйста повторите позже";
        return;
    }
    result.innerHTML = "Вы успешно подтвердили почту)";
});
//# sourceMappingURL=confirmEmail.js.map