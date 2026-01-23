import React from "react";
import { useNavigate } from "react-router-dom";
import { FaEnvelope, FaKey, FaArrowRight } from "react-icons/fa";
import "./ForgotPassword.css";

const ForgotPassword = () => {
  const navigate = useNavigate();

  const handleSubmit = (e) => {
    e.preventDefault();
    navigate("/verify-otp");
  };

  return (
    <div className="forgot-password-page">
      <div className="forgot-card">
        <div className="forgot-icon-box">
          <FaKey />
        </div>
        
        <h2>استعادة كلمة المرور</h2>
        <p className="forgot-subtext">
          أدخل بريدك الإلكتروني المسجل وسنرسل لك كود التحقق لإعادة تعيين كلمة السر
        </p>

        <form onSubmit={handleSubmit} className="forgot-form">
          <div className="forgot-input-group">
            <label>البريد الإلكتروني</label>
            <div className="forgot-input-field">
              <FaEnvelope className="field-icon" />
              <input 
                type="email" 
                placeholder="example@mail.com" 
                required 
              />
            </div>
          </div>

          <button type="submit" className="forgot-btn">
            إرسال الكود
          </button>
        </form>

        <button 
          className="back-to-login-btn" 
          onClick={() => navigate("/")}
        >
          <FaArrowRight /> العودة لتسجيل الدخول
        </button>
      </div>
    </div>
  );
};

export default ForgotPassword;