import { useRoutes } from "react-router-dom";
import DashboardOverview1 from "../pages/DashboardOverview1";
import Login from "../pages/Login";

// Station Management Pages
import Stations from "../pages/Stations";
import StationsCreate from "../pages/Stations/Create";
import StationsDetail from "../pages/Stations/Detail";
import StationsEdit from "../pages/Stations/Edit";
import StationsMonitoring from "../pages/Stations/Monitoring";
import StationsMap from "../pages/Stations/Map";

// Charging Session Management Pages
import ChargingSessions from "../pages/ChargingSessions";
import ChargingSessionsMonitoring from "../pages/ChargingSessions/Monitoring";
import ChargingSessionsDetail from "../pages/ChargingSessions/Detail";
import ChargingSessionsAnalytics from "../pages/ChargingSessions/Analytics";

// User Management Pages
import Users from "../pages/Users";
import UsersCreate from "../pages/Users/Create";
import UsersDetail from "../pages/Users/Detail";
import UsersEdit from "../pages/Users/Edit";
import UsersPassword from "../pages/Users/Password";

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
          element: <StationsEdit />,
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
        // Charging Session Management Routes
        {
          path: "/charging-sessions",
          element: <ChargingSessions />,
        },
        {
          path: "/charging-sessions/monitoring",
          element: <ChargingSessionsMonitoring />,
        },
        {
          path: "/charging-sessions/create",
          element: <div className="p-8"><h1 className="text-2xl font-bold">Start Charging Session</h1><p className="mt-4 text-slate-600">Session creation page coming soon.</p></div>,
        },
        {
          path: "/charging-sessions/analytics",
          element: <ChargingSessionsAnalytics />,
        },
        {
          path: "/charging-sessions/:id",
          element: <ChargingSessionsDetail />,
        },
        {
          path: "/charging-sessions/:id/realtime",
          element: <ChargingSessionsDetail />,
        },
        // User Management Routes
        {
          path: "/users",
          element: <Users />,
        },
        {
          path: "/users/create",
          element: <UsersCreate />,
        },
        {
          path: "/users/:id",
          element: <UsersDetail />,
        },
        {
          path: "/users/:id/edit",
          element: <UsersEdit />,
        },
        {
          path: "/users/:id/password",
          element: <UsersPassword />,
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
