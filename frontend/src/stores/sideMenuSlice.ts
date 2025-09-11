import { createSlice } from "@reduxjs/toolkit";
import { RootState } from "./store";
import { icons } from "@/components/Base/Lucide";

export interface Menu {
  icon: keyof typeof icons;
  title: string;
  badge?: number;
  pathname?: string;
  subMenu?: Menu[];
  ignore?: boolean;
}

export interface SideMenuState {
  menu: Array<Menu | string>;
}

const initialState: SideMenuState = {
  menu: [
    "DASHBOARD",
    {
      icon: "GaugeCircle",
      pathname: "/",
      title: "Dashboard",
    },
    "CHARGING STATIONS",
    {
      icon: "Zap",
      title: "Station Management",
      subMenu: [
        {
          icon: "List",
          pathname: "/stations",
          title: "All Stations",
        },
        {
          icon: "Plus",
          pathname: "/stations/create",
          title: "Add Station",
        },
        {
          icon: "Activity",
          pathname: "/stations/monitoring",
          title: "Monitoring",
        },
        {
          icon: "MapPin",
          pathname: "/stations/map",
          title: "Station Map",
        },
      ],
    },
    "CHARGING SESSIONS",
    {
      icon: "Battery",
      title: "Session Management",
      subMenu: [
        {
          icon: "Activity",
          pathname: "/charging-sessions/monitoring",
          title: "Live Monitoring",
        },
        {
          icon: "List",
          pathname: "/charging-sessions",
          title: "All Sessions",
        },
        {
          icon: "TrendingUp",
          pathname: "/charging-sessions/analytics",
          title: "Analytics",
        },
      ],
    },
    "USER MANAGEMENT",
    {
      icon: "Users",
      title: "User Management",
      subMenu: [
        {
          icon: "UserCheck",
          pathname: "/users",
          title: "All Users",
        },
        {
          icon: "UserPlus",
          pathname: "/users/create",
          title: "Add User",
        },
      ],
    },
    {
      icon: "Settings",
      title: "Configuration",
      subMenu: [
        {
          icon: "Sliders",
          pathname: "/config/templates",
          title: "Templates",
        },
        {
          icon: "Database",
          pathname: "/config/bulk",
          title: "Bulk Config",
        },
      ],
    },
  ],
};

export const sideMenuSlice = createSlice({
  name: "sideMenu",
  initialState,
  reducers: {},
});

export const selectSideMenu = (state: RootState) => state.sideMenu.menu;

export default sideMenuSlice.reducer;
