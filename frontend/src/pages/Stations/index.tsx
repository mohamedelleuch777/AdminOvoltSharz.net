import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import Table from "@/components/Base/Table";
import { FormInput, FormSelect } from "@/components/Base/Form";
import Pagination from "@/components/Base/Pagination";
import { Menu } from "@/components/Base/Headless";
import Tippy from "@/components/Base/Tippy";
import { stationsService, Station, StationSearchRequest } from "@/services/stations";
import { PaginationMeta } from "@/services/api";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [stations, setStations] = useState<Station[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchRequest, setSearchRequest] = useState<StationSearchRequest>({
    page: 1,
    perPage: 20,
    sortBy: "name",
    sortOrder: "asc"
  });
  const [totalPages, setTotalPages] = useState(1);
  const [totalStations, setTotalStations] = useState(0);

  const loadStations = async () => {
    setLoading(true);
    try {
      const response = await stationsService.getStations(searchRequest);
      if (response.ok && response.data) {
        setStations(response.data);
        if (response.meta) {
          setTotalPages(response.meta.totalPages);
          setTotalStations(response.meta.total);
        }
      }
    } catch (error) {
      console.error("Failed to load stations:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadStations();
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

  const handlePageChange = (page: number) => {
    setSearchRequest(prev => ({ ...prev, page }));
  };

  const handleDeleteStation = async (stationId: string) => {
    if (confirm("Are you sure you want to delete this station?")) {
      try {
        const response = await stationsService.deleteStation(stationId);
        if (response.ok) {
          loadStations();
        }
      } catch (error) {
        console.error("Failed to delete station:", error);
      }
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case "operational": return "text-success";
      case "maintenance": return "text-warning";
      case "offline": return "text-danger";
      default: return "text-slate-500";
    }
  };

  const getStatusIcon = (status: string): keyof typeof import("lucide-react") => {
    switch (status) {
      case "operational": return "CheckCircle";
      case "maintenance": return "AlertTriangle";
      case "offline": return "XCircle";
      default: return "Circle";
    }
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Charging Stations</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="primary"
              onClick={() => navigate("/stations/create")}
              className="flex items-center"
            >
              <Lucide icon="Plus" className="w-4 h-4 mr-2" />
              Add Station
            </Button>
          </div>
        </div>

        {/* Search and Filters */}
        <div className="flex flex-col sm:flex-row gap-4 mt-5 p-5 box box--stacked">
          <div className="flex-1">
            <FormInput
              placeholder="Search stations..."
              value={searchRequest.search || ""}
              onChange={(e) => handleSearch(e.target.value)}
              className="w-full"
            />
          </div>
          <div className="w-full sm:w-48">
            <FormSelect
              value={searchRequest.status || "all"}
              onChange={(e) => handleStatusFilter(e.target.value)}
            >
              <option value="all">All Status</option>
              <option value="operational">Operational</option>
              <option value="maintenance">Maintenance</option>
              <option value="offline">Offline</option>
            </FormSelect>
          </div>
        </div>

        {/* Stations Table */}
        <div className="mt-5 overflow-x-auto overflow-y-visible">
          <Table className="border-spacing-y-[10px] border-separate min-h-[400px]">
            <Table.Thead>
              <Table.Tr>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Station</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Location</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Status</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Chargers</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Brand</Table.Th>
                <Table.Th className="border-b-0 whitespace-nowrap group-[.mode--light]:text-white">Actions</Table.Th>
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {loading ? (
                <Table.Tr>
                  <Table.Td colSpan={6} className="text-center py-10">
                    <div className="flex items-center justify-center">
                      <Lucide icon="Loader2" className="w-6 h-6 animate-spin mr-2" />
                      <span className="group-[.mode--light]:text-white">Loading stations...</span>
                    </div>
                  </Table.Td>
                </Table.Tr>
              ) : stations.length === 0 ? (
                <Table.Tr>
                  <Table.Td colSpan={6} className="text-center py-10">
                    <div className="text-slate-500">No stations found</div>
                  </Table.Td>
                </Table.Tr>
              ) : (
                stations.map((station, index) => (
                  <Table.Tr key={station.id}>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex items-center">
                        <div className="w-10 h-10 image-fit zoom-in">
                          <div className="w-full h-full bg-gradient-to-r from-theme-1 to-theme-2 rounded-full flex items-center justify-center">
                            <Lucide icon="Zap" className="w-5 h-5 text-white" />
                          </div>
                        </div>
                        <div className="ml-4">
                          <a 
                            href="#" 
                            onClick={(e) => {
                              e.preventDefault();
                              navigate(`/stations/${station.id}`);
                            }}
                            className="font-medium whitespace-nowrap text-primary hover:underline"
                          >
                            {station.name}
                          </a>
                          <div className="text-slate-500 text-xs mt-0.5">
                            ID: {station.id.substring(0, 8)}...
                          </div>
                        </div>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="whitespace-nowrap">
                        {station.address}
                      </div>
                      <div className="text-slate-500 text-xs mt-0.5">
                        {station.latitude.toFixed(4)}, {station.longitude.toFixed(4)}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className={clsx("flex items-center", getStatusColor(station.status))}>
                        <Lucide
                          icon={getStatusIcon(station.status)}
                          className="w-3.5 h-3.5 mr-2"
                        />
                        <span className="capitalize">{station.status}</span>
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex items-center">
                        <span className="font-medium">{station.availableChargers}</span>
                        <span className="text-slate-500 mx-1">/</span>
                        <span className="text-slate-500">{station.totalChargers}</span>
                        <span className="text-slate-500 ml-1 text-xs">available</span>
                      </div>
                      <div className="text-xs text-slate-500 mt-0.5">
                        {station.chargers.map(c => c.connectorType).join(", ")}
                      </div>
                    </Table.Td>
                    <Table.Td className="box shadow-[5px_3px_5px_#00000005] first:border-l last:border-r first:rounded-l-[0.6rem] last:rounded-r-[0.6rem] border-x-0 dark:bg-darkmode-600">
                      <div className="flex gap-1">
                        {station.brandVisibility.map((brand) => (
                          <span
                            key={brand}
                            className="px-2 py-1 text-xs rounded-full bg-primary/10 text-primary"
                          >
                            {brand}
                          </span>
                        ))}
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
                              stations.length <= 2 && index === stations.length - 1 
                                ? "top-end" 
                                : index >= stations.length - 2 
                                ? "top-end" 
                                : "bottom-end"
                            }
                          >
                            <Menu.Item 
                              onClick={() => navigate(`/stations/${station.id}`)}
                            >
                              <Lucide icon="Eye" className="w-4 h-4 mr-2" />
                              View Details
                            </Menu.Item>
                            <Menu.Item 
                              onClick={() => navigate(`/stations/${station.id}/edit`)}
                            >
                              <Lucide icon="Edit2" className="w-4 h-4 mr-2" />
                              Edit Station
                            </Menu.Item>
                            <Menu.Item
                              onClick={() => navigate(`/stations/${station.id}/config`)}
                            >
                              <Lucide icon="Settings" className="w-4 h-4 mr-2" />
                              Configure
                            </Menu.Item>
                            <Menu.Item
                              onClick={() => handleDeleteStation(station.id)}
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
            <div className="text-slate-500 text-sm">
              Showing {((searchRequest.page || 1) - 1) * (searchRequest.perPage || 20) + 1} to{" "}
              {Math.min((searchRequest.page || 1) * (searchRequest.perPage || 20), totalStations)} of{" "}
              {totalStations} stations
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Main;