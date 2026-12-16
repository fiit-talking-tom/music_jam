import { Navigate, Outlet } from "react-router";
import axios from "axios";
import { useMe } from "@/features/auth/api/useMe.ts";
import { useLocation } from "react-router-dom";
import toast from "react-hot-toast";

const ProtectedRoute = () => {
  const location = useLocation();


  const { isPending, error } = useMe();

  if (isPending) {
    return <div>Загрузка...</div>;
  }

  const isUnauthorized =
    axios.isAxiosError(error) && error.response?.status === 401;

  if (isUnauthorized) {
    toast.error("Вы не авторизованы. \n Войдите в аккаунт, чтобы продолжить.");

    return (
      <Navigate
        to="/login"
        state={{ from: location }}
        replace
      />
    );
  }

  return <Outlet />;
};

export default ProtectedRoute;