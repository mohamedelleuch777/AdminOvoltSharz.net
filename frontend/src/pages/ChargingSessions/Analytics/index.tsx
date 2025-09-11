import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { FormInput, FormSelect } from "@/components/Base/Form";
import { 
  chargingSessionsService, 
  ChargingSessionStats 
} from "@/services/chargingSessions";

function Main() {
  const navigate = useNavigate();
  const [stats, setStats] = useState<ChargingSessionStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [dateFrom, setDateFrom] = useState("");
  const [dateTo, setDateTo] = useState("");
  const [timeRange, setTimeRange] = useState("7days");

  const loadStats = async (from?: string, to?: string) => {
    setLoading(true);
    try {
      const response = await chargingSessionsService.getSessionStats(from, to);
      if (response.ok && response.data) {
        setStats(response.data);
      }
    } catch (error) {
      console.error("Failed to load session stats:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    // Set default date range
    const now = new Date();
    const weekAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
    
    setDateFrom(weekAgo.toISOString().split('T')[0]);
    setDateTo(now.toISOString().split('T')[0]);
    
    loadStats(weekAgo.toISOString(), now.toISOString());
  }, []);

  const handleTimeRangeChange = (range: string) => {
    setTimeRange(range);
    const now = new Date();
    let from: Date;

    switch (range) {
      case "24hours":
        from = new Date(now.getTime() - 24 * 60 * 60 * 1000);
        break;
      case "7days":
        from = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
        break;
      case "30days":
        from = new Date(now.getTime() - 30 * 24 * 60 * 60 * 1000);
        break;
      case "custom":
        return; // Don't auto-load for custom range
      default:
        from = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
    }

    const fromStr = from.toISOString();
    const toStr = now.toISOString();
    
    setDateFrom(from.toISOString().split('T')[0]);
    setDateTo(now.toISOString().split('T')[0]);
    
    loadStats(fromStr, toStr);
  };

  const handleCustomDateFilter = () => {
    if (dateFrom && dateTo) {
      const from = new Date(dateFrom + 'T00:00:00').toISOString();
      const to = new Date(dateTo + 'T23:59:59').toISOString();
      loadStats(from, to);
    }
  };

  const calculatePercentage = (value: number, total: number) => {
    return total > 0 ? ((value / total) * 100).toFixed(1) : "0";
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case "completed": return "bg-success";
      case "active": return "bg-primary";
      case "failed": return "bg-danger";
      case "cancelled": return "bg-warning";
      default: return "bg-slate-400";
    }
  };

  const getBrandColor = (brand: string, index: number) => {
    const colors = [
      "bg-primary", "bg-success", "bg-warning", "bg-danger", 
      "bg-purple-500", "bg-orange-500", "bg-pink-500", "bg-indigo-500"
    ];
    return colors[index % colors.length];
  };

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12 flex items-center justify-center py-20">
          <Lucide icon="Loader2" className="w-8 h-8 animate-spin mr-3" />
          <span className="text-lg">Loading analytics...</span>
        </div>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">
            Session Analytics
          </div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-primary"
              onClick={() => navigate("/charging-sessions/monitoring")}
              className="flex items-center"
            >
              <Lucide icon="Activity" className="w-4 h-4 mr-2" />
              Live Monitoring
            </Button>
            <Button
              variant="outline-primary"
              onClick={() => navigate("/charging-sessions")}
              className="flex items-center"
            >
              <Lucide icon="List" className="w-4 h-4 mr-2" />
              All Sessions
            </Button>
          </div>
        </div>

        {/* Date Range Filters */}
        <div className="flex flex-col lg:flex-row gap-4 mt-5 p-5 box box--stacked">
          <div className="flex flex-col sm:flex-row gap-4 flex-1">
            <div className="w-full sm:w-48">
              <FormSelect
                value={timeRange}
                onChange={(e) => handleTimeRangeChange(e.target.value)}
              >
                <option value="24hours">Last 24 Hours</option>
                <option value="7days">Last 7 Days</option>
                <option value="30days">Last 30 Days</option>
                <option value="custom">Custom Range</option>
              </FormSelect>
            </div>
            
            {timeRange === "custom" && (
              <>
                <div className="flex-1">
                  <FormInput
                    type="date"
                    value={dateFrom}
                    onChange={(e) => setDateFrom(e.target.value)}
                  />
                </div>
                <div className="flex-1">
                  <FormInput
                    type="date"
                    value={dateTo}
                    onChange={(e) => setDateTo(e.target.value)}
                  />
                </div>
                <Button
                  variant="primary"
                  onClick={handleCustomDateFilter}
                  className="flex items-center"
                >
                  <Lucide icon="Filter" className="w-4 h-4 mr-2" />
                  Apply
                </Button>
              </>
            )}
          </div>
        </div>

        {stats && (
          <>
            {/* Key Metrics */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mt-5">
              <div className="p-6 box box--stacked">
                <div className="flex items-center">
                  <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-primary/10">
                    <Lucide icon="BarChart3" className="w-6 h-6 text-primary" />
                  </div>
                  <div className="ml-4">
                    <div className="text-2xl font-bold">{stats.totalSessions}</div>
                    <div className="text-slate-500 text-sm">Total Sessions</div>
                  </div>
                </div>
              </div>

              <div className="p-6 box box--stacked">
                <div className="flex items-center">
                  <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-success/10">
                    <Lucide icon="Zap" className="w-6 h-6 text-success" />
                  </div>
                  <div className="ml-4">
                    <div className="text-2xl font-bold">{stats.activeSessions}</div>
                    <div className="text-slate-500 text-sm">Active Sessions</div>
                  </div>
                </div>
              </div>

              <div className="p-6 box box--stacked">
                <div className="flex items-center">
                  <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-warning/10">
                    <Lucide icon="Activity" className="w-6 h-6 text-warning" />
                  </div>
                  <div className="ml-4">
                    <div className="text-2xl font-bold">{stats.totalEnergyConsumed.toFixed(1)}</div>
                    <div className="text-slate-500 text-sm">kWh Consumed</div>
                  </div>
                </div>
              </div>

              <div className="p-6 box box--stacked">
                <div className="flex items-center">
                  <div className="w-12 h-12 flex items-center justify-center rounded-lg bg-success/10">
                    <Lucide icon="DollarSign" className="w-6 h-6 text-success" />
                  </div>
                  <div className="ml-4">
                    <div className="text-2xl font-bold">${stats.totalRevenue.toFixed(2)}</div>
                    <div className="text-slate-500 text-sm">Total Revenue</div>
                  </div>
                </div>
              </div>
            </div>

            {/* Performance Metrics */}
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mt-6">
              <div className="p-6 box box--stacked">
                <h3 className="text-lg font-medium mb-4">Performance Metrics</h3>
                <div className="space-y-4">
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Average Session Duration</span>
                    <span className="font-medium">{stats.averageSessionDuration.toFixed(0)} min</span>
                  </div>
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Average Energy per Session</span>
                    <span className="font-medium">{stats.averageEnergyPerSession.toFixed(2)} kWh</span>
                  </div>
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Completion Rate</span>
                    <span className="font-medium">
                      {calculatePercentage(stats.completedSessions, stats.totalSessions)}%
                    </span>
                  </div>
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Failure Rate</span>
                    <span className="font-medium">
                      {calculatePercentage(stats.failedSessions, stats.totalSessions)}%
                    </span>
                  </div>
                </div>
              </div>

              <div className="p-6 box box--stacked">
                <h3 className="text-lg font-medium mb-4">Session Status Distribution</h3>
                <div className="space-y-3">
                  {Object.entries(stats.sessionsByStatus).map(([status, count]) => (
                    <div key={status} className="flex items-center">
                      <div className="flex-1">
                        <div className="flex justify-between items-center mb-1">
                          <span className="capitalize font-medium">{status}</span>
                          <span className="text-sm text-slate-500">
                            {count} ({calculatePercentage(count, stats.totalSessions)}%)
                          </span>
                        </div>
                        <div className="w-full bg-slate-200 rounded-full h-2">
                          <div
                            className={`h-2 rounded-full ${getStatusColor(status)}`}
                            style={{ width: `${calculatePercentage(count, stats.totalSessions)}%` }}
                          ></div>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>

            {/* Brand Analytics */}
            {Object.keys(stats.sessionsByBrand).length > 0 && (
              <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mt-6">
                <div className="p-6 box box--stacked">
                  <h3 className="text-lg font-medium mb-4">Sessions by Brand</h3>
                  <div className="space-y-3">
                    {Object.entries(stats.sessionsByBrand).map(([brand, count], index) => (
                      <div key={brand} className="flex items-center">
                        <div className="flex-1">
                          <div className="flex justify-between items-center mb-1">
                            <span className="uppercase font-medium">{brand}</span>
                            <span className="text-sm text-slate-500">
                              {count} ({calculatePercentage(count, stats.totalSessions)}%)
                            </span>
                          </div>
                          <div className="w-full bg-slate-200 rounded-full h-2">
                            <div
                              className={`h-2 rounded-full ${getBrandColor(brand, index)}`}
                              style={{ width: `${calculatePercentage(count, stats.totalSessions)}%` }}
                            ></div>
                          </div>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>

                <div className="p-6 box box--stacked">
                  <h3 className="text-lg font-medium mb-4">Revenue by Brand</h3>
                  <div className="space-y-3">
                    {Object.entries(stats.revenueByBrand).map(([brand, revenue], index) => (
                      <div key={brand} className="flex items-center">
                        <div className="flex-1">
                          <div className="flex justify-between items-center mb-1">
                            <span className="uppercase font-medium">{brand}</span>
                            <span className="text-sm text-slate-500">
                              ${revenue.toFixed(2)} ({calculatePercentage(revenue, stats.totalRevenue)}%)
                            </span>
                          </div>
                          <div className="w-full bg-slate-200 rounded-full h-2">
                            <div
                              className={`h-2 rounded-full ${getBrandColor(brand, index)}`}
                              style={{ width: `${calculatePercentage(revenue, stats.totalRevenue)}%` }}
                            ></div>
                          </div>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            )}

            {/* Summary Cards */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mt-6">
              <div className="p-6 box box--stacked text-center">
                <div className="w-16 h-16 bg-success/10 rounded-full flex items-center justify-center mx-auto mb-3">
                  <Lucide icon="CheckCircle" className="w-8 h-8 text-success" />
                </div>
                <div className="text-2xl font-bold text-success mb-1">{stats.completedSessions}</div>
                <div className="text-sm text-slate-500">Completed Sessions</div>
                <div className="text-xs text-slate-400 mt-1">
                  {calculatePercentage(stats.completedSessions, stats.totalSessions)}% of total
                </div>
              </div>

              <div className="p-6 box box--stacked text-center">
                <div className="w-16 h-16 bg-danger/10 rounded-full flex items-center justify-center mx-auto mb-3">
                  <Lucide icon="XCircle" className="w-8 h-8 text-danger" />
                </div>
                <div className="text-2xl font-bold text-danger mb-1">{stats.failedSessions}</div>
                <div className="text-sm text-slate-500">Failed Sessions</div>
                <div className="text-xs text-slate-400 mt-1">
                  {calculatePercentage(stats.failedSessions, stats.totalSessions)}% of total
                </div>
              </div>

              <div className="p-6 box box--stacked text-center">
                <div className="w-16 h-16 bg-primary/10 rounded-full flex items-center justify-center mx-auto mb-3">
                  <Lucide icon="TrendingUp" className="w-8 h-8 text-primary" />
                </div>
                <div className="text-2xl font-bold text-primary mb-1">
                  ${(stats.totalRevenue / Math.max(stats.totalSessions, 1)).toFixed(2)}
                </div>
                <div className="text-sm text-slate-500">Avg Revenue/Session</div>
                <div className="text-xs text-slate-400 mt-1">
                  {stats.totalEnergyConsumed > 0 
                    ? `$${(stats.totalRevenue / stats.totalEnergyConsumed).toFixed(2)}/kWh` 
                    : "No data"}
                </div>
              </div>
            </div>
          </>
        )}
      </div>
    </div>
  );
}

export default Main;