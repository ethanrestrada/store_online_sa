import { clearSession, getEmployeeSession } from "@store/auth";
import { resetApiCaches } from "../api/store";
import { useEffect, useState } from "react";
import loginImg from "../assets/login.svg";
import logo from "../assets/logo.png";
import "./Login.css";
import LoginForm from "../components/LoginForm";
import { useLoginMutation } from "../api/loginApi";
import IconModal from "../components/IconModal";
import Loader from "../components/Loader";
import { useNavigate } from "react-router-dom";

function Login() {
  const [showModal, setshowModal] = useState(false);
  const [login, { data, isLoading, isError }] = useLoginMutation();
  const navigate = useNavigate();
  const handleCloseModal = () => setshowModal(false);

  useEffect(() => {
    if (isError) {
      setshowModal(true);
    }
  }, [isError]);

  useEffect(() => {
    if (data) {
      clearSession();
      resetApiCaches();
      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify(data.usuario));
      if (!getEmployeeSession()) {
        clearSession();
        setshowModal(true);
        return;
      }
      navigate("/", { replace: true });
    }
  }, [data, navigate]);

  return (
    <>
      <div className="login-page">
        <img src={logo} alt="Logo" className="logo" />
        <div className="image-side">
          <img src={loginImg} alt="No disponible" />
        </div>
        <div className="form-side">
          <LoginForm login={login} />
          {isLoading && <Loader />}
        </div>
        {showModal && (
          <IconModal
            title="Información de inicio de sesión"
            onClose={handleCloseModal}
            message="No se pudo acceder con sus credenciales."
            variant="error"
          ></IconModal>
        )}
      </div>
    </>
  );
}

export default Login;
