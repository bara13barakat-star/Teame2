import React, { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import "./dashboard.css";
import Sidebar from "../../../shared-components/Sidebar/Sidebar";
import CounterCard from "../../../shared-components/CounterCard/CounterCard";
import TotalTasks from "../../../icons/Tasks/TotalTasks";
import CompletedTasks from "../../../icons/Tasks/CompletedTasks";
import InProgress from "../../../icons/Tasks/InProgressTasks";
import PendingTasks from "../../../icons/Tasks/PendingTasks";
import DelayedTasks from "../../../icons/Tasks/DelayedTasks";
import FilterItems from "../../../shared-components/FilterItems/FilterItems";
import WideCard from "../../../shared-components/WideCard/WideCard";
import AddUpdateTask from "../AddUpdateTask/AddUpdateTask";
import { httpClient } from "../../../interceptor/axios-interceptor";
import Swal from "sweetalert2";

export default function Dashboard() {
  const navigate = useNavigate();
  const [tasks, setTasks] = useState([]);
  const [targetCard, setTargetCard] = useState(null);
  const [action, setAction] = useState(null);
  const [pageNum, setPageNum] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [isUpdate, setIsUpdate] = useState(false);
  const modal = useRef();
  async function getAllTasks(pageNum, pageSize) {
    try {
      const response = await httpClient.get(
        `/api/tasks?pageNum=${pageNum}&pageSize=${pageSize}`,
      );
      setTasks(response.data.data);
    } catch (e) {
      Swal.fire({
        title: "Error",
        text: e.response?.data?.message,
        icon: "error",
      });
    }
  }
  useEffect(() => {
    getAllTasks(pageNum, pageSize);
     modal.current.addEventListener("hidden.bs.modal",function(){
        
          setIsUpdate(false)
          setAction(null)
          setTargetCard(null)
        
      })
  }, []);
  async function handleAction() {
    if (action === "delete") {
      const answer = await Swal.fire({
        title: "Are you sure you want to delete this item?",
        icon: "question",
        showCancelButton: true,
      });
      if (answer.isDenied || answer.isDismissed) {
        setAction(null);
        setTargetCard(null);
        return;
      }
      try {
        const response = await httpClient.delete(`/api/tasks/${targetCard}`);
        Swal.fire({
          title: "Success",
          icon: "success",
          text: response.data.message,
        });
        setTasks((x) => x.filter((e) => e.id != targetCard));
      } catch (e) {
        Swal.fire({
          title: "Error",
          icon: "error",
          text: e.response?.data?.error,
        });
      }
    } else if (action === "update") {
      setIsUpdate(true);
      const modalBootstrap = new bootstrap.Modal(modal.current);
      modalBootstrap.show();
      
     
    }
  }
  useEffect(() => {
    if (targetCard && action) handleAction();
    else {
      if (isUpdate) setIsUpdate(false);
    }
  }, [targetCard, action]);
  return (
    <>
      <div className="container mt-5 ms-lg-5 dashboard-container">
        <div className="d-flex flex-wrap justify-content-lg-between justify-content-center gap-lg-0 gap-5 align-items-center">
          <div className="title">
            <h1>مدير المهام</h1>
            <p className="text-secondary">ابقَ منظماً وأنجز مهامك بكل كفاءة</p>
          </div>
          <button
            className="btn-primary-blue text-light"
            data-bs-target="#addUpdateTaskModal"
            data-bs-toggle="modal"
          >
            + إضافة مهمة جديدة
          </button>
        </div>
        <div className="row justify-content-between mt-lg-0 mt-5">
          <CounterCard
            title={"إجمالي المهام"}
            icon={<TotalTasks />}
            body={17}
            className={"col-lg-2"}
          />
          <CounterCard
            title={"مكتملة"}
            body={5}
            icon={<CompletedTasks />}
            className={"col-lg-2"}
          />
          <CounterCard
            title={"قيد التنفيذ"}
            icon={<InProgress />}
            body={6}
            className={"col-lg-2"}
          />
          <CounterCard
            title={"قيد الانتظار"}
            icon={<PendingTasks />}
            body={6}
            className={"col-lg-2"}
          />
          <CounterCard
            title={"متأخرة"}
            icon={<DelayedTasks />}
            body={0}
            className={"col-lg-2"}
          />
        </div>
        <div className="d-flex flex-wrap gap-5">
          <FilterItems
            title={"الحالة"}
            items={["الكل", "مكتملة", "قيد التنفيذ", "قيد الانتظار", "متأخرة"]}
          />
          <FilterItems
            title={"الفئة"}
            items={["الكل", "عمل", "شخصي", "صحة", "تعليم"]}
          />
        </div>
        <div className="row mt-5">
          <div className="col-12">
            {tasks.map((e) => {
              return (
                <WideCard
                  setTargetCard={setTargetCard}
                  setAction={setAction}
                  id={e.id}
                  key={e.id}
                  title={e.name}
                  body={e.description}
                />
              );
            })}
          </div>
        </div>
      </div>
      <AddUpdateTask
        setAction={setAction}
        isUpdate={isUpdate}
        data={targetCard ? tasks.filter((e) => e.id == targetCard)[0] : null}
        refForModal={modal}
        setTasks={setTasks}
      />
    </>
  );
}
