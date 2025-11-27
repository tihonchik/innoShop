const API_BASE: string = "https://localhost:8081/api";

function GetAuthToken(): string | null {
  return localStorage.getItem("authToken");
}

async function checkAuth(authToken: string): Promise<boolean> {
  try {
    const res = await fetch(`${API_BASE}/auth/check`, {
      method: "GET",
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });
    return res.ok;
  } catch {
    return false;
  }
}

function redirectToLogin() {
  localStorage.removeItem("authToken");
  window.location.href = "index.html";
}

document.addEventListener("DOMContentLoaded", async () => {
  const authToken = GetAuthToken();
  if (!authToken) {
    redirectToLogin();
    return;
  }
  const isValid = await checkAuth(authToken);
  if (!isValid) redirectToLogin();

  const logoutBtn = document.getElementById("logout-btn")!;
  logoutBtn.addEventListener("click", (e) => {
    e.preventDefault();
    redirectToLogin();
  });

  //Дальше загружаем данные
});
