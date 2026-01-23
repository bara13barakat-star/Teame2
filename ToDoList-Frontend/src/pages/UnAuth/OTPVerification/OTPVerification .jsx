
import React, { useState, useEffect } from 'react';
import { FaShieldAlt, FaCheckCircle, FaHeadset } from 'react-icons/fa';
import './OTPVerification.css';
import { httpClient } from '../../../interceptor/axios-interceptor';
import Swal from 'sweetalert2';
import { useNavigate } from 'react-router-dom';

const OTPVerification = () => {
  const [otp, setOtp] = useState(new Array(6).fill("")); // لعمل 6 مربعات كما في التصميم
  const navigate=useNavigate()
  useEffect(() => {
    
    httpClient.post("/api/account/otp",{email:localStorage.email}).catch(e=>{
      Swal.fire({title:"Error",icon:"error",text:e.response.data.message})
    })
  }, []);

  const handleChange = (element, index) => {
    if (isNaN(element.value)) return false;
    setOtp([...otp.map((d, idx) => (idx === index ? element.value : d))]);

    if (element.nextSibling) {
      element.nextSibling.focus();
    }
  };
  async function submitOtp(){
    if(otp.some(e=>e===""))
    return
  try{
    const response=await httpClient.post("/api/account/otp/verification",{email:localStorage.email,otp:otp.join("")})
    localStorage.clear()
    await Swal.fire({title:"Success",icon:"success",text:response.data.message})
    navigate("/")
  }catch(e){
    Swal.fire({title:"Error",text:e.response.data.message})
  }
  }
  return (
    <div className="otp-container">
    <div className="otp-card">
    <div className="otp-icon-wrapper">
     <FaShieldAlt className="otp-top-icon" />
    </div>

        <h2>تأكيد الحساب</h2>
        <p className="otp-subtitle">أدخل الرمز المرسل إلى بريدك الإلكتروني</p>

        <div className="otp-inputs">
          {otp.map((data, index) => (
            <input
              className="otp-field"
              type="text"
              maxLength="1"
              key={index}
              value={data}
              onChange={e => handleChange(e.target, index)}
              onFocus={e => e.target.select()}
            />
          ))}
        </div>

        <button className="otp-submit-btn" onClick={e=>submitOtp()}>
          تأكيد الرمز <FaCheckCircle className="btn-check-icon" />
        </button>

        <div className="otp-timer-section">
          {/* <p>تنتهي صلاحية الرمز خلال: <span>00:{timer < 10 ? `0${timer}` : timer}</span></p> */}
          <button className="resend-link" >لم يصلك الرمز؟ إعادة الإرسال</button>
        </div>

        <div className="otp-support">
          <p>تواجه مشكلة؟ <span className="support-link">تواصل مع الدعم الفني <FaHeadset /></span></p>
        </div>
      </div>
    </div>
  );
};

export default OTPVerification;