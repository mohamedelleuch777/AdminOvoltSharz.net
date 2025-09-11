import { useState } from "react";
import { useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { FormInput, FormSelect, FormTextarea, FormCheck } from "@/components/Base/Form";
import { stationsService, CreateStationRequest, CreateChargerRequest } from "@/services/stations";
import clsx from "clsx";

function Main() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [formData, setFormData] = useState<CreateStationRequest>({
    name: "",
    address: "",
    latitude: 0,
    longitude: 0,
    status: "operational",
    chargers: [],
    hours: {
      monday: "00:00-23:59",
      tuesday: "00:00-23:59",
      wednesday: "00:00-23:59",
      thursday: "00:00-23:59",
      friday: "00:00-23:59",
      saturday: "00:00-23:59",
      sunday: "00:00-23:59"
    },
    contact: {
      phone: "",
      email: "",
      socialLinks: {}
    },
    images: [],
    amenities: [],
    brandVisibility: ["ovolt", "sharz"]
  });

  const [newCharger, setNewCharger] = useState<CreateChargerRequest>({
    type: "AC",
    powerKW: 22,
    status: "available",
    connectorType: "Type2"
  });

  const handleInputChange = (field: keyof CreateStationRequest, value: any) => {
    setFormData(prev => ({
      ...prev,
      [field]: value
    }));
  };

  const handleContactChange = (field: string, value: string) => {
    setFormData(prev => ({
      ...prev,
      contact: {
        ...prev.contact,
        [field]: value
      }
    }));
  };

  const addCharger = () => {
    setFormData(prev => ({
      ...prev,
      chargers: [...prev.chargers, { ...newCharger, id: Date.now().toString() }]
    }));
    setNewCharger({
      type: "AC",
      powerKW: 22,
      status: "available",
      connectorType: "Type2"
    });
  };

  const removeCharger = (index: number) => {
    setFormData(prev => ({
      ...prev,
      chargers: prev.chargers.filter((_, i) => i !== index)
    }));
  };

  const handleBrandToggle = (brand: string) => {
    setFormData(prev => ({
      ...prev,
      brandVisibility: prev.brandVisibility?.includes(brand)
        ? prev.brandVisibility.filter(b => b !== brand)
        : [...(prev.brandVisibility || []), brand]
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      const response = await stationsService.createStation(formData);
      if (response.ok) {
        navigate("/stations");
      } else {
        alert("Failed to create station: " + response.error?.message);
      }
    } catch (error) {
      console.error("Failed to create station:", error);
      alert("Failed to create station");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="grid grid-cols-12 gap-y-10 gap-x-6">
      <div className="col-span-12">
        <div className="flex flex-col md:h-10 gap-y-3 md:items-center md:flex-row">
          <div className="text-base font-medium group-[.mode--light]:text-white">Create New Station</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-secondary"
              onClick={() => navigate("/stations")}
            >
              Cancel
            </Button>
          </div>
        </div>

        <form onSubmit={handleSubmit} className="mt-5">
          {/* Basic Information */}
          <div className="p-5 box box--stacked">
            <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
              Basic Information
            </div>
            
            <div className="grid grid-cols-12 gap-4 gap-y-3">
              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Station Name *</label>
                <FormInput
                  type="text"
                  placeholder="Enter station name"
                  value={formData.name}
                  onChange={(e) => handleInputChange("name", e.target.value)}
                  required
                />
              </div>
              
              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Status</label>
                <FormSelect
                  value={formData.status}
                  onChange={(e) => handleInputChange("status", e.target.value)}
                >
                  <option value="operational">Operational</option>
                  <option value="maintenance">Maintenance</option>
                  <option value="offline">Offline</option>
                </FormSelect>
              </div>

              <div className="col-span-12">
                <label className="inline-block mb-2">Address *</label>
                <FormTextarea
                  placeholder="Enter full address"
                  value={formData.address}
                  onChange={(e) => handleInputChange("address", e.target.value)}
                  required
                />
              </div>

              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Latitude *</label>
                <FormInput
                  type="number"
                  step="any"
                  placeholder="e.g. 40.7128"
                  value={formData.latitude}
                  onChange={(e) => handleInputChange("latitude", parseFloat(e.target.value))}
                  required
                />
              </div>

              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Longitude *</label>
                <FormInput
                  type="number"
                  step="any"
                  placeholder="e.g. -74.0060"
                  value={formData.longitude}
                  onChange={(e) => handleInputChange("longitude", parseFloat(e.target.value))}
                  required
                />
              </div>
            </div>
          </div>

          {/* Contact Information */}
          <div className="p-5 mt-5 box box--stacked">
            <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
              Contact Information
            </div>
            
            <div className="grid grid-cols-12 gap-4 gap-y-3">
              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Phone</label>
                <FormInput
                  type="tel"
                  placeholder="e.g. +1 (555) 123-4567"
                  value={formData.contact?.phone || ""}
                  onChange={(e) => handleContactChange("phone", e.target.value)}
                />
              </div>

              <div className="col-span-12 sm:col-span-6">
                <label className="inline-block mb-2">Email</label>
                <FormInput
                  type="email"
                  placeholder="e.g. station@example.com"
                  value={formData.contact?.email || ""}
                  onChange={(e) => handleContactChange("email", e.target.value)}
                />
              </div>
            </div>
          </div>

          {/* Chargers */}
          <div className="p-5 mt-5 box box--stacked">
            <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
              Chargers
            </div>

            {/* Add New Charger */}
            <div className="p-4 mb-4 border border-dashed border-slate-300 rounded-lg">
              <div className="mb-3 font-medium">Add Charger</div>
              <div className="grid grid-cols-12 gap-4 gap-y-3">
                <div className="col-span-12 sm:col-span-3">
                  <FormSelect
                    value={newCharger.type}
                    onChange={(e) => setNewCharger(prev => ({ ...prev, type: e.target.value }))}
                  >
                    <option value="AC">AC</option>
                    <option value="DC">DC</option>
                  </FormSelect>
                </div>
                <div className="col-span-12 sm:col-span-3">
                  <FormInput
                    type="number"
                    placeholder="Power (kW)"
                    value={newCharger.powerKW}
                    onChange={(e) => setNewCharger(prev => ({ ...prev, powerKW: parseInt(e.target.value) }))}
                  />
                </div>
                <div className="col-span-12 sm:col-span-3">
                  <FormSelect
                    value={newCharger.connectorType}
                    onChange={(e) => setNewCharger(prev => ({ ...prev, connectorType: e.target.value }))}
                  >
                    <option value="Type2">Type 2</option>
                    <option value="CCS">CCS</option>
                    <option value="CHAdeMO">CHAdeMO</option>
                    <option value="Tesla">Tesla</option>
                  </FormSelect>
                </div>
                <div className="col-span-12 sm:col-span-3">
                  <Button
                    type="button"
                    onClick={addCharger}
                    variant="primary"
                    className="w-full"
                  >
                    <Lucide icon="Plus" className="w-4 h-4 mr-2" />
                    Add
                  </Button>
                </div>
              </div>
            </div>

            {/* Chargers List */}
            {formData.chargers.length > 0 && (
              <div className="space-y-2">
                {formData.chargers.map((charger, index) => (
                  <div key={index} className="flex items-center justify-between p-3 bg-slate-50 rounded-lg">
                    <div className="flex items-center space-x-4">
                      <div className="flex items-center justify-center w-10 h-10 bg-primary/10 rounded-full">
                        <Lucide icon="Zap" className="w-5 h-5 text-primary" />
                      </div>
                      <div>
                        <div className="font-medium">
                          {charger.type} - {charger.powerKW}kW
                        </div>
                        <div className="text-sm text-slate-500">
                          {charger.connectorType} • {charger.status}
                        </div>
                      </div>
                    </div>
                    <Button
                      type="button"
                      onClick={() => removeCharger(index)}
                      variant="outline-danger"
                      size="sm"
                    >
                      <Lucide icon="Trash2" className="w-4 h-4" />
                    </Button>
                  </div>
                ))}
              </div>
            )}
          </div>

          {/* Brand Visibility */}
          <div className="p-5 mt-5 box box--stacked">
            <div className="pb-5 mb-5 font-medium border-b border-slate-200/60">
              Brand Visibility
            </div>
            
            <div className="space-y-2">
              <FormCheck>
                <FormCheck.Input
                  id="brand-ovolt"
                  type="checkbox"
                  checked={formData.brandVisibility?.includes("ovolt")}
                  onChange={() => handleBrandToggle("ovolt")}
                />
                <FormCheck.Label htmlFor="brand-ovolt">Ovolt</FormCheck.Label>
              </FormCheck>
              <FormCheck>
                <FormCheck.Input
                  id="brand-sharz"
                  type="checkbox"
                  checked={formData.brandVisibility?.includes("sharz")}
                  onChange={() => handleBrandToggle("sharz")}
                />
                <FormCheck.Label htmlFor="brand-sharz">Sharz</FormCheck.Label>
              </FormCheck>
            </div>
          </div>

          {/* Submit */}
          <div className="flex justify-end mt-5 space-x-3">
            <Button
              type="button"
              variant="outline-secondary"
              onClick={() => navigate("/stations")}
              disabled={loading}
            >
              Cancel
            </Button>
            <Button
              type="submit"
              variant="primary"
              disabled={loading || !formData.name || !formData.address}
              className="flex items-center"
            >
              {loading && <Lucide icon="Loader2" className="w-4 h-4 mr-2 animate-spin" />}
              Create Station
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default Main;