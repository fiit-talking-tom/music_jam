import Layout from "@/shared/ui/Layout/Layout.tsx";
import LoginForm from "@/features/auth/ui/LoginForm/LoginForm.tsx";
import { useMe } from "@/features/auth/api/useMe.ts";
import { useNavigate } from "react-router";
import axios from "axios";

const LoginPage = () => {
  const { isPending, error } = useMe();
  const navigate = useNavigate();

  if (isPending) {
    return null;
  }

  const isUnauthorized =
    axios.isAxiosError(error) &&
    error.response?.status === 401;

  if (!isUnauthorized) {
    navigate("/account");
  }

  return (
    <Layout>
      <LoginForm />
    </Layout>
  );
};

export default LoginPage;