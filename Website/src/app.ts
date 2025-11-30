const API_BASE_1: string = "https://localhost:8081/api";
const API_BASE_2: string = "https://localhost:8083/api";

function GetAuthToken(): string | null {
  return localStorage.getItem("authToken");
}

function getUserIdFromJWT(token: string): string | null {
  try {
    const parts = token.split(".");
    if (parts.length !== 3) {
      throw new Error("Invalid token");
    }

    const payload = parts[1]!;
    const base64 = payload.replace(/-/g, "+").replace(/_/g, "/");
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split("")
        .map((c) => "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2))
        .join("")
    );

    const decoded = JSON.parse(jsonPayload);

    return (
      decoded[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
      ] || null
    );
  } catch (e) {
    return null;
  }
}

async function CheckAuthTokenAndRedirectToLogin(): Promise<string | null> {
  const authToken = GetAuthToken();
  if (!authToken) {
    redirectToLogin();
    return null;
  }
  const isValid = await checkAuth(authToken);
  if (!isValid) redirectToLogin();
  return authToken;
}

async function checkAuth(authToken: string): Promise<boolean> {
  try {
    const res = await fetch(`${API_BASE_1}/auth/check`, {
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

function redirectToLogin() {
  localStorage.removeItem("authToken");
  window.location.href = "index.html";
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

async function AddForgotPasswordSendEmailBtn() {
  const authToken = await CheckAuthTokenAndRedirectToLogin();
  if (!authToken) return;

  const forgotPasswordSendEmailBtn = document.querySelector(
    "#forgot-password-send-email-btn"
  ) as HTMLButtonElement;
  forgotPasswordSendEmailBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    forgotPasswordSendEmailBtn.disabled = true;
    forgotPasswordSendEmailBtn.classList.add("loading");

    const res = await fetch(`${API_BASE_1}/auth/forgotpasswordauth`, {
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });

    forgotPasswordSendEmailBtn.disabled = false;
    forgotPasswordSendEmailBtn.classList.remove("loading");

    if (!res.ok) {
      showMessages(["Ошибка отправления email"], "send-email-message", "error");
      return;
    }
    showMessages(["Email отправлен"], "send-email-message", "success");
  });
}

async function AddEventForgotPasswordForm() {
  const authToken = await CheckAuthTokenAndRedirectToLogin();
  if (!authToken) return;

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

    const payload: ResetPasswordAuthRequest = {
      code: code,
      newPassword: password,
    };

    const button = forgotPasswordForm.querySelector(
      'button[type="submit"]'
    ) as HTMLButtonElement;
    button.disabled = true;
    button.classList.add("loading");

    const res = await fetch(`${API_BASE_1}/auth/resetpasswordauth`, {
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
      showMessages(
        ["Ошибка изменения пароля"],
        "forgot-password-message",
        "error"
      );
      return;
    }
    alert("Пароль успешно изменён!");
    redirectToLogin();
  });
}

async function AddConfirmEmailBtn() {
  const authToken = await CheckAuthTokenAndRedirectToLogin();
  if (!authToken) return;

  const confirmEmailBtn = document.getElementById(
    "send-confirm-email-btn"
  ) as HTMLButtonElement;
  confirmEmailBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    showMessages([], "confirm-email-message");

    confirmEmailBtn.disabled = true;
    confirmEmailBtn.classList.add("loading");
    const res1 = await fetch(`${API_BASE_1}/auth/checkEmailConfirmanion`, {
      method: "GET",
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });
    if (!res1.ok) {
      showMessages(
        ["Вы уже подтвердили свою почту"],
        "confirm-email-message",
        "error"
      );
      confirmEmailBtn.disabled = false;
      confirmEmailBtn.classList.remove("loading");
      return;
    }

    const res2 = await fetch(`${API_BASE_1}/auth/resendconfirmemaillink`, {
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });

    confirmEmailBtn.disabled = false;
    confirmEmailBtn.classList.remove("loading");

    if (!res2.ok) {
      showMessages(
        ["Ошибка отправки подтверждающего письма"],
        "confirm-email-message",
        "error"
      );
      return;
    }

    showMessages(
      ["Письмо успешно отправлено"],
      "confirm-email-message",
      "success"
    );
  });
}

async function LoadProducts(): Promise<CreatedProduct[]> {
  const authToken = GetAuthToken();

  try {
    const res = await fetch(`${API_BASE_2}/product`, {
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });
    if (!res.ok) throw new Error("Ошибка загрузки");

    const products: CreatedProduct[] = await res.json();
    return products;
  } catch (error) {
    throw error;
  }
}

