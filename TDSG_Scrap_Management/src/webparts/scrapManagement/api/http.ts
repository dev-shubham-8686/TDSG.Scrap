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
  (res) => {
    if (res.response?.data?.errorMessage) {
      showErrorNotification(res.response?.data?.errorMessage);
    }

    if (res.response?.data?.errors && res.response?.data?.title) {
      showErrorNotification(res.response?.data?.title);
    }

    throw res;
  }
);

export default http;
