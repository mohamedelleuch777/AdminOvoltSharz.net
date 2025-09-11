import { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import Button from "@/components/Base/Button";
import Lucide from "@/components/Base/Lucide";
import { FormInput, FormSelect, FormTextarea } from "@/components/Base/Form";
import { stationsService, Station, UpdateStationRequest } from "@/services/stations";
import clsx from "clsx";

interface ChargerForm {
  id?: string;
  type: string;
  powerKW: number;
  status: string;
  connectorType: string;
  lastMaintenance?: string;
}

interface ContactForm {
  phone: string;
  email: string;
  socialLinks: Record<string, string>;
}

interface StationForm {
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  status: string;
  chargers: ChargerForm[];
  hours: Record<string, string>;
  contact: ContactForm;
  images: string[];
  amenities: string[];
  brandVisibility: string[];
}

const daysOfWeek = [
  'monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday', 'sunday'
];

const chargerTypes = [
  'AC L1', 'AC L2', 'DC Fast', 'Tesla SC', 'CCS', 'CHAdeMO'
];

const connectorTypes = [
  'Type 1 (J1772)', 'Type 2 (Mennekes)', 'CCS Type 1', 'CCS Type 2', 'CHAdeMO', 'Tesla', 'GB/T'
];

const amenityOptions = [
  'Parking', 'Restrooms', 'Food/Dining', 'Shopping', 'WiFi', 'Shelter', 'Lighting', 'Security'
];

const brandOptions = [
  'ovolt', 'sharz', 'public'
];

function Main() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [originalStation, setOriginalStation] = useState<Station | null>(null);
  const [form, setForm] = useState<StationForm>({
    name: '',
    address: '',
    latitude: 0,
    longitude: 0,
    status: 'operational',
    chargers: [],
    hours: {},
    contact: {
      phone: '',
      email: '',
      socialLinks: {}
    },
    images: [],
    amenities: [],
    brandVisibility: []
  });

  // Load station data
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
          const station = response.data;
          setOriginalStation(station);
          setForm({
            name: station.name,
            address: station.address,
            latitude: station.latitude,
            longitude: station.longitude,
            status: station.status,
            chargers: station.chargers.map(c => ({
              id: c.id,
              type: c.type,
              powerKW: c.powerKW,
              status: c.status,
              connectorType: c.connectorType,
              lastMaintenance: c.lastMaintenance
            })),
            hours: station.hours || {},
            contact: {
              phone: station.contact.phone || '',
              email: station.contact.email || '',
              socialLinks: station.contact.socialLinks || {}
            },
            images: station.images || [],
            amenities: station.amenities || [],
            brandVisibility: station.brandVisibility || []
          });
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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;

    setSaving(true);
    setError(null);

    try {
      const updateRequest: UpdateStationRequest = {
        name: form.name,
        address: form.address,
        latitude: form.latitude,
        longitude: form.longitude,
        status: form.status,
        chargers: form.chargers.map(c => ({
          type: c.type,
          powerKW: c.powerKW,
          status: c.status,
          connectorType: c.connectorType,
          lastMaintenance: c.lastMaintenance
        })),
        hours: form.hours,
        contact: {
          phone: form.contact.phone,
          email: form.contact.email,
          socialLinks: form.contact.socialLinks
        },
        images: form.images,
        amenities: form.amenities,
        brandVisibility: form.brandVisibility
      };

      const response = await stationsService.updateStation(id, updateRequest);
      if (response.ok) {
        navigate(`/stations/${id}`);
      } else {
        setError(response.error?.message || "Failed to update station");
      }
    } catch (err) {
      setError("An error occurred while updating the station");
    } finally {
      setSaving(false);
    }
  };

  const addCharger = () => {
    setForm(prev => ({
      ...prev,
      chargers: [...prev.chargers, {
        type: 'AC L2',
        powerKW: 7,
        status: 'available',
        connectorType: 'Type 2 (Mennekes)'
      }]
    }));
  };

  const removeCharger = (index: number) => {
    setForm(prev => ({
      ...prev,
      chargers: prev.chargers.filter((_, i) => i !== index)
    }));
  };

  const updateCharger = (index: number, field: keyof ChargerForm, value: any) => {
    setForm(prev => ({
      ...prev,
      chargers: prev.chargers.map((charger, i) => 
        i === index ? { ...charger, [field]: value } : charger
      )
    }));
  };

  const toggleAmenity = (amenity: string) => {
    setForm(prev => ({
      ...prev,
      amenities: prev.amenities.includes(amenity)
        ? prev.amenities.filter(a => a !== amenity)
        : [...prev.amenities, amenity]
    }));
  };

  const toggleBrand = (brand: string) => {
    setForm(prev => ({
      ...prev,
      brandVisibility: prev.brandVisibility.includes(brand)
        ? prev.brandVisibility.filter(b => b !== brand)
        : [...prev.brandVisibility, brand]
    }));
  };

  if (loading) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex items-center justify-center py-20">
            <Lucide icon="Loader2" className="w-8 h-8 animate-spin mr-3" />
            <span className="text-lg group-[.mode--light]:text-white">Loading station...</span>
          </div>
        </div>
      </div>
    );
  }

  if (error && !originalStation) {
    return (
      <div className="grid grid-cols-12 gap-y-10 gap-x-6">
        <div className="col-span-12">
          <div className="flex flex-col items-center justify-center py-20">
            <Lucide icon="AlertCircle" className="w-16 h-16 text-danger mb-4" />
            <h2 className="text-xl font-semibold mb-2">Station Not Found</h2>
            <p className="text-slate-600 mb-6">{error}</p>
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
          <div className="text-base font-medium group-[.mode--light]:text-white">Edit Station</div>
          <div className="flex flex-col sm:flex-row gap-x-3 gap-y-2 md:ml-auto">
            <Button
              variant="outline-secondary"
              onClick={() => navigate(`/stations/${id}`)}
              className="flex items-center"
            >
              <Lucide icon="X" className="w-4 h-4 mr-2" />
              Cancel
            </Button>
            <Button
              variant="primary"
              onClick={handleSubmit}
              disabled={saving}
              className="flex items-center"
            >
              {saving ? (
                <Lucide icon="Loader2" className="w-4 h-4 mr-2 animate-spin" />
              ) : (
                <Lucide icon="Save" className="w-4 h-4 mr-2" />
              )}
              {saving ? 'Saving...' : 'Save Changes'}
            </Button>
          </div>
        </div>

        {error && (
          <div className="mt-5 p-4 bg-danger/10 border border-danger/20 rounded-lg">
            <div className="flex items-center">
              <Lucide icon="AlertCircle" className="w-5 h-5 text-danger mr-2" />
              <span className="text-danger font-medium">Error</span>
            </div>
            <p className="text-danger mt-1">{error}</p>
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-5 mt-5">
          {/* Basic Information */}
          <div className="box p-5">
            <div className="pb-5 mb-5 font-medium text-base border-b border-slate-200/60">
              Basic Information
            </div>
            
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-5">
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Station Name *</label>
                <FormInput
                  type="text"
                  value={form.name}
                  onChange={(e) => setForm(prev => ({ ...prev, name: e.target.value }))}
                  placeholder="Enter station name"
                  required
                />
              </div>
              
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Status</label>
                <FormSelect
                  value={form.status}
                  onChange={(e) => setForm(prev => ({ ...prev, status: e.target.value }))}
                >
                  <option value="operational">Operational</option>
                  <option value="maintenance">Maintenance</option>
                  <option value="offline">Offline</option>
                </FormSelect>
              </div>
            </div>

            <div className="mt-5">
              <label className="inline-block mb-2 text-sm font-medium">Address *</label>
              <FormTextarea
                value={form.address}
                onChange={(e) => setForm(prev => ({ ...prev, address: e.target.value }))}
                placeholder="Enter full address"
                rows={2}
                required
              />
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-2 gap-5 mt-5">
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Latitude *</label>
                <FormInput
                  type="number"
                  step="any"
                  value={form.latitude}
                  onChange={(e) => setForm(prev => ({ ...prev, latitude: parseFloat(e.target.value) || 0 }))}
                  placeholder="0.000000"
                  required
                />
              </div>
              
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Longitude *</label>
                <FormInput
                  type="number"
                  step="any"
                  value={form.longitude}
                  onChange={(e) => setForm(prev => ({ ...prev, longitude: parseFloat(e.target.value) || 0 }))}
                  placeholder="0.000000"
                  required
                />
              </div>
            </div>
          </div>

          {/* Chargers */}
          <div className="box p-5">
            <div className="flex items-center justify-between pb-5 mb-5 border-b border-slate-200/60">
              <div className="font-medium text-base">Chargers</div>
              <Button
                type="button"
                variant="outline-primary"
                size="sm"
                onClick={addCharger}
                className="flex items-center"
              >
                <Lucide icon="Plus" className="w-4 h-4 mr-2" />
                Add Charger
              </Button>
            </div>

            <div className="space-y-4">
              {form.chargers.map((charger, index) => (
                <div key={index} className="p-4 border border-slate-200 rounded-lg">
                  <div className="flex items-center justify-between mb-4">
                    <h4 className="font-medium">Charger {index + 1}</h4>
                    <Button
                      type="button"
                      variant="outline-danger"
                      size="sm"
                      onClick={() => removeCharger(index)}
                    >
                      <Lucide icon="Trash2" className="w-4 h-4" />
                    </Button>
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                    <div>
                      <label className="inline-block mb-2 text-sm">Type</label>
                      <FormSelect
                        value={charger.type}
                        onChange={(e) => updateCharger(index, 'type', e.target.value)}
                      >
                        {chargerTypes.map(type => (
                          <option key={type} value={type}>{type}</option>
                        ))}
                      </FormSelect>
                    </div>

                    <div>
                      <label className="inline-block mb-2 text-sm">Power (kW)</label>
                      <FormInput
                        type="number"
                        step="0.1"
                        value={charger.powerKW}
                        onChange={(e) => updateCharger(index, 'powerKW', parseFloat(e.target.value) || 0)}
                      />
                    </div>

                    <div>
                      <label className="inline-block mb-2 text-sm">Status</label>
                      <FormSelect
                        value={charger.status}
                        onChange={(e) => updateCharger(index, 'status', e.target.value)}
                      >
                        <option value="available">Available</option>
                        <option value="occupied">Occupied</option>
                        <option value="offline">Offline</option>
                        <option value="maintenance">Maintenance</option>
                      </FormSelect>
                    </div>

                    <div>
                      <label className="inline-block mb-2 text-sm">Connector</label>
                      <FormSelect
                        value={charger.connectorType}
                        onChange={(e) => updateCharger(index, 'connectorType', e.target.value)}
                      >
                        {connectorTypes.map(type => (
                          <option key={type} value={type}>{type}</option>
                        ))}
                      </FormSelect>
                    </div>
                  </div>
                </div>
              ))}

              {form.chargers.length === 0 && (
                <div className="text-center py-8 text-slate-500">
                  No chargers added yet. Click "Add Charger" to add one.
                </div>
              )}
            </div>
          </div>

          {/* Contact Information */}
          <div className="box p-5">
            <div className="pb-5 mb-5 font-medium text-base border-b border-slate-200/60">
              Contact Information
            </div>
            
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-5">
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Phone</label>
                <FormInput
                  type="tel"
                  value={form.contact.phone}
                  onChange={(e) => setForm(prev => ({ 
                    ...prev, 
                    contact: { ...prev.contact, phone: e.target.value }
                  }))}
                  placeholder="Enter phone number"
                />
              </div>
              
              <div>
                <label className="inline-block mb-2 text-sm font-medium">Email</label>
                <FormInput
                  type="email"
                  value={form.contact.email}
                  onChange={(e) => setForm(prev => ({ 
                    ...prev, 
                    contact: { ...prev.contact, email: e.target.value }
                  }))}
                  placeholder="Enter email address"
                />
              </div>
            </div>
          </div>

          {/* Operating Hours */}
          <div className="box p-5">
            <div className="pb-5 mb-5 font-medium text-base border-b border-slate-200/60">
              Operating Hours
            </div>
            
            <div className="space-y-3">
              {daysOfWeek.map(day => (
                <div key={day} className="flex items-center gap-4">
                  <div className="w-24 capitalize font-medium text-sm">{day}:</div>
                  <FormInput
                    type="text"
                    value={form.hours[day] || ''}
                    onChange={(e) => setForm(prev => ({ 
                      ...prev, 
                      hours: { ...prev.hours, [day]: e.target.value }
                    }))}
                    placeholder="e.g., 08:00 - 20:00 or 24/7 or Closed"
                    className="flex-1"
                  />
                </div>
              ))}
            </div>
          </div>

          {/* Amenities & Brand Visibility */}
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-5">
            {/* Amenities */}
            <div className="box p-5">
              <div className="pb-5 mb-5 font-medium text-base border-b border-slate-200/60">
                Amenities
              </div>
              
              <div className="space-y-2">
                {amenityOptions.map(amenity => (
                  <label key={amenity} className="flex items-center">
                    <input
                      type="checkbox"
                      checked={form.amenities.includes(amenity)}
                      onChange={() => toggleAmenity(amenity)}
                      className="mr-3"
                    />
                    <span className="text-sm">{amenity}</span>
                  </label>
                ))}
              </div>
            </div>

            {/* Brand Visibility */}
            <div className="box p-5">
              <div className="pb-5 mb-5 font-medium text-base border-b border-slate-200/60">
                Brand Visibility
              </div>
              
              <div className="space-y-2">
                {brandOptions.map(brand => (
                  <label key={brand} className="flex items-center">
                    <input
                      type="checkbox"
                      checked={form.brandVisibility.includes(brand)}
                      onChange={() => toggleBrand(brand)}
                      className="mr-3"
                    />
                    <span className="text-sm capitalize">{brand}</span>
                  </label>
                ))}
              </div>
            </div>
          </div>

          {/* Form Actions */}
          <div className="flex flex-col sm:flex-row gap-3 justify-end">
            <Button
              type="button"
              variant="outline-secondary"
              onClick={() => navigate(`/stations/${id}`)}
              disabled={saving}
            >
              Cancel
            </Button>
            <Button
              type="submit"
              variant="primary"
              disabled={saving}
              className="flex items-center"
            >
              {saving ? (
                <Lucide icon="Loader2" className="w-4 h-4 mr-2 animate-spin" />
              ) : (
                <Lucide icon="Save" className="w-4 h-4 mr-2" />
              )}
              {saving ? 'Saving Changes...' : 'Save Changes'}
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default Main;