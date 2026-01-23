import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { FaUser, FaEnvelope, FaLock, FaEye, FaEyeSlash } from "react-icons/fa";
import "./Signup.css";
import Swal from "sweetalert2";
import { httpClient } from "../../../interceptor/axios-interceptor";

const Signup = () => {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (password !== confirmPassword) {
      Swal.fire({
        title: "فشل",
        text: "كلمات المرور غير متطابقة!",
        icon: "error",
      });
      return;
    }
    try {
      const formData = new FormData(e.target);
      const data = {
        fullName: formData.get("fullName"),
        email: formData.get("email"),
        password: formData.get("password"),
      };
      const response = await httpClient.post("/api/account/register", data);
      Swal.fire({title:"Success",icon:"success",text:response.data.message})
      localStorage.setItem("email",data.email)
      navigate("/verify-otp");
    } catch (e) {
      Swal.fire({ icon:"error",title: "Error", text: e.response.data.message });
    }
  };

  return (
    <div className="signup-container">
      <div className="signup-card">
        <div className="icon-wrapper">
          <FaUser className="top-icon" />
        </div>

        <h2>إنشاء حساب جديد</h2>
        <p className="subtitle">
          انضم إلينا وابدأ رحلتك الرقمية المتميزة اليوم
        </p>

        <form onSubmit={handleSubmit}>
          <div className="input-group">
            <label>الاسم الكامل</label>
            <div className="input-wrapper">
              <FaUser className="input-icon" />
              <input
                name={"fullName"}
                type="text"
                placeholder="أدخل اسمك الكامل هنا"
                required
              />
            </div>
          </div>

          <div className="input-group">
            <label>البريد الإلكتروني</label>
            <div className="input-wrapper">
              <FaEnvelope className="input-icon" />
              <input
                name="email"
                type="email"
                placeholder="example@mail.com"
                required
              />
            </div>
          </div>

          <div className="input-group">
            <label>كلمة المرور</label>
            <div className="input-wrapper">
              <FaLock className="input-icon" />
              <input
                name="password"
                type={showPassword ? "text" : "password"}
                placeholder="........"
                requiredvalue={password}
                onChange={(e) => setPassword(e.target.value)}
              />

              <div
                className="view-icon"
                onClick={() => setShowPassword(!showPassword)}
              >
                {showPassword ? <FaEyeSlash /> : <FaEye />}
              </div>
            </div>
          </div>

          <div className="input-group">
            <label>تأكيد كلمة المرور</label>
            <div className="input-wrapper">
              <FaLock className="input-icon" />
              <input
                type={showConfirmPassword ? "text" : "password"}
                placeholder="........"
                required
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
              />

              <div
                className="view-icon"
                onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              >
                {showConfirmPassword ? <FaEyeSlash /> : <FaEye />}
              </div>
            </div>
          </div>

          <div className="checkbox-group">
            <input type="checkbox" id="terms" required />
            <label htmlFor="terms">
              أوافق على <span className="link">شروط الخدمة</span> و{" "}
              <span className="link">سياسة الخصوصية</span>
            </label>
          </div>

          <button type="submit" className="submit-btn">
            إنشاء الحساب <span>←</span>
          </button>
        </form>

        <p className="footer-link">
          لديك حساب بالفعل؟{" "}
          <span onClick={() => navigate("/")}>تسجيل الدخول</span>
        </p>
      </div>
    </div>
  );
};

export default Signup;
