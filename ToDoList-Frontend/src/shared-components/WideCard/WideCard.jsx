import React from "react";
import "./WideCard.css"

export default function WideCard({title ,body,id,setTargetCard,setAction}) {
  return (
    <div className="card mb-3 bounce">
      <div className="card-body">
        <h5 className="card-title fs-22">{title}</h5>
        <p className="card-text fs-6 text-secondary">
          {body}
        </p>
        <button onClick={e=>{
          if(setTargetCard&&setAction){
            setTargetCard(id)
            setAction("update")
          }
        }} className="btn btn-primary-dark text-white mt-2 wide-card-btn">
          تعديل
        </button>
        <button onClick={e=>{
          if(setTargetCard&&setAction){
            setTargetCard(id)
            setAction("delete")
          }
        }} className="btn btn-danger me-3 mt-2 wide-card-btn">
          حذف
        </button>
      </div>
    </div>
  );
}
