interface LoginRequest {
  email: string;
  password: string;
}

interface RegisterRequest {
  email: string;
  password: string;
}

interface ResetPasswordAuthRequest {
  newPassword: string;
  code: string;
}

interface ConfirmEmailRequest {
  code: string;
  email: string;
}

interface Result {
  successed: boolean;
  error: string;
}
