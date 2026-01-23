import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { FaEnvelope, FaLock, FaEye, FaEyeSlash, FaKey, FaShieldAlt, FaApple } from "react-icons/fa";
import { FcGoogle } from "react-icons/fc";
import "./Login.css";
import Swal from "sweetalert2";
import { httpClient } from "../../../interceptor/axios-interceptor";

const Login = () => {
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    try{
      const formData=new FormData(e.target)
      const data={
        email:formData.get("email"),
        password:formData.get("password")
      }
      const response=await httpClient.post("/api/account/login",data)
      if(response.data?.isConfirmed===false){
        localStorage.email=data.email
        navigate("/verify-otp")
        return
      }
      navigate("/dashboard")

      
    }catch(e){
      
      Swal.fire({title:"Login Failed",text:e.response.data.message,icon:"error"})
    }
  };

  return (
    <div className="login-page-container">
      <div className="login-split-view">
        <div className="login-form-area">
          <div className="login-content-wrapper">
            <div className="top-key-icon-box">
              <FaKey />
            </div>

            <h2>تسجيل الدخول</h2>
            <p className="login-sub-text">أدخل بياناتك للوصول إلى حسابك</p>

            <form onSubmit={handleLogin}>
              <div className="login-input-group mt-5">
                <label>البريد الإلكتروني أو اسم المستخدم</label>
                <div className="login-input-field">
                  <FaEnvelope className="field-icon" />
                  <input name="email" type="email" placeholder="أدخل بريدك الإلكتروني" required />
                </div>
              </div>

              <div className="login-input-group">
                <label>كلمة المرور</label>
                <div className="login-input-field">
                  <FaLock className="field-icon" />
                  <input
                    type={showPassword ? "text" : "password"}
                    placeholder="أدخل كلمة المرور"
                    required
                    name="password"
                  />
                  <div
                    className="password-toggle"
                    onClick={() => setShowPassword(!showPassword)}
                    style={{ cursor: "pointer" }}
                  >
                    {showPassword ? <FaEyeSlash /> : <FaEye />}
                  </div>
                </div>
              </div>

              <div className="login-options">
                <label className="remember-me-label">
                  <input type="checkbox" /> <span>تذكرني</span>
                </label>
                <span 
                  className="forgot-pass-link" 
                  style={{ cursor: "pointer" }}
                  onClick={() => navigate("/forgot-password")}
                >
                  نسيت كلمة المرور؟
                </span>
              </div>

              <button type="submit" className="login-action-btn">
                تسجيل الدخول
              </button>
            </form>

            <div className="social-login-divider">
              <span>أو الدخول عبر</span>
            </div>

            <div className="social-login-buttons">
              <button className="social-btn google-btn" type="button">
                <FcGoogle /> <span>جوجل</span>
              </button>
              <button className="social-btn apple-btn" type="button">
                <FaApple /> <span>آبل</span>
              </button>
            </div>

            <p className="go-to-signup">
              ليس لديك حساب؟{" "}
              <span onClick={() => navigate("/signup")} style={{ cursor: "pointer", color: "#3b82f6", fontWeight: "bold" }}>
                إنشاء حساب جديد
              </span>
            </p>
          </div>
        </div>

        <div className="login-blue-banner">
          <div className="banner-inner-content">
            <div className="shield-box">
              <FaShieldAlt />
            </div>
            <h1>مرحباً بعودتك</h1>
            <p>سجل دخولك الآن للوصول إلى لوحة التحكم الخاصة بك</p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Login;