import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { 
  chargingSessionsService, 
  ChargingSession, 
  ChargingSessionRealtime 
} from "@/services/chargingSessions";
import clsx from "clsx";

function Main() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [session, setSession] = useState<ChargingSession | null>(null);
  const [realtimeData, setRealtimeData] = useState<ChargingSessionRealtime | null>(null);
  const [loading, setLoading] = useState(true);
  const [refreshInterval, setRefreshInterval] = useState<NodeJS.Timeout | null>(null);

  const loadSession = async () => {
    if (!id) return;
    
    try {
      const response = await chargingSessionsService.getSessionById(id);
      if (response.ok && response.data) {
        setSession(response.data);
        
        // Load real-time data if session is active
        if (response.data.status === "active" || response.data.status === "starting") {
          loadRealtimeData();
        }
      }
    } catch (error) {
      console.error("Failed to load session:", error);
    } finally {
      setLoading(false);
    }
  };

  const loadRealtimeData = async () => {
    if (!id) return;
    
    try {
      const response = await chargingSessionsService.getRealtimeData(id);
      if (response.ok && response.data) {
        setRealtimeData(response.data);
      }
    } catch (error) {
      console.error("Failed to load real-time data:", error);
    }
  };

  useEffect(() => {
    loadSession();

    // Set up auto-refresh for active sessions
    if (session?.status === "active" || session?.status === "starting") {
      const interval = setInterval(() => {
        loadSession();
        loadRealtimeData();
      }, 10000); // Refresh every 10 seconds
      setRefreshInterval(interval);
    }

    return () => {
      if (refreshInterval) {
        clearInterval(refreshInterval);
      }
    };
  }, [id, session?.status]);

  const handleEndSession = async () => {
    if (!id || !session) return;
    
    if (confirm("Are you sure you want to end this charging session?")) {
      try {
        const response = await chargingSessionsService.endSession(id, {
          status: "completed",
          endTime: new Date().toISOString()
        });
        if (response.ok) {
          loadSession();
        }
      } catch (error) {
        console.error("Failed to end session:", error);
      }
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case "active": return "bg-success/10 text-success border-success/20";
      case "starting": return "bg-warning/10 text-warning border-warning/20";
      case "completed": return "bg-slate-100 text-slate-600 border-slate-200";
      case "failed": return "bg-danger/10 text-danger border-danger/20";
      case "cancelled": return "bg-orange-100 text-orange-600 border-orange-200";
      default: return "bg-slate-100 text-slate-600 border-slate-200";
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

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12 flex items-center justify-center py-20">
          <Lucide icon="Loader2" className="w-8 h-8 animate-spin mr-3" />
          <span className="text-lg">Loading session details...</span>
        </div>
      </div>
    );
  }

  if (!session) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12 text-center py-20">
          <Lucide icon="AlertCircle" className="w-16 h-16 text-slate-300 mx-auto mb-4" />
          <h2 className="text-xl font-medium text-slate-600 mb-2">Session Not Found</h2>
          <p className="text-slate-500">The requested charging session could not be found.</p>
          <Button
            variant="primary"
            className="mt-4"
            onClick={() => navigate("/charging-sessions")}
          >
            Back to Sessions
          </Button>
        </div>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="flex items-center">
            <Button
              variant="outline-secondary"
              size="sm"
              onClick={() => navigate("/charging-sessions")}
              className="mr-3"
            >
              <Lucide icon="ArrowLeft" className="w-4 h-4" />
            </Button>
            <div>
              <div className="text-base font-medium group-[.mode--light]:text-white">
                Session #{session.id.slice(-8).toUpperCase()}
              </div>
              <div className="text-sm text-slate-500">
                {session.stationName} - {session.chargerName}
              </div>
            </div>
          </div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            {(session.status === "active" || session.status === "starting") && (
              <Button
                variant="outline-warning"
                onClick={handleEndSession}
                className="flex items-center"
              >
                <Lucide icon="StopCircle" className="w-4 h-4 mr-2" />
                End Session
              </Button>
            )}
            <Button
              variant="outline-primary"
              onClick={loadSession}
              className="flex items-center"
            >
              <Lucide icon="RefreshCw" className="w-4 h-4 mr-2" />
              Refresh
            </Button>
          </div>
        </div>

        {/* Status and Basic Info */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 mt-5">
          <div className="lg:col-span-2">
            <div className="p-6 box box--stacked">
              <div className="flex items-start justify-between mb-6">
                <div>
                  <h3 className="text-lg font-medium mb-2">Session Information</h3>
                  <div className={clsx(
                    "inline-flex items-center px-3 py-1 text-sm rounded-full border font-medium",
                    getStatusColor(session.status)
                  )}>
                    <Lucide icon={getStatusIcon(session.status)} className="w-4 h-4 mr-2" />
                    <span className="capitalize">{session.status}</span>
                  </div>
                </div>
                {session.brandCode && (
                  <div className="inline-flex items-center px-3 py-1 text-sm rounded-full bg-primary/10 text-primary">
                    {session.brandCode.toUpperCase()}
                  </div>
                )}
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                  <h4 className="font-medium text-slate-700 mb-3">Station Details</h4>
                  <div className="space-y-2">
                    <div className="flex justify-between">
                      <span className="text-slate-500">Station:</span>
                      <span className="font-medium">{session.stationName}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-slate-500">Charger:</span>
                      <span className="font-medium">{session.chargerName}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-slate-500">Connector:</span>
                      <span className="font-medium">{session.connectorType}</span>
                    </div>
                  </div>
                </div>

                <div>
                  <h4 className="font-medium text-slate-700 mb-3">User Details</h4>
                  <div className="space-y-2">
                    <div className="flex justify-between">
                      <span className="text-slate-500">User:</span>
                      <span className="font-medium">{session.userName}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-slate-500">Email:</span>
                      <span className="font-medium">{session.userEmail}</span>
                    </div>
                    {session.userCardId && (
                      <div className="flex justify-between">
                        <span className="text-slate-500">Card ID:</span>
                        <span className="font-medium font-mono">{session.userCardId}</span>
                      </div>
                    )}
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div>
            <div className="p-6 box box--stacked">
              <h3 className="text-lg font-medium mb-4">Session Metrics</h3>
              <div className="space-y-4">
                <div className="text-center p-4 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-primary">
                    {session.energyConsumed ? `${session.energyConsumed.toFixed(2)} kWh` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">Energy Consumed</div>
                </div>
                
                <div className="text-center p-4 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-success">
                    {session.totalCost ? `$${session.totalCost.toFixed(2)}` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">Total Cost</div>
                </div>
                
                <div className="text-center p-4 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-warning">
                    {formatDuration(session.startTime, session.endTime)}
                  </div>
                  <div className="text-sm text-slate-500">Duration</div>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Real-time Data */}
        {realtimeData && (session.status === "active" || session.status === "starting") && (
          <div className="mt-6">
            <div className="p-6 box box--stacked">
              <div className="flex items-center justify-between mb-4">
                <h3 className="text-lg font-medium">Real-time Data</h3>
                <div className="flex items-center text-sm text-slate-500">
                  <div className="w-2 h-2 bg-green-500 rounded-full mr-2 animate-pulse"></div>
                  Live
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                <div className="text-center p-4 bg-blue-50 rounded-lg">
                  <div className="text-xl font-bold text-blue-600">
                    {realtimeData.currentPower ? `${realtimeData.currentPower.toFixed(1)} kW` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">Current Power</div>
                </div>
                
                <div className="text-center p-4 bg-purple-50 rounded-lg">
                  <div className="text-xl font-bold text-purple-600">
                    {realtimeData.currentVoltage ? `${realtimeData.currentVoltage.toFixed(0)} V` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">Voltage</div>
                </div>
                
                <div className="text-center p-4 bg-orange-50 rounded-lg">
                  <div className="text-xl font-bold text-orange-600">
                    {realtimeData.currentCurrent ? `${realtimeData.currentCurrent.toFixed(1)} A` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">Current</div>
                </div>
                
                <div className="text-center p-4 bg-green-50 rounded-lg">
                  <div className="text-xl font-bold text-green-600">
                    {realtimeData.estimatedTimeRemaining ? `${Math.round(realtimeData.estimatedTimeRemaining)}m` : "—"}
                  </div>
                  <div className="text-sm text-slate-500">ETA</div>
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Timeline and Session History */}
        <div className="mt-6">
          <div className="p-6 box box--stacked">
            <h3 className="text-lg font-medium mb-4">Session Timeline</h3>
            <div className="space-y-4">
              <div className="flex items-center">
                <div className="w-3 h-3 bg-blue-500 rounded-full mr-4"></div>
                <div className="flex-1">
                  <div className="flex justify-between items-center">
                    <span className="font-medium">Session Started</span>
                    <span className="text-sm text-slate-500">{formatDateTime(session.startTime)}</span>
                  </div>
                  <div className="text-sm text-slate-500">
                    User connected to {session.chargerName} at {session.stationName}
                  </div>
                </div>
              </div>

              {session.status === "active" && (
                <div className="flex items-center">
                  <div className="w-3 h-3 bg-green-500 rounded-full mr-4 animate-pulse"></div>
                  <div className="flex-1">
                    <div className="flex justify-between items-center">
                      <span className="font-medium">Charging in Progress</span>
                      <span className="text-sm text-slate-500">Now</span>
                    </div>
                    <div className="text-sm text-slate-500">
                      {session.energyConsumed ? `${session.energyConsumed.toFixed(2)} kWh consumed` : "Charging..."}
                    </div>
                  </div>
                </div>
              )}

              {session.endTime && (
                <div className="flex items-center">
                  <div className={clsx(
                    "w-3 h-3 rounded-full mr-4",
                    session.status === "completed" ? "bg-green-500" : "bg-red-500"
                  )}></div>
                  <div className="flex-1">
                    <div className="flex justify-between items-center">
                      <span className="font-medium">
                        Session {session.status === "completed" ? "Completed" : "Ended"}
                      </span>
                      <span className="text-sm text-slate-500">{formatDateTime(session.endTime)}</span>
                    </div>
                    <div className="text-sm text-slate-500">
                      {session.failureReason || "User disconnected from charger"}
                    </div>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>

        {/* Session Limits */}
        {(session.maxChargingAmount || session.maxChargingTime) && (
          <div className="mt-6">
            <div className="p-6 box box--stacked">
              <h3 className="text-lg font-medium mb-4">Session Limits</h3>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {session.maxChargingAmount && (
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Maximum Cost</span>
                    <span className="font-medium">${session.maxChargingAmount.toFixed(2)}</span>
                  </div>
                )}
                {session.maxChargingTime && (
                  <div className="flex justify-between items-center p-3 bg-slate-50 rounded-lg">
                    <span className="text-slate-600">Maximum Time</span>
                    <span className="font-medium">{session.maxChargingTime}</span>
                  </div>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Main;