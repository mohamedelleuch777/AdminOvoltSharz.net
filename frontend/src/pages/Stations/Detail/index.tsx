import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { stationsService, Station } from "@/services/stations";
import clsx from "clsx";

function Main() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [station, setStation] = useState<Station | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadStation = async () => {
      if (!id) {
        setError("Station ID is required");
        setLoading(false);
        return;
      }

      try {
        setLoading(true);
        const response = await stationsService.getStation(id);
        if (response.ok && response.data) {
          setStation(response.data);
        } else {
          setError(response.error?.message || "Failed to load station");
        }
      } catch (err) {
        setError("An error occurred while loading the station");
      } finally {
        setLoading(false);
      }
    };

    loadStation();
  }, [id]);

  const getStatusColor = (status: string) => {
    switch (status) {
      case "operational": return "text-success";
      case "maintenance": return "text-warning";
      case "offline": return "text-danger";
      case "available": return "text-success";
      case "occupied": return "text-warning";
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case "operational": return "CheckCircle";
      case "maintenance": return "AlertTriangle";
      case "offline": return "XCircle";
      case "available": return "CheckCircle";
      case "occupied": return "Zap";
      default: return "Circle";
    }
  };

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex items-center justify-center py-20">
            <Lucide icon="Loader2" className="w-8 h-8 animate-spin mr-3" />
            <span className="text-lg group-[.mode--light]:text-white">Loading station details...</span>
          </div>
        </div>
      </div>
    );
  }

  if (error || !station) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex flex-col items-center justify-center py-20">
            <Lucide icon="AlertCircle" className="w-16 h-16 text-danger mb-4" />
            <h2 className="text-xl font-semibold mb-2">Station Not Found</h2>
            <p className="text-slate-600 mb-6">{error || "The requested station could not be found."}</p>
            <Button 
              variant="primary" 
              onClick={() => navigate("/stations")}
              className="flex items-center"
            >
              <Lucide icon="ArrowLeft" className="w-4 h-4 mr-2" />
              Back to Stations
            </Button>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        {/* Header */}
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Station Details</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-primary"
              onClick={() => navigate("/stations")}
              className="flex items-center"
            >
              <Lucide icon="ArrowLeft" className="w-4 h-4 mr-2" />
              Back to Stations
            </Button>
            <Button
              variant="primary"
              onClick={() => navigate(`/stations/${station.id}/edit`)}
              className="flex items-center"
            >
              <Lucide icon="Edit2" className="w-4 h-4 mr-2" />
              Edit Station
            </Button>
          </div>
        </div>

        {/* Station Info Card */}
        <div className="mt-5 box p-5">
          <div className="flex flex-col lg:flex-row gap-6">
            {/* Station Image/Icon */}
            <div className="flex-none">
              <div className="w-32 h-32 bg-gradient-to-r from-theme-1 to-theme-2 rounded-xl flex items-center justify-center">
                <Lucide icon="Zap" className="w-16 h-16 text-white" />
              </div>
            </div>

            {/* Station Details */}
            <div className="flex-1">
              <div className="flex items-start justify-between">
                <div>
                  <h1 className="text-2xl font-bold">{station.name}</h1>
                  <p className="text-slate-600 mt-1">{station.address}</p>
                  <div className="flex items-center mt-2">
                    <Lucide icon="MapPin" className="w-4 h-4 text-slate-500 mr-1" />
                    <span className="text-sm text-slate-500">
                      {station.latitude.toFixed(6)}, {station.longitude.toFixed(6)}
                    </span>
                  </div>
                </div>
                <div className={clsx("flex items-center", getStatusColor(station.status))}>
                  <Lucide
                    icon={getStatusIcon(station.status) as any}
                    className="w-5 h-5 mr-2"
                  />
                  <span className="capitalize font-medium">{station.status}</span>
                </div>
              </div>

              {/* Station Stats */}
              <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mt-6">
                <div className="text-center p-3 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-primary">{station.totalChargers}</div>
                  <div className="text-sm text-slate-600">Total Chargers</div>
                </div>
                <div className="text-center p-3 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-success">{station.availableChargers}</div>
                  <div className="text-sm text-slate-600">Available</div>
                </div>
                <div className="text-center p-3 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-warning">{station.totalChargers - station.availableChargers}</div>
                  <div className="text-sm text-slate-600">In Use</div>
                </div>
                <div className="text-center p-3 bg-slate-50 rounded-lg">
                  <div className="text-2xl font-bold text-slate-600">{station.brandVisibility.length}</div>
                  <div className="text-sm text-slate-600">Brands</div>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Chargers Section */}
        <div className="mt-5 box">
          <div className="p-5 border-b border-slate-200">
            <h2 className="text-lg font-semibold">Chargers</h2>
          </div>
          <div className="p-5">
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {station.chargers.map((charger, index) => (
                <div key={charger.id} className="border border-slate-200 rounded-lg p-4">
                  <div className="flex items-center justify-between mb-3">
                    <h3 className="font-medium">Charger {index + 1}</h3>
                    <div className={clsx("flex items-center", getStatusColor(charger.status))}>
                      <Lucide
                        icon={getStatusIcon(charger.status) as any}
                        className="w-4 h-4 mr-1"
                      />
                      <span className="text-sm capitalize">{charger.status}</span>
                    </div>
                  </div>
                  <div className="space-y-2 text-sm">
                    <div className="flex justify-between">
                      <span className="text-slate-600">Type:</span>
                      <span>{charger.type}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-slate-600">Power:</span>
                      <span>{charger.powerKW} kW</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-slate-600">Connector:</span>
                      <span>{charger.connectorType}</span>
                    </div>
                    {charger.lastMaintenance && (
                      <div className="flex justify-between">
                        <span className="text-slate-600">Last Maintenance:</span>
                        <span>{new Date(charger.lastMaintenance).toLocaleDateString()}</span>
                      </div>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Contact & Additional Info */}
        <div className="mt-5 grid grid-cols-1 lg:grid-cols-2 gap-5">
          {/* Contact Information */}
          <div className="box">
            <div className="p-5 border-b border-slate-200">
              <h2 className="text-lg font-semibold">Contact Information</h2>
            </div>
            <div className="p-5 space-y-4">
              {station.contact.phone && (
                <div className="flex items-center">
                  <Lucide icon="Phone" className="w-4 h-4 text-slate-500 mr-3" />
                  <span>{station.contact.phone}</span>
                </div>
              )}
              {station.contact.email && (
                <div className="flex items-center">
                  <Lucide icon="Mail" className="w-4 h-4 text-slate-500 mr-3" />
                  <span>{station.contact.email}</span>
                </div>
              )}
              {Object.keys(station.contact.socialLinks || {}).length > 0 && (
                <div>
                  <div className="text-sm text-slate-600 mb-2">Social Links:</div>
                  <div className="space-y-2">
                    {Object.entries(station.contact.socialLinks || {}).map(([platform, url]) => (
                      <div key={platform} className="flex items-center">
                        <Lucide icon="ExternalLink" className="w-4 h-4 text-slate-500 mr-3" />
                        <a href={url} target="_blank" rel="noopener noreferrer" className="text-primary hover:underline">
                          {platform}
                        </a>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </div>
          </div>

          {/* Operating Hours */}
          <div className="box">
            <div className="p-5 border-b border-slate-200">
              <h2 className="text-lg font-semibold">Operating Hours</h2>
            </div>
            <div className="p-5">
              {Object.keys(station.hours || {}).length > 0 ? (
                <div className="space-y-3">
                  {Object.entries(station.hours || {}).map(([day, hours]) => (
                    <div key={day} className="flex justify-between">
                      <span className="capitalize font-medium">{day}:</span>
                      <span>{hours}</span>
                    </div>
                  ))}
                </div>
              ) : (
                <p className="text-slate-500">Operating hours not specified</p>
              )}
            </div>
          </div>
        </div>

        {/* Amenities & Brand Visibility */}
        <div className="mt-5 grid grid-cols-1 lg:grid-cols-2 gap-5">
          {/* Amenities */}
          <div className="box">
            <div className="p-5 border-b border-slate-200">
              <h2 className="text-lg font-semibold">Amenities</h2>
            </div>
            <div className="p-5">
              {station.amenities.length > 0 ? (
                <div className="flex flex-wrap gap-2">
                  {station.amenities.map((amenity, index) => (
                    <span key={index} className="px-3 py-1 bg-slate-100 text-slate-700 rounded-full text-sm">
                      {amenity}
                    </span>
                  ))}
                </div>
              ) : (
                <p className="text-slate-500">No amenities listed</p>
              )}
            </div>
          </div>

          {/* Brand Visibility */}
          <div className="box">
            <div className="p-5 border-b border-slate-200">
              <h2 className="text-lg font-semibold">Brand Visibility</h2>
            </div>
            <div className="p-5">
              {station.brandVisibility.length > 0 ? (
                <div className="flex flex-wrap gap-2">
                  {station.brandVisibility.map((brand, index) => (
                    <span key={index} className="px-3 py-1 bg-primary/10 text-primary rounded-full text-sm font-medium">
                      {brand}
                    </span>
                  ))}
                </div>
              ) : (
                <p className="text-slate-500">No brand visibility configured</p>
              )}
            </div>
          </div>
        </div>

        {/* Images */}
        {station.images.length > 0 && (
          <div className="mt-5 box">
            <div className="p-5 border-b border-slate-200">
              <h2 className="text-lg font-semibold">Images</h2>
            </div>
            <div className="p-5">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                {station.images.map((image, index) => (
                  <div key={index} className="aspect-video bg-slate-100 rounded-lg overflow-hidden">
                    <img
                      src={image}
                      alt={`Station image ${index + 1}`}
                      className="w-full h-full object-cover"
                      onError={(e) => {
                        const target = e.target as HTMLImageElement;
                        target.src = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='100' height='100' viewBox='0 0 100 100'%3E%3Crect width='100' height='100' fill='%23f1f5f9'/%3E%3Ctext x='50' y='50' text-anchor='middle' dy='.3em' fill='%2394a3b8'%3EImage%3C/text%3E%3C/svg%3E";
                      }}
                    />
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}

        {/* Metadata */}
        <div className="mt-5 box">
          <div className="p-5 border-b border-slate-200">
            <h2 className="text-lg font-semibold">Station Information</h2>
          </div>
          <div className="p-5 grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
            <div className="flex justify-between">
              <span className="text-slate-600">Station ID:</span>
              <span className="font-mono">{station.id}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-slate-600">Created By:</span>
              <span>{station.createdById}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-slate-600">Created:</span>
              <span>{new Date(station.createdAt).toLocaleString()}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-slate-600">Last Updated:</span>
              <span>{new Date(station.updatedAt).toLocaleString()}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Main;