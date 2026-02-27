import axios from "axios";

let axiosClient = axios.create({
  // baseURL: baseURL,
  baseURL: process.env.VUE_APP_BASE_URL,
  withCredentials: true,
  headers: { "Content-Type": "application/json" }, 
});

// axiosClient.interceptors.response.use(
//   response => response,
//   error => {
//     if (error.response?.status === 401) {
//       alert("⚠️ 您沒有權限使用此系統，請聯絡系統管理員加入授權名單。");
//     }
//     return Promise.reject(error);
//   }
// );

export default axiosClient;
