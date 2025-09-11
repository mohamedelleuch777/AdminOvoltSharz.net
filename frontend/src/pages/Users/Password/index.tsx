import { useState, useEffect } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { FormInput, FormLabel, FormHelp } from "@/components/Base/Form";
import { usersService, SetUserPasswordRequest, User } from "@/services/users";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [user, setUser] = useState<User | null>(null);
  const [formData, setFormData] = useState<SetUserPasswordRequest>({
    newPassword: ""
  });
  const [confirmPassword, setConfirmPassword] = useState("");
  const [errors, setErrors] = useState<Record<string, string>>({});

  const loadUser = async () => {
    if (!id) {
      navigate("/users");
      return;
    }

    try {
      const response = await usersService.getUserById(id);
      if (response.ok && response.data) {
        setUser(response.data);
      } else {
        navigate("/users", { 
          state: { 
            message: "User not found", 
            type: "error" 
          } 
        });
      }
    } catch (error) {
      console.error("Failed to load user:", error);
      navigate("/users", { 
        state: { 
          message: "Failed to load user data", 
          type: "error" 
        } 
      });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadUser();
  }, [id]);

  const handleInputChange = (field: string, value: string) => {
    if (field === "newPassword") {
      setFormData(prev => ({ ...prev, newPassword: value }));
    } else if (field === "confirmPassword") {
      setConfirmPassword(value);
    }
    
    if (errors[field]) {
      setErrors(prev => ({ ...prev, [field]: "" }));
    }
  };

  const generatePassword = () => {
    const chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
    let password = "";
    for (let i = 0; i < 12; i++) {
      password += chars.charAt(Math.floor(Math.random() * chars.length));
    }
    setFormData(prev => ({ ...prev, newPassword: password }));
    setConfirmPassword(password);
  };

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    if (!formData.newPassword.trim()) {
      newErrors.newPassword = "Password is required";
    } else if (formData.newPassword.length < 8) {
      newErrors.newPassword = "Password must be at least 8 characters long";
    }

    if (!confirmPassword.trim()) {
      newErrors.confirmPassword = "Please confirm the password";
    } else if (formData.newPassword !== confirmPassword) {
      newErrors.confirmPassword = "Passwords do not match";
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!validateForm() || !id) {
      return;
    }

    setSaving(true);
    try {
      const response = await usersService.setUserPassword(id, formData);
      
      if (response.ok) {
        navigate("/users", { 
          state: { 
            message: "Password updated successfully", 
            type: "success" 
          } 
        });
      } else {
        if (response.error?.code === "USER_NOT_FOUND") {
          setErrors({ submit: "User not found" });
        } else {
          setErrors({ submit: response.error?.message || "Failed to update password" });
        }
      }
    } catch (error) {
      console.error("Failed to update password:", error);
      setErrors({ submit: "An unexpected error occurred" });
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex items-center justify-center h-64">
            <div className="flex items-center">
              <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
              <span className="group-[.mode--light]:text-white">Loading user data...</span>
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (!user) {
    return null;
  }

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">
            Reset Password: {user.name}
          </div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-secondary"
              onClick={() => navigate(`/users/${user.id}`)}
              className="flex items-center"
            >
              <Lucide icon="ArrowLeft" className="w-4 h-4 mr-2" />
              Back to User
            </Button>
          </div>
        </div>

        <div className="flex justify-center mt-5">
          <div className="w-full max-w-md">
            <form onSubmit={handleSubmit}>
              <div className="p-6 box box--stacked">
                <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-6 pb-4">
                  <div className="flex items-center">
                    <div className="w-12 h-12 bg-gradient-to-r from-theme-1 to-theme-2 rounded-full flex items-center justify-center mr-3">
                      <Lucide icon="Key" className="w-6 h-6 text-white" />
                    </div>
                    <div>
                      <div className="text-lg font-medium">Reset Password</div>
                      <div className="text-slate-500 text-sm group-[.mode--light]:text-white/80">{user.email}</div>
                    </div>
                  </div>
                </div>

                {errors.submit && (
                  <div className="mb-5 p-4 border-l-4 border-danger bg-danger/10 text-danger text-sm">
                    {errors.submit}
                  </div>
                )}

                <div className="space-y-4">
                  <div>
                    <FormLabel htmlFor="newPassword">New Password *</FormLabel>
                    <div className="relative">
                      <FormInput
                        id="newPassword"
                        type="password"
                        placeholder="Enter new password"
                      className={clsx(errors.newPassword && "border-danger", "pr-10 group-[.mode--light]:placeholder-white/70")}
                        value={formData.newPassword}
                        onChange={(e) => handleInputChange("newPassword", e.target.value)}
                        />
                      <Button
                        type="button"
                        variant="outline-secondary"
                        size="sm"
                        onClick={generatePassword}
                        className="absolute right-2 top-1/2 -translate-y-1/2 px-2 py-1 text-xs"
                      >
                        <Lucide icon="Shuffle" className="w-3 h-3" />
                      </Button>
                    </div>
                    {errors.newPassword && <FormHelp className="text-danger">{errors.newPassword}</FormHelp>}
                    <FormHelp className="group-[.mode--light]:text-white/70">Password must be at least 8 characters long</FormHelp>
                  </div>

                  <div>
                    <FormLabel htmlFor="confirmPassword">Confirm Password *</FormLabel>
                    <FormInput
                      id="confirmPassword"
                      type="password"
                      placeholder="Confirm new password"
                      className={clsx(errors.confirmPassword && "border-danger", "group-[.mode--light]:placeholder-white/70")}
                      value={confirmPassword}
                      onChange={(e) => handleInputChange("confirmPassword", e.target.value)}
                    />
                    {errors.confirmPassword && <FormHelp className="text-danger">{errors.confirmPassword}</FormHelp>}
                  </div>

                  <div className="bg-slate-100 dark:bg-slate-800 p-4 rounded-lg">
                    <div className="flex items-start">
                      <Lucide icon="Info" className="w-5 h-5 text-primary mr-2 mt-0.5 flex-shrink-0" />
                      <div className="text-sm">
                        <div className="font-medium text-primary mb-1">Security Note</div>
                        <div className="text-slate-600 dark:text-slate-300 group-[.mode--light]:text-white/80">
                          The new password will be securely hashed and stored. Make sure to communicate 
                          the new password to the user through a secure channel.
                        </div>
                      </div>
                    </div>
                  </div>
                </div>

                <div className="flex justify-end mt-6 gap-3">
                  <Button
                    type="button"
                    variant="outline-secondary"
                    onClick={() => navigate(`/users/${user.id}`)}
                  >
                    Cancel
                  </Button>
                  <Button
                    type="submit"
                    variant="primary"
                    disabled={saving}
                    className="flex items-center"
                  >
                    {saving && <Lucide icon="Loader2" className="w-4 h-4 mr-2 animate-spin" />}
                    Update Password
                  </Button>
                </div>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Main;