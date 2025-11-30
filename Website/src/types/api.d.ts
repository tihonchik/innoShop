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

interface CreatedProduct extends CreatingProduct {
  id: string;
}

interface CreatingProduct {
  name: string;
  description: string;
  price: number;
  openness: boolean;
  dateCreated: string;
}

interface MoveToRole {
  id: string;
  nameRole: string;
}

interface User {
  userName: string;
  userLastName: string;
  dateOfBirth: string;
  email: string;
}
