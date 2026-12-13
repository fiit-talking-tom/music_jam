import { createBrowserRouter } from "react-router-dom";
import StartPage from "../pages/StartPage/StartPage";
import RegistrationPage from "@/pages/RegistrationPage/RegistrationPage.tsx";
import Pack from "@/pages/Pack/Pack.tsx";
import LoginPage from "@/pages/LoginPage/LoginPage.tsx";
import AccountPage from "@/pages/AccountPage/AccountPage.tsx";
import WaitingRoomPage from "@/pages/WaitingRoomPage/WaitingRoomPage.tsx";
import ProtectedRoute from "@/shared/ui/ProtectedRoute/ProtectedRoute.tsx";
import PlayingGamePage from "@/pages/PlayingGamePage/PlayingGamePage.tsx";
import PrivacyPolicyPage from "@/pages/PrivacyPolicyPage/PrivacyPolicyPage.tsx";
import TermsPage from "@/pages/TermsPage/TermsPage.tsx";

export const routes = createBrowserRouter([
  { path: '/', element : <StartPage />},
  { path: '/register', element : <RegistrationPage />},
  { path: '/login', element : <LoginPage />},
  { path : '/games/:gameId/waiting-room', element : <WaitingRoomPage />}, 
  { path : '/games/:gameId/playing', element: <PlayingGamePage />},
  { path : '/privacy-policy', element: <PrivacyPolicyPage />},
  { path : '/terms', element : <TermsPage />},
  {
    element: <ProtectedRoute />,
    children: [
      { path: '/account', element : <AccountPage />},
      { path: '/packs/:id', element: <Pack />},
    ]
  }
])