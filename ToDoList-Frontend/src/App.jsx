import {
  BrowserRouter as Router,
  Routes,
  Route,
  Navigate,
} from "react-router-dom";
import Signup from "./pages/UnAuth/SignUp/Signup";
import OTPVerification from "./pages/UnAuth/OTPVerification/OTPVerification ";
import Login from "./pages/UnAuth/Login/login";
import ForgotPassword from "./pages/UnAuth/ForgotPassword/ForgotPassword";
import Dashboard from "./pages/Auth/Dashboard/dashboard";
import AddTask from "./pages/Auth/AddUpdateTask/AddUpdateTask";
import UnAuth from "./guards/UnAuth";
import Auth from "./guards/Auth";

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<UnAuth />}>
          <Route path="/" element={<Login />} />
          <Route path="/signup" element={<Signup />} />
          <Route path="/verify-otp" element={<OTPVerification />} />
          <Route path="/forgot-password" element={<ForgotPassword />} />
        </Route>
        <Route path="/dashboard" element={<Auth />}>
          <Route path="" element={<Dashboard />} />
          <Route path="add-task" element={<AddTask />} />
        </Route>
        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
    </Router>
  );
}

export default App;
