import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import Table from "@/components/Base/Table";
import { FormInput, FormSelect } from "@/components/Base/Form";
import Pagination from "@/components/Base/Pagination";
import { Menu } from "@/components/Base/Headless";
import { usersService, UserListItem, UserSearchRequest } from "@/services/users";
import { PaginationMeta } from "@/services/api";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [users, setUsers] = useState<UserListItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchRequest, setSearchRequest] = useState<UserSearchRequest>({
    page: 1,
    perPage: 20,
    sortBy: "name",
    sortOrder: "asc"
  });
  const [totalPages, setTotalPages] = useState(1);
  const [totalUsers, setTotalUsers] = useState(0);
  const [availableRoles, setAvailableRoles] = useState<string[]>([]);

  const loadUsers = async () => {
    setLoading(true);
    try {
      const response = await usersService.getUsers(searchRequest);
      if (response.ok && response.data) {
        setUsers(response.data);
        if (response.meta) {
          setTotalPages(response.meta.totalPages);
          setTotalUsers(response.meta.total);
        }
      }
    } catch (error) {
      console.error("Failed to load users:", error);
    } finally {
      setLoading(false);
    }
  };

  const loadAvailableRoles = async () => {
    try {
      const response = await usersService.getAvailableRoles();
      if (response.ok && response.data) {
        setAvailableRoles(response.data);
      }
    } catch (error) {
      console.error("Failed to load roles:", error);
    }
  };

  useEffect(() => {
    loadUsers();
  }, [searchRequest]);

  useEffect(() => {
    loadAvailableRoles();
  }, []);

  const handleSearch = (value: string) => {
    setSearchRequest(prev => ({ ...prev, search: value, page: 1 }));
  };

  const handleRoleFilter = (role: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      role: role === "all" ? undefined : role, 
      page: 1 
    }));
  };

  const handleStatusFilter = (status: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      status: status === "all" ? undefined : status, 
      page: 1 
    }));
  };

  const handlePageChange = (page: number) => {
    setSearchRequest(prev => ({ ...prev, page }));
  };

  const handleDeleteUser = async (userId: string) => {
    if (confirm("Are you sure you want to delete this user?")) {
      try {
        const response = await usersService.deleteUser(userId);
        if (response.ok) {
          loadUsers();
        }
      } catch (error) {
        console.error("Failed to delete user:", error);
      }
    }
  };

  const handleActivateUser = async (userId: string) => {
    try {
      const response = await usersService.activateUser(userId);
      if (response.ok) {
        loadUsers();
      }
    } catch (error) {
      console.error("Failed to activate user:", error);
    }
  };

  const handleDeactivateUser = async (userId: string) => {
    if (confirm("Are you sure you want to deactivate this user?")) {
      try {
        const response = await usersService.deactivateUser(userId);
        if (response.ok) {
          loadUsers();
        }
      } catch (error) {
        console.error("Failed to deactivate user:", error);
      }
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
    
    return new Date(lastLogin).toLocaleDateString();
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">User Management</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="primary"
              onClick={() => navigate("/users/create")}
              className="flex items-center"
            >
              <Lucide icon="Plus" className="w-4 h-4 mr-2" />
              Add User
            </Button>
          </div>
        </div>

        {/* Search and Filters */}
        <div className="flex flex-col sm:flex-row gap-4 mt-5 p-5 box box--stacked">
          <div className="flex-1">
            <FormInput
              placeholder="Search users..."
              className="group-[.mode--light]:placeholder-white/70"
              value={searchRequest.search || ""}
              onChange={(e) => handleSearch(e.target.value)}
              className="w-full"
            />
          </div>
          <div className="w-full sm:w-48">
            <FormSelect
              value={searchRequest.role || "all"}
              onChange={(e) => handleRoleFilter(e.target.value)}
            >
              <option value="all">All Roles</option>
              {availableRoles.map(role => (
                <option key={role} value={role}>
                  {role.charAt(0).toUpperCase() + role.slice(1)}
                </option>
              ))}
            </FormSelect>
          </div>
          <div className="w-full sm:w-48">
            <FormSelect
              value={searchRequest.status || "all"}
              onChange={(e) => handleStatusFilter(e.target.value)}
            >
              <option value="all">All Status</option>
              <option value="active">Active</option>
              <option value="inactive">Inactive</option>
            </FormSelect>
          </div>
        </div>

        {/* Users Table */}
        <div className="mt-5 overflow-x-auto overflow-y-visible">
          <Table className="border-spacing-y-[10px] border-separate min-h-[400px]">
            <Table.Thead>
              <Table.Tr>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">User</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Role</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Status</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Brand Access</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Last Login</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Actions</Table.Th>
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {loading ? (
                <Table.Tr>
                  <Table.Td colSpan={6} className="text-center py-10">
                    <div className="flex items-center justify-center">
                      <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                      <span className="group-[.mode--light]:text-white">Loading users...</span>
                    </div>
                  </Table.Td>
                </Table.Tr>
              ) : users.length === 0 ? (
                <Table.Tr>
                  <Table.Td colSpan={6} className="text-center py-10">
                    <div className="text-slate-500 group-[.mode--light]:text-white/70">No users found</div>
                  </Table.Td>
                </Table.Tr>
              ) : (
                users.map((user, index) => (
                  <Table.Tr key={user.id}>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex items-center">
                        <div className="w-10 h-10 image-fit zoom-in">
                          <div className="w-full h-full bg-gradient-to-r from-theme-1 to-theme-2 rounded-full flex items-center justify-center">
                            <Lucide icon="User" className="w-5 h-5 text-white" />
                          </div>
                        </div>
                        <div className="ml-4">
                          <a 
                            href="#" 
                            onClick={(e) => {
                              e.preventDefault();
                              navigate(`/users/${user.id}`);
                            }}
                            className="font-medium whitespace-nowrap text-primary hover:underline"
                          >
                            {user.name}
                          </a>
                          <div className="text-slate-500 text-xs mt-0.5">
                            {user.email}
                          </div>
                        </div>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <span className={clsx("px-2 py-1 text-xs rounded-full", getRoleColor(user.role))}>
                        {user.role.charAt(0).toUpperCase() + user.role.slice(1)}
                      </span>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className={clsx("flex items-center", getStatusColor(user.status))}>
                        <Lucide
                          icon={getStatusIcon(user.status)}
                          className="w-3.5 h-3.5 mr-2"
                        />
                        <span className="capitalize">{user.status}</span>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex gap-1">
                        {user.brandAccess.length > 0 ? (
                          user.brandAccess.slice(0, 2).map((brand, idx) => (
                            <span
                              key={idx}
                              className="px-2 py-1 text-xs rounded-full bg-slate-100 text-slate-600 dark:bg-slate-700 dark:text-slate-300"
                            >
                              {brand}
                            </span>
                          ))
                        ) : (
                          <span className="text-slate-500 text-xs">No access</span>
                        )}
                        {user.brandAccess.length > 2 && (
                          <span className="px-2 py-1 text-xs rounded-full bg-slate-100 text-slate-600 dark:bg-slate-700 dark:text-slate-300">
                            +{user.brandAccess.length - 2}
                          </span>
                        )}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="whitespace-nowrap text-slate-600 text-sm">
                        {formatLastLogin(user.lastLogin)}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex items-center justify-center">
                        <Menu className="h-5">
                          <Menu.Button className="w-5 h-5 text-slate-500">
                            <Lucide
                              icon="MoreVertical"
                              className="w-5 h-5 stroke-slate-400/70 fill-slate-400/70"
                            />
                          </Menu.Button>
                          <Menu.Items 
                            className="w-40"
                            placement={
                              users.length <= 2 && index === users.length - 1 
                                ? "top-end" 
                                : index >= users.length - 2 
                                ? "top-end" 
                                : "bottom-end"
                            }
                          >
                            <Menu.Item 
                              onClick={() => navigate(`/users/${user.id}`)}
                            >
                              <Lucide icon="Eye" className="w-4 h-4 mr-2" />
                              View Details
                            </Menu.Item>
                            <Menu.Item 
                              onClick={() => navigate(`/users/${user.id}/edit`)}
                            >
                              <Lucide icon="Edit2" className="w-4 h-4 mr-2" />
                              Edit User
                            </Menu.Item>
                            <Menu.Item
                              onClick={() => navigate(`/users/${user.id}/password`)}
                            >
                              <Lucide icon="Key" className="w-4 h-4 mr-2" />
                              Reset Password
                            </Menu.Item>
                            {user.status === "active" ? (
                              <Menu.Item
                                onClick={() => handleDeactivateUser(user.id)}
                                className="text-warning"
                              >
                                <Lucide icon="UserX" className="w-4 h-4 mr-2" />
                                Deactivate
                              </Menu.Item>
                            ) : (
                              <Menu.Item
                                onClick={() => handleActivateUser(user.id)}
                                className="text-success"
                              >
                                <Lucide icon="UserCheck" className="w-4 h-4 mr-2" />
                                Activate
                              </Menu.Item>
                            )}
                            <Menu.Item
                              onClick={() => handleDeleteUser(user.id)}
                              className="text-danger"
                            >
                              <Lucide icon="Trash2" className="w-4 h-4 mr-2" />
                              Delete
                            </Menu.Item>
                          </Menu.Items>
                        </Menu>
                      </div>
                    </Table.Td>
                  </Table.Tr>
                ))
              )}
            </Table.Tbody>
          </Table>
        </div>

        {/* Pagination */}
        {totalPages > 1 && (
          <div className="flex flex-col-reverse flex-wrap items-center mt-3 flex-reverse gap-y-2 sm:flex-row">
            <Pagination className="flex-1 w-full mr-auto sm:w-auto">
              <Pagination.Link
                onClick={() => handlePageChange(1)}
                disabled={searchRequest.page === 1}
              >
                <Lucide icon="ChevronsLeft" className="w-4 h-4" />
              </Pagination.Link>
              <Pagination.Link
                onClick={() => handlePageChange((searchRequest.page || 1) - 1)}
                disabled={searchRequest.page === 1}
              >
                <Lucide icon="ChevronLeft" className="w-4 h-4" />
              </Pagination.Link>
              
              {Array.from({ length: Math.min(5, totalPages) }, (_, i) => {
                const page = i + 1;
                return (
                  <Pagination.Link
                    key={page}
                    active={page === searchRequest.page}
                    onClick={() => handlePageChange(page)}
                  >
                    {page}
                  </Pagination.Link>
                );
              })}
              
              <Pagination.Link
                onClick={() => handlePageChange((searchRequest.page || 1) + 1)}
                disabled={searchRequest.page === totalPages}
              >
                <Lucide icon="ChevronRight" className="w-4 h-4" />
              </Pagination.Link>
              <Pagination.Link
                onClick={() => handlePageChange(totalPages)}
                disabled={searchRequest.page === totalPages}
              >
                <Lucide icon="ChevronsRight" className="w-4 h-4" />
              </Pagination.Link>
            </Pagination>
            <div className="text-slate-500 text-sm group-[.mode--light]:text-white/80">
              Showing {((searchRequest.page || 1) - 1) * (searchRequest.perPage || 20) + 1} to{" "}
              {Math.min((searchRequest.page || 1) * (searchRequest.perPage || 20), totalUsers)} of{" "}
              {totalUsers} users
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Main;