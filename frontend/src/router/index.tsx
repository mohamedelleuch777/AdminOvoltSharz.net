import { useRoutes } from "react-router-dom";
import DashboardOverview1 from "../pages/DashboardOverview1";
import Login from "../pages/Login";

// Station Management Pages
import Stations from "../pages/Stations";
import StationsCreate from "../pages/Stations/Create";
import StationsDetail from "../pages/Stations/Detail";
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
          path: "/stations/:id",
          element: <StationsDetail />,
        },
        {
          path: "/stations/:id/edit",
          element: <div className="p-8"><h1 className="text-2xl font-bold">Edit Station</h1><p className="mt-4 text-slate-600">Station edit page coming soon.</p></div>,
        },
        {
          path: "/stations/:id/config",
          element: <div className="p-8"><h1 className="text-2xl font-bold">Station Configuration</h1><p className="mt-4 text-slate-600">Station configuration page coming soon.</p></div>,
        },
        {
          path: "/stations/monitoring",
          element: <StationsMonitoring />,
        },
        {
          path: "/stations/map",
          element: <StationsMap />,
        },
        // Configuration Routes
        {
          path: "/config/templates",
          element: <div className="p-8"><h1 className="text-2xl font-bold">Templates Configuration</h1><p className="mt-4 text-slate-600">Template configuration page coming soon.</p></div>,
        },
        {
          path: "/config/bulk",
          element: <div className="p-8"><h1 className="text-2xl font-bold">Bulk Configuration</h1><p className="mt-4 text-slate-600">Bulk configuration page coming soon.</p></div>,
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
