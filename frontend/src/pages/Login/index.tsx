import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { AuthAPI, TokenService } from "../../services/api";
import Button from "@/components/Base/Button";
import { FormInput, FormLabel } from "@/components/Base/Form";
import Lucide from "@/components/Base/Lucide";
import { AxiosError } from "axios";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    email: "",
    password: ""
  });
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string>("");

  const handleInputChange = (field: string, value: string) => {
    setFormData(prev => ({
      ...prev,
      [field]: value
    }));
    if (error) setError(""); // Clear error when user types
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    setError("");

    try {
      const response = await AuthAPI.login(formData);
      
      if (response.data.ok && response.data.data) {
        const { accessToken, refreshToken, user } = response.data.data;
        
        // Store tokens
        TokenService.setToken(accessToken);
        TokenService.setRefreshToken(refreshToken);
        
        // Store user data
        localStorage.setItem("admin_user", JSON.stringify(user));
        
        // Navigate to dashboard
        navigate("/dashboard");
      } else {
        setError(response.data.error?.message || "Login failed");
      }
    } catch (err) {
      const axiosError = err as AxiosError<any>;
      if (axiosError.response?.data?.error) {
        setError(axiosError.response.data.error.message);
      } else {
        setError("Network error. Please check your connection.");
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <>
      <div className="container grid lg:h-screen grid-cols-12 lg:max-w-[1550px] 2xl:max-w-[1750px] py-10 px-5 sm:py-14 sm:px-10 md:px-36 lg:py-0 lg:pl-14 lg:pr-12 xl:px-24">
        <div
          className={clsx([
            "relative z-50 h-full col-span-12 p-7 sm:p-14 bg-white rounded-2xl lg:bg-transparent lg:pr-10 lg:col-span-5 xl:pr-24 2xl:col-span-4 lg:p-0 dark:bg-darkmode-600",
            "before:content-[''] before:absolute before:inset-0 before:-mb-3.5 before:bg-white/40 before:rounded-2xl before:mx-5 dark:before:hidden",
          ])}
        >
          <div className="relative z-10 flex flex-col justify-center w-full h-full py-2 lg:py-32">
            {/* Ovolt & Sharz Logo */}
            <div className="rounded-[0.8rem] w-[55px] h-[55px] border border-primary/30 flex items-center justify-center">
              <div className="relative flex items-center justify-center w-[50px] rounded-[0.6rem] h-[50px] bg-gradient-to-b from-theme-1/90 to-theme-2/90">
                <span className="text-white font-bold text-lg">O&S</span>
              </div>
            </div>
            <div className="mt-10">
              <div className="text-2xl font-medium">Admin Panel Sign In</div>
              <div className="mt-2.5 text-slate-600 dark:text-slate-400">
                Ovolt & Sharz Management Dashboard
              </div>
              
              {error && (
                <div className="flex items-center px-4 py-3 mt-4 bg-danger/10 border border-danger/20 rounded-[0.6rem] text-danger">
                  <Lucide icon="AlertCircle" className="w-5 h-5 mr-2" />
                  {error}
                </div>
              )}

              <form onSubmit={handleSubmit} className="mt-6">
                <FormLabel>Email*</FormLabel>
                <FormInput
                  type="email"
                  className="block px-4 py-3.5 rounded-[0.6rem] border-slate-300/80"
                  placeholder="admin@ovolt.com"
                  value={formData.email}
                  onChange={(e) => handleInputChange("email", e.target.value)}
                  required
                  disabled={isLoading}
                />
                <FormLabel className="mt-4">Password*</FormLabel>
                <FormInput
                  type="password"
                  className="block px-4 py-3.5 rounded-[0.6rem] border-slate-300/80"
                  placeholder="************"
                  value={formData.password}
                  onChange={(e) => handleInputChange("password", e.target.value)}
                  required
                  disabled={isLoading}
                />
                
                <div className="mt-5 text-center xl:mt-8 xl:text-left">
                  <Button
                    type="submit"
                    variant="primary"
                    rounded
                    className="bg-gradient-to-r from-theme-1/70 to-theme-2/70 w-full py-3.5"
                    disabled={isLoading || !formData.email || !formData.password}
                  >
                    {isLoading ? (
                      <div className="flex items-center justify-center">
                        <div className="mr-2 h-4 w-4 animate-spin rounded-full border-2 border-white/30 border-t-white"></div>
                        Signing In...
                      </div>
                    ) : (
                      "Sign In"
                    )}
                  </Button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
      <div className="fixed container grid w-screen inset-0 h-screen grid-cols-12 lg:max-w-[1550px] 2xl:max-w-[1750px] pl-14 pr-12 xl:px-24">
        <div
          className={clsx([
            "relative h-screen col-span-12 lg:col-span-5 2xl:col-span-4 z-20",
            "after:bg-white after:hidden after:lg:block after:content-[''] after:absolute after:right-0 after:inset-y-0 after:bg-gradient-to-b after:from-white after:to-slate-100/80 after:w-[800%] after:rounded-[0_1.2rem_1.2rem_0/0_1.7rem_1.7rem_0] dark:after:bg-darkmode-600 dark:after:from-darkmode-600 dark:after:to-darkmode-600",
            "before:content-[''] before:hidden before:lg:block before:absolute before:right-0 before:inset-y-0 before:my-6 before:bg-gradient-to-b before:from-white/10 before:to-slate-50/10 before:bg-white/50 before:w-[800%] before:-mr-4 before:rounded-[0_1.2rem_1.2rem_0/0_1.7rem_1.7rem_0] dark:before:from-darkmode-300 dark:before:to-darkmode-300",
          ])}
        ></div>
        <div
          className={clsx([
            "h-full col-span-7 2xl:col-span-8 lg:relative",
            "before:content-[''] before:absolute before:lg:-ml-10 before:left-0 before:inset-y-0 before:bg-gradient-to-b before:from-theme-1 before:to-theme-2 before:w-screen before:lg:w-[800%]",
            "after:content-[''] after:absolute after:inset-y-0 after:left-0 after:w-screen after:lg:w-[800%] after:bg-texture-white after:bg-fixed after:bg-center after:lg:bg-[25rem_-25rem] after:bg-no-repeat",
          ])}
        >
          <div className="sticky top-0 z-10 flex-col justify-center hidden h-screen ml-16 lg:flex xl:ml-28 2xl:ml-36">
            <div className="leading-[1.4] text-[2.6rem] xl:text-5xl font-medium xl:leading-[1.2] text-white">
              Multi-Brand <br /> Admin Dashboard
            </div>
            <div className="mt-5 text-base leading-relaxed xl:text-lg text-white/70">
              Comprehensive management system for Ovolt EV charging network 
              and Sharz B2B energy solutions. Monitor forms, products, stations, 
              analytics, and customer interactions from one unified platform.
            </div>
            <div className="flex flex-col gap-4 mt-10">
              <div className="flex items-center space-x-4">
                <div className="p-3 bg-white/10 rounded-lg">
                  <Lucide icon="Zap" className="w-6 h-6 text-white" />
                </div>
                <div>
                  <div className="text-white font-semibold">Ovolt Platform</div>
                  <div className="text-white/70 text-sm">EV Charging Solutions</div>
                </div>
              </div>
              <div className="flex items-center space-x-4">
                <div className="p-3 bg-white/10 rounded-lg">
                  <Lucide icon="Building2" className="w-6 h-6 text-white" />
                </div>
                <div>
                  <div className="text-white font-semibold">Sharz Platform</div>
                  <div className="text-white/70 text-sm">B2B Energy Management</div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
}

export default Main;
