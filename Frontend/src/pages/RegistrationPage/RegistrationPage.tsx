import Layout from "@/shared/ui/Layout/Layout.tsx";
import RegisterForm from "@/features/auth/ui/RegisterForm/RegisterForm.tsx";
import { useMe } from "@/features/auth/api/useMe.ts";
import { Navigate } from "react-router";
import axios from "axios";

const RegistrationPage = () => {
  const { isPending, error } = useMe();

  if (isPending) {
    return null;
  }

  const isUnauthorized =
    axios.isAxiosError(error) &&
    error.response?.status === 401;

  if (!isUnauthorized) {
    return <Navigate to="/account" replace />;
  }

  return (
    <Layout>
      <RegisterForm />
    </Layout>
  );
};

export default RegistrationPage;