import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import Table from "@/components/Base/Table";
import { FormInput, FormSelect } from "@/components/Base/Form";
import { Menu } from "@/components/Base/Headless";
import { 
  chargingSessionsService, 
  ActiveSession, 
  ChargingSessionStats 
} from "@/services/chargingSessions";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [activeSessions, setActiveSessions] = useState<ActiveSession[]>([]);
  const [stats, setStats] = useState<ChargingSessionStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [refreshInterval, setRefreshInterval] = useState<NodeJS.Timeout | null>(null);
  const [autoRefresh, setAutoRefresh] = useState(true);

  const loadActiveSessions = async () => {
    try {
      const response = await chargingSessionsService.getActiveSessions();
      if (response.ok && response.data) {
        setActiveSessions(Array.isArray(response.data) ? response.data : []);
      }
    } catch (error) {
      console.error("Failed to load active sessions:", error);
    }
  };

  const loadStats = async () => {
    try {
      const response = await chargingSessionsService.getSessionStats();
      if (response.ok && response.data) {
        setStats(response.data);
      }
    } catch (error) {
      console.error("Failed to load session stats:", error);
    }
  };

  const loadData = async () => {
    setLoading(true);
    try {
      await Promise.all([loadActiveSessions(), loadStats()]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();

    if (autoRefresh) {
      const interval = setInterval(() => {
        loadActiveSessions();
        loadStats();
      }, 30000); // Refresh every 30 seconds
      setRefreshInterval(interval);
    }

    return () => {
      if (refreshInterval) {
        clearInterval(refreshInterval);
      }
    };
  }, [autoRefresh]);

  const handleEndSession = async (sessionId: string) => {
    if (confirm("Are you sure you want to end this charging session?")) {
      try {
        const response = await chargingSessionsService.endSession(sessionId, {
          status: "completed",
          endTime: new Date().toISOString()
        });
        if (response.ok) {
          loadData();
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
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string): keyof typeof import("lucide-react") => {
    switch (status.toLowerCase()) {
      case "active": return "Zap";
      case "starting": return "Clock";
      case "completed": return "CheckCircle";
      case "failed": return "XCircle";
      default: return "Circle";
    }
  };

  const formatElapsedTime = (elapsedTimeStr: string) => {
    try {
      // Parse the elapsed time string (e.g., "01:23:45" or "PT1H23M45S")
      const parts = elapsedTimeStr.split(":");
      if (parts.length >= 2) {
        const hours = parseInt(parts[0]);
        const minutes = parseInt(parts[1]);
        if (hours > 0) {
          return `${hours}h ${minutes}m`;
        }
        return `${minutes}m`;
      }
      return elapsedTimeStr;
    } catch {
      return elapsedTimeStr;
    }
  };

  const formatPower = (power?: number) => {
    if (!power) return "—";
    return `${power.toFixed(1)} kW`;
  };

  const formatEnergy = (energy?: number) => {
    if (!energy) return "—";
    return `${energy.toFixed(2)} kWh`;
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">
            Session Monitoring
          </div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant={autoRefresh ? "primary" : "outline-primary"}
              onClick={() => setAutoRefresh(!autoRefresh)}
              className="flex items-center"
            >
              <Lucide icon="RefreshCw" className="w-4 h-4 mr-2" />
              Auto Refresh: {autoRefresh ? "ON" : "OFF"}
            </Button>
            <Button
              variant="outline-primary"
              onClick={loadData}
              className="flex items-center"
            >
              <Lucide icon="RefreshCw" className="w-4 h-4 mr-2" />
              Refresh Now
            </Button>
            <Button
              variant="primary"
              onClick={() => navigate("/charging-sessions")}
              className="flex items-center"
            >
              <Lucide icon="List" className="w-4 h-4 mr-2" />
              View All Sessions
            </Button>
          </div>
        </div>

        {/* Stats Cards */}
        {stats && (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 mt-5">
            <div className="p-5 box box--stacked">
              <div className="flex items-center">
                <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-success/10">
                  <Lucide icon="Zap" className="w-6 h-6 text-success" />
                </div>
                <div className="ml-4">
                  <div className="text-base font-medium">{stats.activeSessions}</div>
                  <div className="text-slate-500 text-xs">Active Sessions</div>
                </div>
              </div>
            </div>

            <div className="p-5 box box--stacked">
              <div className="flex items-center">
                <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-primary/10">
                  <Lucide icon="BarChart3" className="w-6 h-6 text-primary" />
                </div>
                <div className="ml-4">
                  <div className="text-base font-medium">{stats.totalSessions}</div>
                  <div className="text-slate-500 text-xs">Total Today</div>
                </div>
              </div>
            </div>

            <div className="p-5 box box--stacked">
              <div className="flex items-center">
                <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-warning/10">
                  <Lucide icon="Activity" className="w-6 h-6 text-warning" />
                </div>
                <div className="ml-4">
                  <div className="text-base font-medium">{stats.totalEnergyConsumed.toFixed(1)} kWh</div>
                  <div className="text-slate-500 text-xs">Energy Consumed</div>
                </div>
              </div>
            </div>

            <div className="p-5 box box--stacked">
              <div className="flex items-center">
                <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-success/10">
                  <Lucide icon="DollarSign" className="w-6 h-6 text-success" />
                </div>
                <div className="ml-4">
                  <div className="text-base font-medium">${stats.totalRevenue.toFixed(2)}</div>
                  <div className="text-slate-500 text-xs">Revenue Today</div>
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Active Sessions Table */}
        <div className="mt-5">
          <div className="p-5 box box--stacked">
            <div className="flex items-center mb-4">
              <h3 className="text-lg font-medium">Active Charging Sessions</h3>
              <div className="ml-auto flex items-center text-sm text-slate-500">
                <div className="w-2 h-2 bg-green-500 rounded-full mr-2"></div>
                Live Data
              </div>
            </div>

            <div className="overflow-x-auto">
              <Table className="border-spacing-y-[10px] border-separate min-h-[300px]">
                <Table.Thead>
                  <Table.Tr>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Station & User
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Status
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Duration
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Power
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Energy
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      ETA
                    </Table.Th>
                    <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">
                      Actions
                    </Table.Th>
                  </Table.Tr>
                </Table.Thead>
                <Table.Tbody>
                  {loading ? (
                    <Table.Tr>
                      <Table.Td colSpan={7} className="text-center py-10">
                        <div className="flex items-center justify-center">
                          <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                          <span className="group-[.mode--light]:text-white">Loading active sessions...</span>
                        </div>
                      </Table.Td>
                    </Table.Tr>
                  ) : activeSessions.length === 0 ? (
                    <Table.Tr>
                      <Table.Td colSpan={7} className="text-center py-10">
                        <div className="flex flex-col items-center">
                          <Lucide icon="Zap" className="w-12 h-12 text-slate-300 mb-3" />
                          <div className="text-slate-500 group-[.mode--light]:text-white/70 font-medium">
                            No active charging sessions
                          </div>
                          <div className="text-slate-400 text-sm mt-1">
                            Sessions will appear here when users start charging
                          </div>
                        </div>
                      </Table.Td>
                    </Table.Tr>
                  ) : (
                    activeSessions.map((session) => (
                      <Table.Tr key={session.id}>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div>
                            <div className="font-medium">{session.stationName}</div>
                            <div className="text-slate-500 text-xs">{session.chargerName}</div>
                            <div className="text-slate-600 text-sm mt-1">{session.userName}</div>
                          </div>
                        </Table.Td>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div className={clsx("flex items-center", getStatusColor(session.status))}>
                            <Lucide
                              icon={getStatusIcon(session.status)}
                              className="w-3.5 h-3.5 mr-2"
                            />
                            <span className="capitalize font-medium">{session.status}</span>
                          </div>
                        </Table.Td>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div className="font-mono text-sm">
                            {formatElapsedTime(session.elapsedTime)}
                          </div>
                        </Table.Td>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div className="font-mono text-sm">
                            {formatPower(session.currentPower)}
                          </div>
                        </Table.Td>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div className="font-mono text-sm">
                            {formatEnergy(session.energyConsumedSoFar)}
                          </div>
                        </Table.Td>
                        <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                          <div className="font-mono text-sm text-slate-600">
                            {session.estimatedTimeRemaining ? 
                              `${Math.round(session.estimatedTimeRemaining)}m` : 
                              "—"
                            }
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
                              <Menu.Items className="w-40" placement="bottom-end">
                                <Menu.Item 
                                  onClick={() => navigate(`/charging-sessions/${session.id}`)}
                                >
                                  <Lucide icon="Eye" className="w-4 h-4 mr-2" />
                                  View Details
                                </Menu.Item>
                                <Menu.Item 
                                  onClick={() => navigate(`/charging-sessions/${session.id}/realtime`)}
                                >
                                  <Lucide icon="Activity" className="w-4 h-4 mr-2" />
                                  Live Data
                                </Menu.Item>
                                <Menu.Item
                                  onClick={() => handleEndSession(session.id)}
                                  className="text-warning"
                                >
                                  <Lucide icon="StopCircle" className="w-4 h-4 mr-2" />
                                  End Session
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
          </div>
        </div>
      </div>
    </div>
  );
}

export default Main;