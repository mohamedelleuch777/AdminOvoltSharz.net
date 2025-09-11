import { useState, useEffect } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { usersService, User } from "@/services/users";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [loading, setLoading] = useState(true);
  const [user, setUser] = useState<User | null>(null);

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

  const handleActivateUser = async () => {
    if (!user?.id) return;
    
    try {
      const response = await usersService.activateUser(user.id);
      if (response.ok) {
        setUser(prev => prev ? { ...prev, status: "active" } : null);
      }
    } catch (error) {
      console.error("Failed to activate user:", error);
    }
  };

  const handleDeactivateUser = async () => {
    if (!user?.id || !confirm("Are you sure you want to deactivate this user?")) return;
    
    try {
      const response = await usersService.deactivateUser(user.id);
      if (response.ok) {
        setUser(prev => prev ? { ...prev, status: "inactive" } : null);
      }
    } catch (error) {
      console.error("Failed to deactivate user:", error);
    }
  };

  const handleDeleteUser = async () => {
    if (!user?.id || !confirm("Are you sure you want to delete this user? This action cannot be undone.")) return;
    
    try {
      const response = await usersService.deleteUser(user.id);
      if (response.ok) {
        navigate("/users", { 
          state: { 
            message: "User deleted successfully", 
            type: "success" 
          } 
        });
      }
    } catch (error) {
      console.error("Failed to delete user:", error);
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case "active": return "text-success";
      case "inactive": return "text-danger";
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string): keyof typeof import("lucide-react") => {
    switch (status) {
      case "active": return "CheckCircle";
      case "inactive": return "XCircle";
      default: return "Circle";
    }
  };

  const getRoleColor = (role: string) => {
    switch (role) {
      case "admin": return "bg-danger/10 text-danger";
      case "manager": return "bg-warning/10 text-warning";
      case "editor": return "bg-primary/10 text-primary";
      case "viewer": return "bg-slate-100 text-slate-600";
      default: return "bg-slate-100 text-slate-600";
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatLastLogin = (lastLogin?: string) => {
    if (!lastLogin) return "Never";
    
    const diff = Date.now() - new Date(lastLogin).getTime();
    const minutes = Math.floor(diff / 60000);
    
    if (minutes < 1) return "Just now";
    if (minutes < 60) return `${minutes}m ago`;
    
    const hours = Math.floor(minutes / 60);
    if (hours < 24) return `${hours}h ago`;
    
    const days = Math.floor(hours / 24);
    if (days < 7) return `${days}d ago`;
    
    return formatDate(lastLogin);
  };

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex items-center justify-center h-64">
            <div className="flex items-center">
              <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
              <span className="group-[.mode--light]:text-white">Loading user details...</span>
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
            User Details: {user.name}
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
            <Button
              variant="primary"
              onClick={() => navigate(`/users/${user.id}/edit`)}
              className="flex items-center"
            >
              <Lucide icon="Edit2" className="w-4 h-4 mr-2" />
              Edit User
            </Button>
          </div>
        </div>

        <div className="grid grid-cols-12 gap-6 mt-5">
          {/* User Information */}
          <div className="col-span-12 lg:col-span-8">
            <div className="p-5 box box--stacked">
              <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                <div className="flex items-center">
                  <div className="w-16 h-16 bg-gradient-to-r from-theme-1 to-theme-2 rounded-full flex items-center justify-center mr-4">
                    <Lucide icon="User" className="w-8 h-8 text-white" />
                  </div>
                  <div className="flex-1">
                    <div className="text-xl font-medium">{user.name}</div>
                    <div className="text-slate-500 mt-1 group-[.mode--light]:text-white/80">{user.email}</div>
                    <div className="flex items-center mt-2 gap-3">
                      <span className={clsx("px-3 py-1 text-sm rounded-full", getRoleColor(user.role))}>
                        {user.role.charAt(0).toUpperCase() + user.role.slice(1)}
                      </span>
                      <div className={clsx("flex items-center", getStatusColor(user.status))}>
                        <Lucide
                          icon={getStatusIcon(user.status)}
                          className="w-4 h-4 mr-1"
                        />
                        <span className="capitalize text-sm">{user.status}</span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <div className="grid grid-cols-12 gap-4 gap-y-5">
                <div className="col-span-12 sm:col-span-6">
                  <div className="space-y-1">
                    <div className="text-slate-500 text-sm group-[.mode--light]:text-white/70">User ID</div>
                    <div className="font-medium font-mono text-sm bg-slate-100 dark:bg-slate-700 px-2 py-1 rounded">
                      {user.id}
                    </div>
                  </div>
                </div>

                <div className="col-span-12 sm:col-span-6">
                  <div className="space-y-1">
                    <div className="text-slate-500 text-sm group-[.mode--light]:text-white/70">Account Created</div>
                    <div className="font-medium">{formatDate(user.createdAt)}</div>
                  </div>
                </div>

                <div className="col-span-12 sm:col-span-6">
                  <div className="space-y-1">
                    <div className="text-slate-500 text-sm group-[.mode--light]:text-white/70">Last Login</div>
                    <div className="font-medium">{formatLastLogin(user.lastLogin)}</div>
                  </div>
                </div>

                <div className="col-span-12 sm:col-span-6">
                  <div className="space-y-1">
                    <div className="text-slate-500 text-sm group-[.mode--light]:text-white/70">Status</div>
                    <div className={clsx("flex items-center font-medium", getStatusColor(user.status))}>
                      <Lucide
                        icon={getStatusIcon(user.status)}
                        className="w-4 h-4 mr-2"
                      />
                      <span className="capitalize">{user.status}</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Access & Permissions */}
          <div className="col-span-12 lg:col-span-4">
            <div className="p-5 box box--stacked">
              <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                <div className="text-base font-medium">Access & Permissions</div>
              </div>

              <div className="space-y-5">
                <div>
                  <div className="text-slate-500 text-sm mb-2 group-[.mode--light]:text-white/70">Role</div>
                  <span className={clsx("px-3 py-2 rounded-lg text-sm font-medium", getRoleColor(user.role))}>
                    {user.role.charAt(0).toUpperCase() + user.role.slice(1)}
                  </span>
                </div>

                <div>
                  <div className="text-slate-500 text-sm mb-2 group-[.mode--light]:text-white/70">Brand Access</div>
                  {user.brandAccess.length > 0 ? (
                    <div className="flex flex-wrap gap-2">
                      {user.brandAccess.map((brand, idx) => (
                        <span
                          key={idx}
                          className="px-2 py-1 text-xs rounded-full bg-slate-100 text-slate-600 dark:bg-slate-700 dark:text-slate-300"
                        >
                          {brand}
                        </span>
                      ))}
                    </div>
                  ) : (
                    <div className="text-slate-500 text-sm group-[.mode--light]:text-white/70">No brand access assigned</div>
                  )}
                </div>

                {Object.keys(user.permissions).length > 0 && (
                  <div>
                    <div className="text-slate-500 text-sm mb-2 group-[.mode--light]:text-white/70">Permissions</div>
                    <div className="space-y-2">
                      {Object.entries(user.permissions).map(([brand, perms]) => (
                        <div key={brand} className="bg-slate-50 dark:bg-slate-800 p-2 rounded">
                          <div className="font-medium text-sm mb-1">{brand}</div>
                          <div className="flex flex-wrap gap-1">
                            {perms.map((perm, idx) => (
                              <span
                                key={idx}
                                className="px-1 py-0.5 text-xs rounded bg-slate-200 text-slate-600 dark:bg-slate-600 dark:text-slate-300"
                              >
                                {perm}
                              </span>
                            ))}
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </div>
            </div>

            {/* Actions */}
            <div className="p-5 box box--stacked mt-5">
              <div className="border-b border-slate-200/60 dark:border-darkmode-400 mb-5 pb-5">
                <div className="text-base font-medium">Actions</div>
              </div>

              <div className="space-y-3">
                <Button
                  variant="outline-warning"
                  onClick={() => navigate(`/users/${user.id}/password`)}
                  className="w-full flex items-center justify-center"
                >
                  <Lucide icon="Key" className="w-4 h-4 mr-2" />
                  Reset Password
                </Button>

                {user.status === "active" ? (
                  <Button
                    variant="outline-warning"
                    onClick={handleDeactivateUser}
                    className="w-full flex items-center justify-center"
                  >
                    <Lucide icon="UserX" className="w-4 h-4 mr-2" />
                    Deactivate User
                  </Button>
                ) : (
                  <Button
                    variant="outline-success"
                    onClick={handleActivateUser}
                    className="w-full flex items-center justify-center"
                  >
                    <Lucide icon="UserCheck" className="w-4 h-4 mr-2" />
                    Activate User
                  </Button>
                )}

                <Button
                  variant="outline-danger"
                  onClick={handleDeleteUser}
                  className="w-full flex items-center justify-center"
                >
                  <Lucide icon="Trash2" className="w-4 h-4 mr-2" />
                  Delete User
                </Button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Main;