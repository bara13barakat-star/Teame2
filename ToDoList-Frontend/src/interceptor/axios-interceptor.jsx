import axios from "axios";
import React from "react";
import { environment } from "../environment";
import Swal from "sweetalert2";
const pendingRequests = [];
let isRefreshing = false;

function resendAllRequests() {
  for (let i of pendingRequests) {
    i();
  }
  pendingRequests.length = 0;
}
export const httpClient=axios.create({baseURL:environment.baseUrl,withCredentials:true})
httpClient.interceptors.request.use(x=>{
  
  Swal.showLoading()
  return x
})
httpClient.interceptors.response.use(
  (res) => {Swal.close();return res},
  async (error) => {
    try{
    if (error.config.url.includes("/api/account/tokens")||error.config.url.includes("/api/account/login"))
      return Promise.reject(error);
    if (!error.response || !error.response.status) return Promise.reject(error);
    if (error.response.status != 401) return Promise.reject(error);
    if (isRefreshing) {
      return new Promise((res, rej) => {
        pendingRequests.push(res);
      }).then(() => {
        return axios(error.config);
      });
    }
    isRefreshing = true;
    try {
      await httpClient.put("/api/account/tokens");
      resendAllRequests();
      return httpClient(error.config)
    } catch (err) {
      if (!err.response || !err.response.status || err.response.status != 401) {
        return Promise.reject(err);
      }
      if (err.response.status == 401) {
        localStorage.clear();
        location.href("/");
        return Promise.reject(err);
      }
    } finally {
      isRefreshing = false;
    }
  }
  finally{
      Swal.hideLoading()

  }
  },
  
);
