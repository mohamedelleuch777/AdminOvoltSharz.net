import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import Table from "@/components/Base/Table";
import { FormInput, FormSelect } from "@/components/Base/Form";
import Pagination from "@/components/Base/Pagination";
import { Menu } from "@/components/Base/Headless";
import { 
  chargingSessionsService, 
  ChargingSession, 
  ChargingSessionSearchRequest 
} from "@/services/chargingSessions";
import { PaginationMeta } from "@/services/api";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [sessions, setSessions] = useState<ChargingSession[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchRequest, setSearchRequest] = useState<ChargingSessionSearchRequest>({
    page: 1,
    perPage: 20,
    sortBy: "startTime",
    sortOrder: "desc"
  });
  const [totalPages, setTotalPages] = useState(1);
  const [totalSessions, setTotalSessions] = useState(0);

  const loadSessions = async () => {
    setLoading(true);
    try {
      const response = await chargingSessionsService.getSessions(searchRequest);
      if (response.ok && response.data) {
        // Handle paginated response structure
        if (response.data.items) {
          setSessions(response.data.items);
          setTotalPages(response.data.totalPages || 1);
          setTotalSessions(response.data.totalCount || 0);
        } else {
          // Fallback for direct array response
          setSessions(Array.isArray(response.data) ? response.data : []);
        }
      }
    } catch (error) {
      console.error("Failed to load sessions:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadSessions();
  }, [searchRequest]);

  const handleSearch = (value: string) => {
    setSearchRequest(prev => ({ ...prev, search: value, page: 1 }));
  };

  const handleStatusFilter = (status: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      status: status === "all" ? undefined : status, 
      page: 1 
    }));
  };

  const handleBrandFilter = (brand: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      brandCode: brand === "all" ? undefined : brand, 
      page: 1 
    }));
  };

  const handleDateFromFilter = (date: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      startDateFrom: date || undefined, 
      page: 1 
    }));
  };

  const handleDateToFilter = (date: string) => {
    setSearchRequest(prev => ({ 
      ...prev, 
      startDateTo: date || undefined, 
      page: 1 
    }));
  };

  const handlePageChange = (page: number) => {
    setSearchRequest(prev => ({ ...prev, page }));
  };

  const handleDeleteSession = async (sessionId: string) => {
    if (confirm("Are you sure you want to delete this charging session?")) {
      try {
        const response = await chargingSessionsService.deleteSession(sessionId);
        if (response.ok) {
          loadSessions();
        }
      } catch (error) {
        console.error("Failed to delete session:", error);
      }
    }
  };

  const handleEndSession = async (sessionId: string) => {
    if (confirm("Are you sure you want to end this charging session?")) {
      try {
        const response = await chargingSessionsService.endSession(sessionId, {
          status: "completed",
          endTime: new Date().toISOString()
        });
        if (response.ok) {
          loadSessions();
        }
      } catch (error) {
        console.error("Failed to end session:", error);
      }
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case "active": return "text-success";
      case "starting": return "text-warning";
      case "completed": return "text-slate-500";
      case "failed": return "text-danger";
      case "cancelled": return "text-warning";
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string): keyof typeof import("lucide-react") => {
    switch (status.toLowerCase()) {
      case "active": return "Zap";
      case "starting": return "Clock";
      case "completed": return "CheckCircle";
      case "failed": return "XCircle";
      case "cancelled": return "Ban";
      default: return "Circle";
    }
  };

  const getStatusBadgeColor = (status: string) => {
    switch (status.toLowerCase()) {
      case "active": return "bg-success/10 text-success border-success/20";
      case "starting": return "bg-warning/10 text-warning border-warning/20";
      case "completed": return "bg-slate-100 text-slate-600 border-slate-200";
      case "failed": return "bg-danger/10 text-danger border-danger/20";
      case "cancelled": return "bg-orange-100 text-orange-600 border-orange-200";
      default: return "bg-slate-100 text-slate-600 border-slate-200";
    }
  };

  const formatDateTime = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleString();
  };

  const formatDuration = (startTime: string, endTime?: string) => {
    const start = new Date(startTime);
    const end = endTime ? new Date(endTime) : new Date();
    const diffMs = end.getTime() - start.getTime();
    
    const hours = Math.floor(diffMs / (1000 * 60 * 60));
    const minutes = Math.floor((diffMs % (1000 * 60 * 60)) / (1000 * 60));
    
    if (hours > 0) {
      return `${hours}h ${minutes}m`;
    }
    return `${minutes}m`;
  };

  const formatEnergy = (energy?: number) => {
    if (!energy) return "—";
    return `${energy.toFixed(2)} kWh`;
  };

  const formatCost = (cost?: number) => {
    if (!cost) return "—";
    return `$${cost.toFixed(2)}`;
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Charging Sessions</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-primary"
              onClick={() => navigate("/charging-sessions/monitoring")}
              className="flex items-center"
            >
              <Lucide icon="Activity" className="w-4 h-4 mr-2" />
              Live Monitoring
            </Button>
          </div>
        </div>

        {/* Search and Filters */}
        <div className="flex flex-col gap-4 mt-5 p-5 box box--stacked">
          <div className="flex flex-col lg:flex-row gap-4">
            <div className="flex-1">
              <FormInput
                placeholder="Search sessions..."
                className="group-[.mode--light]:placeholder-white/70 w-full"
                value={searchRequest.search || ""}
                onChange={(e) => handleSearch(e.target.value)}
              />
            </div>
            <div className="w-full lg:w-48">
              <FormSelect
                value={searchRequest.status || "all"}
                onChange={(e) => handleStatusFilter(e.target.value)}
              >
                <option value="all">All Status</option>
                <option value="active">Active</option>
                <option value="starting">Starting</option>
                <option value="completed">Completed</option>
                <option value="failed">Failed</option>
                <option value="cancelled">Cancelled</option>
              </FormSelect>
            </div>
            <div className="w-full lg:w-48">
              <FormSelect
                value={searchRequest.brandCode || "all"}
                onChange={(e) => handleBrandFilter(e.target.value)}
              >
                <option value="all">All Brands</option>
                <option value="ovolt">Ovolt</option>
                <option value="sharz">Sharz</option>
              </FormSelect>
            </div>
          </div>
          
          <div className="flex flex-col sm:flex-row gap-4">
            <div className="flex-1">
              <label className="block text-sm font-medium text-slate-600 mb-2">Start Date From:</label>
              <FormInput
                type="datetime-local"
                value={searchRequest.startDateFrom || ""}
                onChange={(e) => handleDateFromFilter(e.target.value)}
              />
            </div>
            <div className="flex-1">
              <label className="block text-sm font-medium text-slate-600 mb-2">Start Date To:</label>
              <FormInput
                type="datetime-local"
                value={searchRequest.startDateTo || ""}
                onChange={(e) => handleDateToFilter(e.target.value)}
              />
            </div>
          </div>
        </div>

        {/* Sessions Table */}
        <div className="mt-5 overflow-x-auto overflow-y-visible">
          <Table className="border-spacing-y-[10px] border-separate min-h-[400px]">
            <Table.Thead>
              <Table.Tr>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Session</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Station & User</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Status</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Duration</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Energy</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Cost</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Actions</Table.Th>
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {loading ? (
                <Table.Tr>
                  <Table.Td colSpan={7} className="text-center py-10">
                    <div className="flex items-center justify-center">
                      <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                      <span className="group-[.mode--light]:text-white">Loading sessions...</span>
                    </div>
                  </Table.Td>
                </Table.Tr>
              ) : sessions.length === 0 ? (
                <Table.Tr>
                  <Table.Td colSpan={7} className="text-center py-10">
                    <div className="text-slate-500 group-[.mode--light]:text-white/70">No sessions found</div>
                  </Table.Td>
                </Table.Tr>
              ) : (
                sessions.map((session, index) => (
                  <Table.Tr key={session.id}>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div>
                        <div className="font-medium text-primary">
                          #{session.id.slice(-8).toUpperCase()}
                        </div>
                        <div className="text-slate-500 text-xs mt-1">
                          {formatDateTime(session.startTime)}
                        </div>
                        {session.brandCode && (
                          <div className="inline-flex items-center px-2 py-1 mt-1 text-xs rounded-full bg-slate-100 text-slate-600">
                            {session.brandCode.toUpperCase()}
                          </div>
                        )}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div>
                        <div className="font-medium">{session.stationName}</div>
                        <div className="text-slate-500 text-xs">{session.chargerName}</div>
                        <div className="text-slate-600 text-sm mt-1">{session.userName}</div>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className={clsx(
                        "inline-flex items-center px-2 py-1 text-xs rounded-full border",
                        getStatusBadgeColor(session.status)
                      )}>
                        <Lucide
                          icon={getStatusIcon(session.status)}
                          className="w-3 h-3 mr-1"
                        />
                        <span className="capitalize font-medium">{session.status}</span>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="font-mono text-sm">
                        {formatDuration(session.startTime, session.endTime)}
                      </div>
                      {session.endTime && (
                        <div className="text-slate-500 text-xs">
                          Ended: {formatDateTime(session.endTime)}
                        </div>
                      )}
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="font-mono text-sm">
                        {formatEnergy(session.energyConsumed)}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="font-mono text-sm font-medium">
                        {formatCost(session.totalCost)}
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
                              sessions.length <= 2 && index === sessions.length - 1 
                                ? "top-end" 
                                : index >= sessions.length - 2 
                                ? "top-end" 
                                : "bottom-end"
                            }
                          >
                            <Menu.Item 
                              onClick={() => navigate(`/charging-sessions/${session.id}`)}
                            >
                              <Lucide icon="Eye" className="w-4 h-4 mr-2" />
                              View Details
                            </Menu.Item>
                            {(session.status === "active" || session.status === "starting") && (
                              <Menu.Item 
                                onClick={() => navigate(`/charging-sessions/${session.id}/realtime`)}
                              >
                                <Lucide icon="Activity" className="w-4 h-4 mr-2" />
                                Live Data
                              </Menu.Item>
                            )}
                            {(session.status === "active" || session.status === "starting") && (
                              <Menu.Item
                                onClick={() => handleEndSession(session.id)}
                                className="text-warning"
                              >
                                <Lucide icon="StopCircle" className="w-4 h-4 mr-2" />
                                End Session
                              </Menu.Item>
                            )}
                            <Menu.Item
                              onClick={() => handleDeleteSession(session.id)}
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
              {Math.min((searchRequest.page || 1) * (searchRequest.perPage || 20), totalSessions)} of{" "}
              {totalSessions} sessions
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Main;