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

interface Result {
  successed: boolean;
  error: string;
}
