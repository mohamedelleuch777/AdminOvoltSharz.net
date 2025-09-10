import { useRoutes } from "react-router-dom";
import DashboardOverview1 from "../pages/DashboardOverview1";
import Users from "../pages/Users";
import Settings from "../pages/Settings";
import ProductList from "../pages/ProductList";
import Login from "../pages/Login";
import LandingPage from "../pages/LandingPage";

import Layout from "../themes";
import ProtectedRoute from "../components/ProtectedRoute";

function Router() {
  const routes = [
    {
      path: "/",
      element: (
        <ProtectedRoute>
          <Layout />
        </ProtectedRoute>
      ),
      children: [
        {
          path: "/",
          element: <DashboardOverview1 />,
        },
        {
          path: "users",
          element: <Users />,
        },
        {
          path: "products",
          element: <ProductList />,
        },
        {
          path: "settings",
          element: <Settings />,
        },
      ],
    },
    {
      path: "/landing-page",
      element: <LandingPage />,
    },
    {
      path: "/login",
      element: <Login />,
    },
  ];

  return useRoutes(routes);
}

export default Router;
