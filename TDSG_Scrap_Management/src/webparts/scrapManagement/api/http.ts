import axios from "axios";
import { AUTH_TOKEN, SERVICE_URL } from "../GLOBAL_CONSTANT";
import { showErrorNotification, showSuccessNotification } from "./notification";

const http = axios.create({
  baseURL: SERVICE_URL,
  timeout: 3500000,
  headers: {
    "Content-Type": "application/json",
  },
});

http.interceptors.request.use((req) => {
  const token = localStorage.getItem(AUTH_TOKEN);
  if (token) {
    req.headers.Authorization = `Bearer ${token}`;
  }

  return req;
});

http.interceptors.response.use(
  (res) => {
    if (res.data.message) {
      showSuccessNotification(res.data.message);
    }
    return res;
  },
  (error) => {
    const { response } = error;
    if (response?.status === 401) {
      // Handle token expiration
      showErrorNotification("Session expired. Please refresh in again.");
      // Clear token from local storage
      localStorage.removeItem(AUTH_TOKEN);
    } else if (response?.data?.ErrorMessage) {
      showErrorNotification(response.data.ErrorMessage);
    } else if (response?.data?.errors && response?.data?.title) {
      showErrorNotification(response.data.title);
    }

    return Promise.reject(error);
  }
);

export default http;
