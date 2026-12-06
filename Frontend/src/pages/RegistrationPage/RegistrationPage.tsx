import Layout from "@/shared/ui/Layout/Layout.tsx";
import RegisterForm from "@/features/auth/ui/RegisterForm/RegisterForm.tsx";
import { useMe } from "@/features/auth/api/useMe.ts";
import { useNavigate } from "react-router";
import axios from "axios";

const RegistrationPage = () => {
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
      <RegisterForm />
    </Layout>
  );
};

export default RegistrationPage;