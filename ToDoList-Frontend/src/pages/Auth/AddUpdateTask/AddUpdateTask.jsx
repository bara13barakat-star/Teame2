import React, { useEffect, useState } from "react";
import "./AddUpdateTask.css";
import { IoCloseOutline } from "react-icons/io5";
import { BsFillKeyFill } from "react-icons/bs";
import { useNavigate } from "react-router-dom";
import AddTaskIcon from "../../../icons/Tasks/AddTaskIcon";
import { httpClient } from "../../../interceptor/axios-interceptor";
import Swal from "sweetalert2";

const AddUpdateTask = ({ setTasks, isUpdate = false, refForModal, data,setAction }) => {
  // const navigate = useNavigate();
  const [priority, setPriority] = useState("Normal");
  useEffect(()=>{
    if(data){
      setPriority(data.priority)
    }
  },[data])
  
  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const formData = new FormData(e.target);
      const formDataReq = {
        name: formData.get("name"),
        description: formData.get("description"),
        deliveryDate: formData.get("deliveryDate") + "T00:00:00",
        priority: formData.get("priority"),
      };
      if (!isUpdate) {
        const response = await httpClient.post("/api/tasks", formDataReq);
        Swal.fire({
          icon: "success",
          title: "Success",
          text: response.data.message,
        });
        if (setTasks) {
          formDataReq.id = response.data.data;
          setTasks((x) => [...x, formDataReq]);
        }
      } else {
        const response = await httpClient.put(
          `/api/tasks/${data.id}`,
          formDataReq,
        );
        Swal.fire({
          icon: "success",
          title: "Success",
          text: response.data.message,
        });
        setTasks((x) =>
          x.map((e) => {
            if (e.id == data.id) {
              formDataReq.id = data.id;
              return formDataReq;
            }
            return e;
          }),
        );
      }
    } catch (e) {
      Swal.fire({
        title: "Error",
        icon: "error",
        text: e.response.data?.message,
      });
    }finally{
      if(isUpdate&&setAction){
        setAction(null)
      }
    }

    // navigate("/dashboard");
  };

  return (
    <div
      ref={refForModal}
      className="modal fade"
      id="addUpdateTaskModal"
      tabIndex={-1}
    >
      <div className="modal-dialog modal-dialog-centered task-modal ">
        <div className="modal-content br-32">
          <div className="modal-header flex-row-reverse justify-content-between">
            <button
              type="button"
              className="btn-close m-0"
              data-bs-dismiss="modal"
              aria-label="Close"
            ></button>

            <div className="title-group">
              <AddTaskIcon />

              <div className="text-headers">
                <h3>{isUpdate ? "تعديل المهمة" : "إضافة مهمة جديدة"}</h3>
                <p>قم بتعبئة التفاصيل أدناه لتعيين مهمة جديدة للفريق</p>
              </div>
            </div>
          </div>
          <div className="task-modal-card">
            <form className="task-entry-form" onSubmit={handleSubmit}>
              <div className="row">
                <div className="input-field col-6">
                  <label>اسم المهمة</label>
                  <input
                    name="name"
                    type="text"
                    defaultValue={data ? data.name : ""}
                    placeholder="أدخل عنوان المهمة باختصار..."
                    required
                  />
                </div>

                <div className="input-field col-6">
                  <label>الأولوية</label>
                  <select
                    name="priority"
                    value={priority}
                    onChange={(e) => setPriority(e.target.value)}
                  >
                    <option value="Normal">عادية</option>
                    <option value="Medium">متوسطة</option>
                    <option value="High">عالية</option>
                  </select>
                </div>
                <div className="input-field col-6">
                  <label>تاريخ التسليم المتوقع</label>
                  <input
                    name="deliveryDate"
                    type="date"
                    defaultValue={data ? data?.deliveryDate?.split("T")[0] : ""}
                    required
                  />
                </div>
                <div className="input-field col-6">
                  <label>وصف المهمة</label>
                  <textarea
                    name="description"
                    defaultValue={data ? data.description : ""}
                    placeholder="اكتب تفاصيل المهمة والنتائج المتوقعة..."
                  ></textarea>
                </div>
              </div>

              <div className="modal-footer">
                <button type="button" data-bs-dismiss="modal" className="btn">
                  إلغاء العملية
                </button>
                <button type="submit" className="save-task-btn">
                  حفظ المهمة
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AddUpdateTask;
