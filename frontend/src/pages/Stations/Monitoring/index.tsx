import { useState, useEffect } from "react";
import Lucide from "@/components/Base/Lucide";
import { FormSelect } from "@/components/Base/Form";
import Button from "@/components/Base/Button";
import Table from "@/components/Base/Table";
import SystemMetricsDashboard from "@/components/SystemMetricsDashboard";
import StationHealthCard from "@/components/StationHealthCard";
import { monitoringService, SystemHealthSummary, StationHealthReport } from "@/services/monitoring";
import clsx from "clsx";

// Interfaces moved to monitoring service

function Main() {
  const [systemHealth, setSystemHealth] = useState<SystemHealthSummary>({
    totalStations: 0,
    onlineStations: 0,
    offlineStations: 0,
    maintenanceStations: 0,
    totalChargers: 0,
    availableChargers: 0,
    occupiedChargers: 0,
    offlineChargers: 0,
    systemUptimePercentage: 0,
    criticalAlerts: [],
    lastUpdated: new Date().toISOString()
  });

  const [stationHealthReports, setStationHealthReports] = useState<StationHealthReport[]>([]);
  const [loading, setLoading] = useState(true);
  const [refreshInterval, setRefreshInterval] = useState<NodeJS.Timeout | null>(null);

  // Mock data for demonstration
  useEffect(() => {
    const loadMockData = () => {
      setSystemHealth({
        totalStations: 45,
        onlineStations: 38,
        offlineStations: 4,
        maintenanceStations: 3,
        totalChargers: 180,
        availableChargers: 142,
        occupiedChargers: 28,
        offlineChargers: 10,
        systemUptimePercentage: 94.2,
        criticalAlerts: [
          "Station Alpha-7 offline for 2 hours",
          "Charger maintenance overdue at Beta Station"
        ],
        lastUpdated: new Date().toISOString()
      });

      setStationHealthReports([
        {
          stationId: "st-001",
          stationName: "Downtown Station",
          status: "operational",
          lastHeartbeat: new Date(Date.now() - 2 * 60 * 1000).toISOString(),
          isOnline: true,
          chargerHealths: [
            {
              chargerId: "ch-001",
              status: "available",
              temperature: 23.5,
              voltage: 230,
              current: 0,
              lastStatusUpdate: new Date().toISOString(),
              errors: [],
              requiresMaintenance: false
            },
            {
              chargerId: "ch-002",
              status: "occupied",
              temperature: 28.2,
              voltage: 230,
              current: 32,
              lastStatusUpdate: new Date().toISOString(),
              errors: [],
              requiresMaintenance: false
            }
          ],
          alerts: [],
          systemMetrics: {
            cpuUsage: 45.2,
            memoryUsage: 68.1,
            diskUsage: 23.4,
            networkLatency: 15
          }
        },
        {
          stationId: "st-002",
          stationName: "Mall Station",
          status: "maintenance",
          lastHeartbeat: new Date(Date.now() - 15 * 60 * 1000).toISOString(),
          isOnline: false,
          chargerHealths: [
            {
              chargerId: "ch-003",
              status: "maintenance",
              temperature: 25.1,
              voltage: 0,
              current: 0,
              lastStatusUpdate: new Date(Date.now() - 30 * 60 * 1000).toISOString(),
              errors: ["Voltage sensor fault"],
              requiresMaintenance: true
            }
          ],
          alerts: ["Charger maintenance required"],
          systemMetrics: {
            cpuUsage: 78.5,
            memoryUsage: 82.3,
            diskUsage: 34.7,
            networkLatency: 45
          }
        }
      ]);

      setLoading(false);
    };

    loadMockData();

    // Set up auto-refresh
    const interval = setInterval(loadMockData, 30000); // Refresh every 30 seconds
    setRefreshInterval(interval);

    return () => {
      if (interval) clearInterval(interval);
    };
  }, []);

  const getStatusColor = (status: string) => {
    switch (status) {
      case "operational": return "text-success";
      case "maintenance": return "text-warning";
      case "offline": return "text-danger";
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case "operational": return "CheckCircle";
      case "maintenance": return "AlertTriangle";
      case "offline": return "XCircle";
      default: return "Circle";
    }
  };

  const formatLastSeen = (timestamp: string) => {
    const diff = Date.now() - new Date(timestamp).getTime();
    const minutes = Math.floor(diff / 60000);
    if (minutes < 1) return "Just now";
    if (minutes < 60) return `${minutes}m ago`;
    const hours = Math.floor(minutes / 60);
    if (hours < 24) return `${hours}h ago`;
    return `${Math.floor(hours / 24)}d ago`;
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Station Monitoring</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-primary"
              onClick={() => window.location.reload()}
              className="flex items-center"
            >
              <Lucide icon="RefreshCw" className="w-4 h-4 mr-2" />
              Refresh
            </Button>
          </div>
        </div>

        {/* System Overview Dashboard */}
        <div className="mt-5">
          <SystemMetricsDashboard systemHealth={systemHealth} />
        </div>

        {/* Station Health Cards */}
        <div className="mt-8">
          <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
            <div className="text-base font-medium group-[.mode--light]:text-white">Station Health Overview</div>
            <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
              <FormSelect className="sm:w-44">
                <option value="all">All Stations</option>
                <option value="online">Online Only</option>
                <option value="offline">Offline Only</option>
                <option value="maintenance">Maintenance</option>
              </FormSelect>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5 mt-5">
            {loading ? (
              Array.from({ length: 6 }, (_, i) => (
                <div key={i} className="p-5 box box--stacked animate-pulse">
                  <div className="flex items-center mb-4">
                    <div className="w-10 h-10 bg-slate-200 rounded-full"></div>
                    <div className="ml-3 flex-1">
                      <div className="h-4 bg-slate-200 rounded w-3/4 mb-2"></div>
                      <div className="h-3 bg-slate-200 rounded w-1/2"></div>
                    </div>
                  </div>
                  <div className="space-y-2">
                    <div className="h-3 bg-slate-200 rounded"></div>
                    <div className="h-3 bg-slate-200 rounded w-2/3"></div>
                  </div>
                </div>
              ))
            ) : stationHealthReports.length === 0 ? (
              <div className="md:col-span-2 xl:col-span-3 p-10 text-center">
                <Lucide icon="Search" className="w-16 h-16 text-slate-400 mx-auto mb-4" />
                <div className="text-slate-500">No stations found</div>
              </div>
            ) : (
              stationHealthReports.map((report) => (
                <StationHealthCard
                  key={report.stationId}
                  healthReport={report}
                  onClick={() => {
                    // Handle station detail view
                    console.log("View station details:", report.stationId);
                  }}
                />
              ))
            )}
          </div>
        </div>

        {/* Detailed Station Health Table */}
        <div className="mt-8">
          <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
            <div className="text-base font-medium group-[.mode--light]:text-white">Detailed Station Status</div>
          </div>

          <div className="mt-3 overflow-auto">
            <Table className="border-spacing-y-[10px] border-separate">
              <Table.Thead>
                <Table.Tr>
                  <Table.Th className="border-b-0 whitespace-nowrap">Station</Table.Th>
                  <Table.Th className="border-b-0 whitespace-nowrap">Status</Table.Th>
                  <Table.Th className="border-b-0 whitespace-nowrap">Last Seen</Table.Th>
                  <Table.Th className="border-b-0 whitespace-nowrap">Chargers</Table.Th>
                  <Table.Th className="border-b-0 whitespace-nowrap">Alerts</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {loading ? (
                  <Table.Tr>
                    <Table.Td colSpan={5} className="text-center py-10">
                      <div className="flex items-center justify-center">
                        <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                        <span className="group-[.mode--light]:text-white">Loading station data...</span>
                      </div>
                    </Table.Td>
                  </Table.Tr>
                ) : (
                  stationHealthReports.map((report) => (
                    <Table.Tr key={report.stationId}>
                      <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                        <div className="flex items-center">
                          <div className="w-10 h-10 image-fit zoom-in">
                            <div className="w-full h-full bg-gradient-to-r from-theme-1 to-theme-2 rounded-full flex items-center justify-center">
                              <Lucide icon="Zap" className="w-5 h-5 text-white" />
                            </div>
                          </div>
                          <div className="ml-4">
                            <div className="font-medium whitespace-nowrap">
                              {report.stationName}
                            </div>
                            <div className="text-slate-500 text-xs mt-0.5">
                              ID: {report.stationId}
                            </div>
                          </div>
                        </div>
                      </Table.Td>
                      <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                        <div className={clsx("flex items-center", getStatusColor(report.status))}>
                          <Lucide
                            icon={getStatusIcon(report.status) as any}
                            className="w-3.5 h-3.5 mr-2"
                          />
                          <span className="capitalize">{report.status}</span>
                        </div>
                        {report.isOnline && (
                          <div className="flex items-center mt-1">
                            <div className="w-2 h-2 rounded-full bg-success animate-pulse mr-2"></div>
                            <span className="text-xs text-success">Live</span>
                          </div>
                        )}
                      </Table.Td>
                      <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                        <div className="whitespace-nowrap">
                          {formatLastSeen(report.lastHeartbeat)}
                        </div>
                      </Table.Td>
                      <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                        <div className="space-y-1">
                          {report.chargerHealths.map((charger) => (
                            <div key={charger.chargerId} className="flex items-center text-sm">
                              <div className={clsx("w-2 h-2 rounded-full mr-2", {
                                "bg-success": charger.status === "available",
                                "bg-warning": charger.status === "occupied",
                                "bg-danger": charger.status === "offline",
                                "bg-info": charger.status === "maintenance"
                              })}></div>
                              <span className="text-xs">
                                {charger.chargerId}: {charger.status}
                              </span>
                            </div>
                          ))}
                        </div>
                      </Table.Td>
                      <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                        {report.alerts.length > 0 ? (
                          <div className="space-y-1">
                            {report.alerts.map((alert, index) => (
                              <div key={index} className="text-xs text-warning">
                                <Lucide icon="AlertTriangle" className="w-3 h-3 inline mr-1" />
                                {alert}
                              </div>
                            ))}
                          </div>
                        ) : (
                          <div className="text-xs text-slate-500">No alerts</div>
                        )}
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
  );
}

export default Main;