async function LoadUserData(userId: string): Promise<User> {
  const authToken = GetAuthToken();

  try {
    const res = await fetch(`${API_BASE_1}/user/${userId}`, {
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
    });
    if (!res.ok) throw new Error("Ошибка загрузки");

    const user: User = await res.json();
    return user;
  } catch (error) {
    throw error;
  }
}

async function SaveUserData(user: User) {
  const authToken = GetAuthToken();
  if (!authToken) return;
  const userId = getUserIdFromJWT(authToken);

  try {
    const res = await fetch(`${API_BASE_1}/user/${userId}`, {
      method: "PUT",
      headers: {
        Authorization: `Bearer ${authToken}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify(user),
    });
    if (!res.ok) throw new Error("Ошибка загрузки");
  } catch (error) {
    throw error;
  }
}

function DisplayProducts(products: CreatedProduct[]) {
  const listElement = document.getElementById("items-list") as HTMLUListElement;
  listElement.innerHTML = "";

  products.forEach((product) => {
    const listProduct = document.createElement("li");
    listProduct.textContent = product.name;
    listProduct.dataset.id = product.id;

    listProduct.addEventListener("click", () => {
      DisplayProductDeteils(product);
    });
    listElement.appendChild(listProduct);
  });
}

async function LoadListProducts() {
  const product: CreatedProduct[] = await LoadProducts();
  DisplayProducts(product);
}

function DisplayProductDeteils(product: CreatedProduct) {
  (document.getElementById("item-id") as HTMLInputElement).value =
    product.id.toString();
  (document.getElementById("item-name") as HTMLInputElement).value =
    product.name;
  (document.getElementById("item-description") as HTMLInputElement).value =
    product.description;
  (document.getElementById("item-price") as HTMLInputElement).value =
    product.price.toString();
  (document.getElementById("item-opennes") as HTMLInputElement).checked =
    product.openness; // Обновляем поле чекбокса
  (document.getElementById("item-date") as HTMLInputElement).value =
    product.dateCreated;
}

async function LoadDisplayUserData() {
  const authToken = GetAuthToken();
  if (!authToken) return;
  const userId = getUserIdFromJWT(authToken);
  if (!userId) return;

  const user: User = await LoadUserData(userId);
  DisplayUserData(user);
}

function DisplayUserData(user: User) {
  (document.getElementById("first-name") as HTMLInputElement).value =
    user.userName;
  (document.getElementById("last-name") as HTMLInputElement).value =
    user.userLastName;
  (document.getElementById("date-of-birth") as HTMLInputElement).value =
    user.dateOfBirth;
  (document.getElementById("user-email") as HTMLInputElement).value =
    user.email;
}

function GetFromDisplayUserData(): User {
  const firstName = (document.getElementById("first-name") as HTMLInputElement)
    .value;
  const lastName = (document.getElementById("last-name") as HTMLInputElement)
    .value;
  const dateOfBirth = (
    document.getElementById("date-of-birth") as HTMLInputElement
  ).value;
  const email = (document.getElementById("user-email") as HTMLInputElement)
    .value;

  const userData: User = {
    userName: firstName,
    userLastName: lastName,
    dateOfBirth: dateOfBirth,
    email: email,
  };
  return userData;
}

function ClearDisplayProductDeteils() {
  (document.getElementById("item-id") as HTMLInputElement).value = "";
  (document.getElementById("item-name") as HTMLInputElement).value = "";
  (document.getElementById("item-description") as HTMLInputElement).value = "";
  (document.getElementById("item-price") as HTMLInputElement).value = "0";
  (document.getElementById("item-opennes") as HTMLInputElement).checked = false;
  (document.getElementById("item-date") as HTMLInputElement).value =
    "2007-01-01";
}

function GetDisplayProductDeteils(): CreatedProduct {
  const itemId = (document.getElementById("item-id") as HTMLInputElement).value;
  const itemName = (document.getElementById("item-name") as HTMLInputElement)
    .value;
  const itemDescription = (
    document.getElementById("item-description") as HTMLInputElement
  ).value;
  const itemPrice = (document.getElementById("item-price") as HTMLInputElement)
    .value;
  const itemOpennes = (
    document.getElementById("item-opennes") as HTMLInputElement
  ).checked;
  const itemDate = (
    document.getElementById("item-date") as HTMLInputElement
  ).value.replace(".", "-");
  const product: CreatedProduct = {
    id: itemId,
    name: itemName,
    description: itemDescription,
    price: parseFloat(itemPrice),
    openness: itemOpennes,
    dateCreated: itemDate,
  };
  return product;
}

async function SaveProduct(product: CreatedProduct) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_2}/product`, {
    method: "PUT",
    headers: {
      Authorization: `Bearer ${authToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(product),
  });
}

async function DeleteProduct(id: string) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_2}/product/${id}`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${authToken}`,
    },
  });
}

async function SoftDeleteUser(id: string) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_1}/user/softdelete/${id}`, {
    method: "PATCH",
    headers: {
      Authorization: `Bearer ${authToken}`,
    },
  });
}

async function RestoreUser(id: string) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_1}/user/restore/${id}`, {
    method: "PATCH",
    headers: {
      Authorization: `Bearer ${authToken}`,
    },
  });
}

async function CreateProduct(product: CreatingProduct) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_2}/product`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${authToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(product),
  });
}

async function AddToRole(moveToRole: MoveToRole) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_1}/role/addtorole`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${authToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(moveToRole),
  });
}

async function RemoveFromRole(moveToRole: MoveToRole) {
  const authToken = GetAuthToken();
  if (!authToken) return;

  const res = await fetch(`${API_BASE_1}/role/removefromrole`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${authToken}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(moveToRole),
  });
}

async function AddDeleteProductBtn() {
  const btn = document.getElementById("delete-btn") as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const product: CreatedProduct = GetDisplayProductDeteils();
    btn.disabled = true;
    btn.classList.add("loading");
    await DeleteProduct(product.id);
    ClearDisplayProductDeteils();
    await LoadListProducts();
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddSaveUserDataForm() {
  const form = document.getElementById("edit-info-form") as HTMLFormElement;
  form.addEventListener("submit", async (e) => {
    e.preventDefault();
    const btn = form.querySelector(
      'button[type="submit"]'
    ) as HTMLButtonElement;

    btn.disabled = true;
    btn.classList.add("loading");

    const user = GetFromDisplayUserData();
    await SaveUserData(user);

    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddAddToRoleBtn() {
  const btn = document.getElementById(
    "add-to-role-user-btn"
  ) as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const id: string = (document.getElementById("user-id") as HTMLInputElement)
      .value;
    const nameRole: string = (
      document.getElementById("user-role") as HTMLInputElement
    ).value;
    btn.disabled = true;
    btn.classList.add("loading");
    const moveToRole: MoveToRole = { id: id, nameRole: nameRole };
    await AddToRole(moveToRole);
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function RemoveFromRoleBtn() {
  const btn = document.getElementById(
    "remove-from-role-user-btn"
  ) as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const id: string = (document.getElementById("user-id") as HTMLInputElement)
      .value;
    const nameRole: string = (
      document.getElementById("user-role") as HTMLInputElement
    ).value;
    btn.disabled = true;
    btn.classList.add("loading");
    const moveToRole: MoveToRole = { id: id, nameRole: nameRole };
    await RemoveFromRole(moveToRole);
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddSoftDeleteUserBtn() {
  const btn = document.getElementById(
    "softdelete-user-btn"
  ) as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const id: string = (document.getElementById("user-id") as HTMLInputElement)
      .value;
    btn.disabled = true;
    btn.classList.add("loading");
    await SoftDeleteUser(id);
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddRestoreUserBtn() {
  const btn = document.getElementById("restore-user-btn") as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const id: string = (document.getElementById("user-id") as HTMLInputElement)
      .value;
    btn.disabled = true;
    btn.classList.add("loading");
    await RestoreUser(id);
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddSaveProductBtn() {
  const btn = document.getElementById("save-btn") as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const product: CreatedProduct = GetDisplayProductDeteils();

    btn.disabled = true;
    btn.classList.add("loading");
    await SaveProduct(product);
    await LoadListProducts();
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

async function AddCreateProductBtn() {
  const btn = document.getElementById("create-btn") as HTMLButtonElement;
  btn.addEventListener("click", async () => {
    const product: CreatedProduct = GetDisplayProductDeteils();
    if (product.id != "") {
      ClearDisplayProductDeteils();
      return;
    }
    btn.disabled = true;
    btn.classList.add("loading");
    await CreateProduct(product);
    await LoadListProducts();
    btn.disabled = false;
    btn.classList.remove("loading");
  });
}

document.addEventListener("DOMContentLoaded", async () => {
  await CheckAuthTokenAndRedirectToLogin();

  const logoutBtn = document.getElementById("logout-btn") as HTMLElement;
  logoutBtn.addEventListener("click", (e) => {
    e.preventDefault();
    redirectToLogin();
  });

  await AddConfirmEmailBtn();

  await AddEventForgotPasswordForm();

  await AddForgotPasswordSendEmailBtn();

  //Дальше загружаем данные

  await LoadListProducts();

  await AddSaveProductBtn();

  await AddDeleteProductBtn();

  await AddCreateProductBtn();

  await AddSoftDeleteUserBtn();

  await AddRestoreUserBtn();

  await AddAddToRoleBtn();

  await RemoveFromRoleBtn();

  await LoadDisplayUserData();

  await AddSaveUserDataForm();
});
