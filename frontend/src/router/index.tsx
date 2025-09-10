import { useRoutes } from "react-router-dom";
import DashboardOverview1 from "../pages/DashboardOverview1";
import Login from "../pages/Login";

// Station Management Pages
import Stations from "../pages/Stations";
import StationsCreate from "../pages/Stations/Create";
import StationsMonitoring from "../pages/Stations/Monitoring";
import StationsMap from "../pages/Stations/Map";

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
        // Station Management Routes
        {
          path: "/stations",
          element: <Stations />,
        },
        {
          path: "/stations/create",
          element: <StationsCreate />,
        },
        {
          path: "/stations/monitoring",
          element: <StationsMonitoring />,
        },
        {
          path: "/stations/map",
          element: <StationsMap />,
        },
      ],
    },
    {
      path: "/login",
      element: <Login />,
    },
  ];

  return useRoutes(routes);
}

export default Router;
