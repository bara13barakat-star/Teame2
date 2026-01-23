import React from "react";
import "./CounterCard.css"
export default function CounterCard({ title, body, className, icon }) {
  return (
    <div className={`bg-white d-flex align-items-center justify-content-between  card-container ${className}`}>
      
      <div className="card-body">
        <h5 className="card-title text-secondary">{title}</h5>
        <p className="card-text mt-2">{body}</p>
      </div>
      <div className="card-icon">
        {icon}
      </div>
    </div>
  );
}
