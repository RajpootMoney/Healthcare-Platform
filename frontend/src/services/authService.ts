import axios from "axios";

/**
 * Authentication service for API communication.
 *
 * Clean Code Concepts:
 * - Service layer pattern: Encapsulates API calls
 * - Single responsibility: Handles authentication API calls
 *
 * How API layer communicates with backend:
 * - Uses Axios for HTTP requests
 * - Axios interceptor adds JWT token to requests
 * - Centralized error handling
 */
const api = axios.create({
  baseURL: "https://localhost:44303/api",
  headers: {
    "Content-Type": "application/json",
  },
});

// Axios interceptor for auth
// Adds JWT token to all requests automatically
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem("token");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Handle 401 responses (unauthorized)
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem("token");
      localStorage.removeItem("user");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

export const authService = {
  async login(email: string, password: string) {
    const response = await api.post("/identity/login", { email, password });
    if (response.data.isSuccess) {
      return {
        token: response.data.value.token,
        user: response.data.value.user,
      };
    }
    throw new Error(response.data.error || "Login failed");
  },

  async register(
    email: string,
    password: string,
    fullName: string,
    role: string
  ) {
    const response = await api.post("/identity/register", {
      email,
      password,
      fullName,
      role,
    });
    if (response.data.isSuccess) {
      return response.data.value;
    }
    throw new Error(response.data.error || "Registration failed");
  },
};

export default api;
