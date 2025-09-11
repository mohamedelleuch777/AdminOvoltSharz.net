import { useState, useEffect, useRef } from "react";
import Lucide from "@/components/Base/Lucide";
import Button from "@/components/Base/Button";
import { FormInput, FormSelect } from "@/components/Base/Form";
import LeafletMapLoader from "@/components/Base/LeafletMapLoader";
import { stationsService, Station } from "@/services/stations";
import clsx from "clsx";

function Main() {
  const [stations, setStations] = useState<Station[]>([]);
  const [filteredStations, setFilteredStations] = useState<Station[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedStation, setSelectedStation] = useState<Station | null>(null);
  const [filters, setFilters] = useState({
    search: "",
    status: "all",
    brand: "all"
  });
  const mapRef = useRef<any>(null);
  const markersRef = useRef<any[]>([]);
  const mapReadyRef = useRef<boolean>(false);

  const loadStations = async () => {
    setLoading(true);
    try {
      const response = await stationsService.getStations();
      if (response.ok && response.data) {
        setStations(response.data);
        setFilteredStations(response.data);
      }
    } catch (error) {
      console.error("Failed to load stations:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadStations();
  }, []);

  useEffect(() => {
    let filtered = stations;

    if (filters.search) {
      filtered = filtered.filter(station =>
        station.name.toLowerCase().includes(filters.search.toLowerCase()) ||
        station.address.toLowerCase().includes(filters.search.toLowerCase())
      );
    }

    if (filters.status !== "all") {
      filtered = filtered.filter(station => station.status === filters.status);
    }

    if (filters.brand !== "all") {
      filtered = filtered.filter(station => 
        station.brandVisibility.includes(filters.brand)
      );
    }

    setFilteredStations(filtered);
  }, [stations, filters]);

  const getStatusColor = (status: string) => {
    switch (status) {
      case "operational": return "#10b981";
      case "maintenance": return "#f59e0b";
      case "offline": return "#ef4444";
      default: return "#64748b";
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

  // Function to update markers on the map
  const updateMapMarkers = () => {
    if (!mapRef.current || !mapRef.current.leaflet || !mapReadyRef.current) return;

    const { map, leaflet } = mapRef.current;

    // Additional safety check - ensure map container exists
    if (!map.getContainer()) return;

    // Clear existing markers
    markersRef.current.forEach(marker => {
      try {
        map.removeLayer(marker);
      } catch (e) {
        // Silently ignore errors when removing markers
      }
    });
    markersRef.current = [];

    // Add new markers for filtered stations
    filteredStations.forEach((station) => {
      try {
        const color = getStatusColor(station.status);
        
        const marker = leaflet.marker([station.latitude, station.longitude], {
          icon: leaflet.divIcon({
            className: 'custom-marker',
            html: `
              <div style="
                background-color: ${color};
                width: 20px;
                height: 20px;
                border-radius: 50%;
                border: 3px solid white;
                box-shadow: 0 2px 4px rgba(0,0,0,0.3);
                display: flex;
                align-items: center;
                justify-content: center;
              ">
                <div style="
                  color: white;
                  font-size: 10px;
                  font-weight: bold;
                ">⚡</div>
              </div>
            `,
            iconSize: [26, 26],
            iconAnchor: [13, 13]
          })
        }).addTo(map);

      marker.bindPopup(`
        <div style="min-width: 200px;">
          <h3 style="margin: 0 0 8px 0; font-weight: 600;">${station.name}</h3>
          <p style="margin: 0 0 4px 0; font-size: 12px; color: #666;">${station.address}</p>
          <div style="display: flex; align-items: center; margin: 4px 0;">
            <span style="
              display: inline-block;
              width: 8px;
              height: 8px;
              border-radius: 50%;
              background-color: ${color};
              margin-right: 6px;
            "></span>
            <span style="font-size: 12px; text-transform: capitalize;">${station.status}</span>
          </div>
          <div style="font-size: 12px; margin: 4px 0;">
            Chargers: ${station.availableChargers}/${station.totalChargers} available
          </div>
          <div style="font-size: 12px; margin: 4px 0;">
            Types: ${station.chargers.map(c => c.connectorType).join(", ")}
          </div>
        </div>
      `);

        marker.on('click', () => {
          setSelectedStation(station);
        });

        markersRef.current.push(marker);
      } catch (e) {
        console.warn('Failed to create marker for station:', station.id, e);
      }
    });

    // Fit map to show all markers or center on selected station
    try {
      if (selectedStation) {
        map.setView([selectedStation.latitude, selectedStation.longitude], 15);
      } else if (filteredStations.length > 0 && markersRef.current.length > 0) {
        const group = leaflet.featureGroup(markersRef.current);
        if (group.getBounds().isValid()) {
          map.fitBounds(group.getBounds().pad(0.1));
        }
      }
    } catch (e) {
      console.warn('Failed to update map view:', e);
    }
  };

  // Update markers when filtered stations or selected station changes
  useEffect(() => {
    updateMapMarkers();
  }, [filteredStations, selectedStation]);

  // Cleanup on unmount
  useEffect(() => {
    return () => {
      mapReadyRef.current = false;
      markersRef.current = [];
    };
  }, []);

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Station Map</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-primary"
              onClick={loadStations}
              className="flex items-center"
            >
              <Lucide icon="RefreshCw" className="w-4 h-4 mr-2" />
              Refresh
            </Button>
          </div>
        </div>

        <div className="grid grid-cols-12 gap-6 mt-5">
          {/* Sidebar with Filters and Station List */}
          <div className="col-span-12 lg:col-span-4">
            {/* Filters */}
            <div className="p-5 box box--stacked">
              <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
                Filters
              </div>
              
              <div className="space-y-4">
                <div>
                  <label className="inline-block mb-2 text-sm">Search</label>
                  <FormInput
                    placeholder="Search stations..."
                    value={filters.search}
                    onChange={(e) => setFilters(prev => ({ ...prev, search: e.target.value }))}
                  />
                </div>

                <div>
                  <label className="inline-block mb-2 text-sm">Status</label>
                  <FormSelect
                    value={filters.status}
                    onChange={(e) => setFilters(prev => ({ ...prev, status: e.target.value }))}
                  >
                    <option value="all">All Status</option>
                    <option value="operational">Operational</option>
                    <option value="maintenance">Maintenance</option>
                    <option value="offline">Offline</option>
                  </FormSelect>
                </div>

                <div>
                  <label className="inline-block mb-2 text-sm">Brand</label>
                  <FormSelect
                    value={filters.brand}
                    onChange={(e) => setFilters(prev => ({ ...prev, brand: e.target.value }))}
                  >
                    <option value="all">All Brands</option>
                    <option value="ovolt">Ovolt</option>
                    <option value="sharz">Sharz</option>
                  </FormSelect>
                </div>
              </div>
            </div>

            {/* Station List */}
            <div className="mt-5 p-5 box box--stacked">
              <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
                Stations ({filteredStations.length})
              </div>
              
              <div className="space-y-3 max-h-96 overflow-y-auto">
                {loading ? (
                  <div className="flex items-center justify-center py-8">
                    <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                    <span className="group-[.mode--light]:text-white">Loading...</span>
                  </div>
                ) : filteredStations.length === 0 ? (
                  <div className="text-slate-500 text-center py-8">
                    No stations found
                  </div>
                ) : (
                  filteredStations.map((station) => (
                    <div
                      key={station.id}
                      className={clsx(
                        "p-3 rounded-lg border cursor-pointer transition-all",
                        selectedStation?.id === station.id
                          ? "border-primary bg-primary/5"
                          : "border-slate-200 hover:border-slate-300"
                      )}
                      onClick={() => setSelectedStation(station)}
                    >
                      <div className="flex items-center justify-between">
                        <div className="flex items-center">
                          <div className="w-8 h-8 rounded-full bg-gradient-to-r from-theme-1 to-theme-2 flex items-center justify-center">
                            <Lucide icon="Zap" className="w-4 h-4 text-white" />
                          </div>
                          <div className="ml-3">
                            <div className="font-medium text-sm">{station.name}</div>
                            <div className="text-xs text-slate-500 mt-0.5">
                              {station.availableChargers}/{station.totalChargers} available
                            </div>
                          </div>
                        </div>
                        <div className={clsx("flex items-center text-xs")}>
                          <Lucide
                            icon={getStatusIcon(station.status) as keyof typeof import("lucide-react")}
                            className="w-3 h-3 mr-1"
                            style={{ color: getStatusColor(station.status) }}
                          />
                          <span style={{ color: getStatusColor(station.status) }}>
                            {station.status}
                          </span>
                        </div>
                      </div>
                      
                      <div className="mt-2 text-xs text-slate-500">
                        {station.address}
                      </div>
                      
                      <div className="flex gap-1 mt-2">
                        {station.brandVisibility.map((brand) => (
                          <span
                            key={brand}
                            className="px-2 py-0.5 text-xs rounded-full bg-slate-100 text-slate-600"
                          >
                            {brand}
                          </span>
                        ))}
                      </div>
                    </div>
                  ))
                )}
              </div>
            </div>
          </div>

          {/* Map */}
          <div className="col-span-12 lg:col-span-8">
            <div className="box box--stacked h-96 lg:h-[600px]">
              <LeafletMapLoader
                init={(callback) => {
                  const mapInstance = callback({
                    config: {
                      center: [40.7128, -74.0060], // New York coordinates as default
                      zoom: 10
                    }
                  });
                  
                  if (mapInstance) {
                    // Handle the async nature of mapInstance
                    if (mapInstance instanceof Promise) {
                      mapInstance.then(result => {
                        if (result) {
                          const { map, leaflet } = result;
                          
                          // Add tile layer
                          leaflet.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                            attribution: '© OpenStreetMap contributors'
                          }).addTo(map);

                          // Store map reference for later use
                          mapRef.current = { map, leaflet };
                          
                          // Wait for map to be ready before adding markers
                          map.whenReady(() => {
                            mapReadyRef.current = true;
                            updateMapMarkers();
                          });
                        }
                      });
                    } else if (mapInstance && typeof mapInstance === 'object' && 'map' in mapInstance && 'leaflet' in mapInstance) {
                      const { map, leaflet } = mapInstance as any;
                      
                      // Add tile layer
                      leaflet.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                        attribution: '© OpenStreetMap contributors'
                      }).addTo(map);

                      // Store map reference for later use
                      mapRef.current = { map, leaflet };
                      
                      // Wait for map to be ready before adding markers
                      map.whenReady(() => {
                        mapReadyRef.current = true;
                        updateMapMarkers();
                      });
                    }
                    
                    return mapInstance;
                  }
                }}
                className="w-full h-full rounded-lg"
              />
            </div>

            {/* Selected Station Details */}
            {selectedStation && (
              <div className="mt-5 p-5 box box--stacked">
                <div className="flex items-center justify-between mb-4">
                  <h3 className="text-lg font-medium">{selectedStation.name}</h3>
                  <Button
                    variant="outline-secondary"
                    size="sm"
                    onClick={() => setSelectedStation(null)}
                  >
                    <Lucide icon="X" className="w-4 h-4" />
                  </Button>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div>
                    <div className="text-sm font-medium mb-2">Status</div>
                    <div className={clsx("flex items-center")}>
                      <Lucide
                        icon={getStatusIcon(selectedStation.status) as keyof typeof import("lucide-react")}
                        className="w-4 h-4 mr-2"
                        style={{ color: getStatusColor(selectedStation.status) }}
                      />
                      <span style={{ color: getStatusColor(selectedStation.status) }}>
                        {selectedStation.status}
                      </span>
                    </div>
                  </div>

                  <div>
                    <div className="text-sm font-medium mb-2">Chargers</div>
                    <div className="text-sm">
                      {selectedStation.availableChargers}/{selectedStation.totalChargers} available
                    </div>
                  </div>

                  <div className="md:col-span-2">
                    <div className="text-sm font-medium mb-2">Address</div>
                    <div className="text-sm text-slate-600">{selectedStation.address}</div>
                  </div>

                  <div>
                    <div className="text-sm font-medium mb-2">Coordinates</div>
                    <div className="text-sm text-slate-600">
                      {selectedStation.latitude.toFixed(6)}, {selectedStation.longitude.toFixed(6)}
                    </div>
                  </div>

                  <div>
                    <div className="text-sm font-medium mb-2">Contact</div>
                    <div className="text-sm text-slate-600">
                      {selectedStation.contact.phone && (
                        <div>Phone: {selectedStation.contact.phone}</div>
                      )}
                      {selectedStation.contact.email && (
                        <div>Email: {selectedStation.contact.email}</div>
                      )}
                    </div>
                  </div>

                  <div className="md:col-span-2">
                    <div className="text-sm font-medium mb-2">Charger Details</div>
                    <div className="space-y-2">
                      {selectedStation.chargers.map((charger, index) => (
                        <div key={index} className="flex items-center justify-between p-2 bg-slate-50 rounded">
                          <div className="flex items-center">
                            <Lucide icon="Zap" className="w-4 h-4 mr-2 text-primary" />
                            <span className="text-sm">
                              {charger.type} - {charger.powerKW}kW ({charger.connectorType})
                            </span>
                          </div>
                          <span className={clsx("text-xs px-2 py-1 rounded-full", {
                            "bg-success/10 text-success": charger.status === "available",
                            "bg-warning/10 text-warning": charger.status === "occupied",
                            "bg-danger/10 text-danger": charger.status === "offline"
                          })}>
                            {charger.status}
                          </span>
                        </div>
                      ))}
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

export default Main;