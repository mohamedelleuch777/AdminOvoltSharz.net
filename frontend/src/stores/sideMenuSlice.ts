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
    "MANAGEMENT",
    {
      icon: "SquareUser",
      pathname: "/users",
      title: "Users",
    },
    {
      icon: "Table2",
      pathname: "/products",
      title: "Products",
    },
    "SETTINGS",
    {
      icon: "Briefcase",
      pathname: "/settings",
      title: "Settings",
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
