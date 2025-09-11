import { useState, useEffect } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { FormInput, FormSelect, FormLabel, FormHelp } from "@/components/Base/Form";
import { usersService, UpdateUserRequest, User } from "@/services/users";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [availableRoles, setAvailableRoles] = useState<string[]>([]);
  const [availableBrands, setAvailableBrands] = useState<string[]>([]);
  const [user, setUser] = useState<User | null>(null);
  const [formData, setFormData] = useState<UpdateUserRequest>({
    name: "",
    email: "",
    role: "editor",
    brandAccess: [],
    permissions: {},
    status: "active"
  });
  const [errors, setErrors] = useState<Record<string, string>>({});

  const loadUserData = async () => {
    if (!id) {
      navigate("/users");
      return;
    }

    try {
      const [userResponse, rolesResponse, brandsResponse] = await Promise.all([
        usersService.getUserById(id),
        usersService.getAvailableRoles(),
        usersService.getAvailableBrands()
      ]);

      if (userResponse.ok && userResponse.data) {
        const userData = userResponse.data;
        setUser(userData);
        setFormData({
          name: userData.name,
          email: userData.email,
          role: userData.role,
          brandAccess: userData.brandAccess,
          permissions: userData.permissions,
          status: userData.status
        });
      } else {
        navigate("/users", { 
          state: { 
            message: "User not found", 
            type: "error" 
          } 
        });
        return;
      }

      if (rolesResponse.ok && rolesResponse.data) {
        setAvailableRoles(rolesResponse.data);
      }
      if (brandsResponse.ok && brandsResponse.data) {
        setAvailableBrands(brandsResponse.data);
      }
    } catch (error) {
      console.error("Failed to load user data:", error);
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
    loadUserData();
  }, [id]);

  const handleInputChange = (field: keyof UpdateUserRequest, value: any) => {
    setFormData(prev => ({ ...prev, [field]: value }));
    if (errors[field]) {
      setErrors(prev => ({ ...prev, [field]: "" }));
    }
  };

  const handleBrandToggle = (brand: string) => {
    const newBrandAccess = formData.brandAccess.includes(brand)
      ? formData.brandAccess.filter(b => b !== brand)
      : [...formData.brandAccess, brand];
    
    handleInputChange("brandAccess", newBrandAccess);
  };

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    if (!formData.name.trim()) {
      newErrors.name = "Name is required";
    }

    if (!formData.email.trim()) {
      newErrors.email = "Email is required";
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
      newErrors.email = "Please enter a valid email address";
    }

    if (!formData.role) {
      newErrors.role = "Role is required";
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
      const response = await usersService.updateUser(id, formData);
      
      if (response.ok) {
        navigate("/users", { 
          state: { 
            message: "User updated successfully", 
            type: "success" 
          } 
        });
      } else {
        if (response.error?.code === "USER_NOT_FOUND") {
          setErrors({ submit: "User not found or email already taken" });
        } else {
          setErrors({ submit: response.error?.message || "Failed to update user" });
        }
      }
    } catch (error) {
      console.error("Failed to update user:", error);
      setErrors({ submit: "An unexpected error occurred" });
    } finally {
      setSaving(false);
    }
  };

  const getRoleDescription = (role: string) => {
    switch (role) {
      case "admin":
        return "Full system access including user management";
      case "manager":
        return "Station management and reporting access";
      case "editor":
        return "Station editing and basic reporting";
      case "viewer":
        return "Read-only access to stations and reports";
      default:
        return "";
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
            Edit User: {user.name}
          </div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-secondary"
              onClick={() => navigate("/users")}
              className="flex items-center"
            >
              <Lucide icon="ArrowLeft" className="w-4 h-4 mr-2" />
              Back to Users
            </Button>
          </div>
        </div>

        <form onSubmit={handleSubmit} className="mt-5">
          <div className="grid grid-cols-12 gap-6">
            {/* Basic Information */}
            <div className="col-span-12 lg:col-span-8">
              <div className="p-5 box box--stacked">
                <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                  <div className="text-base font-medium">Basic Information</div>
                  <div className="text-slate-500 text-sm mt-1 group-[.mode--light]:text-white/70">
                    User ID: {user.id}
                  </div>
                </div>

                {errors.submit && (
                  <div className="mb-5 p-4 border-l-4 border-danger bg-danger/10 text-danger text-sm">
                    {errors.submit}
                  </div>
                )}

                <div className="grid grid-cols-12 gap-4 gap-y-5">
                  <div className="col-span-12 sm:col-span-6">
                    <FormLabel htmlFor="name">Full Name *</FormLabel>
                    <FormInput
                      id="name"
                      type="text"
                      placeholder="Enter full name"
                      className={clsx(errors.name && "border-danger", "group-[.mode--light]:placeholder-white/70")}
                      value={formData.name}
                      onChange={(e) => handleInputChange("name", e.target.value)}
                    />
                    {errors.name && <FormHelp className="text-danger">{errors.name}</FormHelp>}
                  </div>
                  
                  <div className="col-span-12 sm:col-span-6">
                    <FormLabel htmlFor="email">Email Address *</FormLabel>
                    <FormInput
                      id="email"
                      type="email"
                      placeholder="Enter email address"
                      className={clsx(errors.email && "border-danger", "group-[.mode--light]:placeholder-white/70")}
                      value={formData.email}
                      onChange={(e) => handleInputChange("email", e.target.value)}
                    />
                    {errors.email && <FormHelp className="text-danger">{errors.email}</FormHelp>}
                  </div>

                  <div className="col-span-12 sm:col-span-6">
                    <FormLabel htmlFor="status">Status</FormLabel>
                    <FormSelect
                      id="status"
                      value={formData.status}
                      onChange={(e) => handleInputChange("status", e.target.value)}
                    >
                      <option value="active">Active</option>
                      <option value="inactive">Inactive</option>
                    </FormSelect>
                  </div>

                  <div className="col-span-12 sm:col-span-6">
                    <div className="space-y-2">
                      <FormLabel>Account Information</FormLabel>
                      <div className="text-sm text-slate-600 space-y-1">
                        <div className="group-[.mode--light]:text-white/80">Created: {new Date(user.createdAt).toLocaleDateString()}</div>
                        <div className="group-[.mode--light]:text-white/80">
                          Last Login: {user.lastLogin 
                            ? new Date(user.lastLogin).toLocaleDateString()
                            : "Never"
                          }
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            {/* Role and Permissions */}
            <div className="col-span-12 lg:col-span-4">
              <div className="p-5 box box--stacked">
                <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                  <div className="text-base font-medium">Role & Access</div>
                </div>

                <div className="space-y-5">
                  <div>
                    <FormLabel htmlFor="role">Role *</FormLabel>
                    <FormSelect
                      id="role"
                      value={formData.role}
                      onChange={(e) => handleInputChange("role", e.target.value)}
                      className={clsx(errors.role && "border-danger")}
                    >
                      {availableRoles.map(role => (
                        <option key={role} value={role}>
                          {role.charAt(0).toUpperCase() + role.slice(1)}
                        </option>
                      ))}
                    </FormSelect>
                    {errors.role && <FormHelp className="text-danger">{errors.role}</FormHelp>}
                    {formData.role && (
                      <FormHelp>{getRoleDescription(formData.role)}</FormHelp>
                    )}
                  </div>

                  <div>
                    <FormLabel>Brand Access</FormLabel>
                    <div className="space-y-2">
                      {availableBrands.map(brand => (
                        <label key={brand} className="flex items-center cursor-pointer">
                          <input
                            type="checkbox"
                            className="form-check-input"
                            checked={formData.brandAccess.includes(brand)}
                            onChange={() => handleBrandToggle(brand)}
                          />
                          <span className="ml-2 text-slate-600">{brand}</span>
                        </label>
                      ))}
                    </div>
                    <FormHelp className="group-[.mode--light]:text-white/70">Select brands this user can access</FormHelp>
                  </div>
                </div>
              </div>

              {/* Password Reset */}
              <div className="p-5 box box--stacked mt-5">
                <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                  <div className="text-base font-medium">Security</div>
                </div>

                <Button
                  type="button"
                  variant="outline-warning"
                  onClick={() => navigate(`/users/${id}/password`)}
                  className="w-full flex items-center justify-center"
                >
                  <Lucide icon="Key" className="w-4 h-4 mr-2" />
                  Reset Password
                </Button>
              </div>
            </div>
          </div>

          {/* Action Buttons */}
          <div className="flex justify-end mt-5 gap-3">
            <Button
              type="button"
              variant="outline-secondary"
              onClick={() => navigate("/users")}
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
              Update User
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default Main;