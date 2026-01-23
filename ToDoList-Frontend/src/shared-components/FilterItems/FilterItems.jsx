import React, { useState } from "react";
import "./FilterItems.css"
export default function FilterItems({ items ,setSelectedChoice,title}) {

  const [selected,setSelected]=useState(items?.[0])
  return (
    <div className="mt-5">
        <p>{title}</p>
      <div className="d-flex gap-3 flex-wrap">
        {items?.map((e) => {
          return (
            <div onClick={_=>{setSelected(e);if(setSelectedChoice)setSelectedChoice(e)}} className={`item ${selected==e?"active":""}` } key={e}>
              {e}
            </div>
          );
        })}
      </div>
    </div>
  );
}
