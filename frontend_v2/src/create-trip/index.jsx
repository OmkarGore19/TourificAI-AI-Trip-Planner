import React, { useState, useEffect } from "react";
import GooglePlacesAutocomplete from "react-google-places-autocomplete";
import { Input } from "@/components/ui/input";
import { SelectBudgetOptions, SelectTravelerList } from "@/constants/options";
import { Button } from "@/components/ui/button";
import { toast } from "sonner";
import { AiOutlineLoading } from "react-icons/ai";
import { useNavigate } from "react-router-dom";
import api from "@/service/api";

function CreateTrip() {
  const [place, setPlace] = useState("");
  const [formData, setFormData] = useState({ noOfDays: "0" });
  const [loading, setLoading] = useState(false);
  const [user, setUser] = useState(null);
  const navigate = useNavigate();

  useEffect(() => {
    // Check if user is authenticated via HttpOnly cookie
    api.get("/auth/me")
      .then(response => setUser(response.data))
      .catch(() => setUser(null));
  }, []);

  const handleInputChange = (key, value) => {
    setFormData((prev) => ({
      ...prev,
      [key]: value,
    }));
  };

  const onGenerateTrip = async () => {
    if (!user) {
      toast("Please sign in to generate a trip.");
      return;
    }

    if (
      formData.noOfDays > 10 ||
      formData.noOfDays === "" ||
      formData.noOfDays === "0" ||
      !formData.budget ||
      !formData.traveler ||
      !formData.location
    ) {
      toast("Please fill all the details correctly!");
      return;
    }

    setLoading(true);

    try {
      const requestPayload = {
        location: formData.location.label,
        noOfDays: parseInt(formData.noOfDays, 10),
        budget: formData.budget,
        traveler: formData.traveler
      };

      // Call our ASP.NET Backend to handle Gemini AI and DB saving
      const response = await api.post("/trips/generate", requestPayload);
      
      const { docId } = response.data;
      navigate(`/view-trip/${docId}`);
      toast("Trip generated successfully!");
    } catch (error) {
      console.error("Error generating trip:", error);
      if (error.response?.status === 429) {
        toast("Rate limit exceeded! Please wait a moment before generating another trip.");
      } else {
        toast(error.response?.data?.message || "Failed to generate trip. Please try again.");
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="px-5 sm:px-10 md:px-32 lg:px-56 xl:px-72 mt-10 font-ubuntu">
      <h2 className="font-bold text-3xl text-default">
        Tell us your travel preferences..✈️🏝️
      </h2>
      <p className="mt-3 text-gray-600 text-xl">
        Just provide some basic information and our trip planner will generate a
        customized itinerary based on your preferences.
      </p>
  
      <div className="mt-10 flex flex-col gap-10">
        <div>
          <h2 className="text-xl my-3 font-medium">What is your destination of choice?</h2>
          <GooglePlacesAutocomplete
            apiKey={import.meta.env.VITE_GOOGLE_PLACE_API_KEY}
            selectProps={{
              value: place,
              onChange: (v) => {
                setPlace(v);
                handleInputChange("location", v);
              },
              placeholder: "Select a destination...",
              isClearable: true,
            }}
          />
        </div>
      </div>
  
      <div>
        <h2 className="text-xl my-3 font-medium">How many days are you planning your trip?</h2>
        <Input
          type="number"
          min="1"
          max="30"
          onChange={(e) => handleInputChange("noOfDays", e.target.value)}
        />
      </div>
  
      <div>
        <h2 className="text-xl my-3 font-medium">What is your budget?</h2>
        <p className="text-gray-600 text-l">
          The budget is exclusively allocated for activities and dining purposes.
        </p>
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-5 mt-5 p-2">
          {SelectBudgetOptions.map((item, index) => (
            <div
              key={index}
              className={`p-4 border rounded-lg hover:shadow-lg cursor-pointer ${
                formData.budget === item.title &&
                "shadow-xl border-black border-2"
              }`}
              onClick={() => handleInputChange("budget", item.title)}
            >
              <h2 className="text-4xl">{item.icon}</h2>
              <h2 className="font-bold text-lg break-words">{item.title}</h2>
              <h2 className="text-sm text-gray-600 break-words overflow-hidden text-ellipsis">
                {item.desc}
              </h2>
            </div>
          ))}
        </div>
      </div>
  
      <div>
        <h2 className="text-xl my-3 font-medium">Who are you planning to travel with?</h2>
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-5 mt-5 p-2">
          {SelectTravelerList.map((item, index) => (
            <div
              key={index}
              className={`p-4 border rounded-lg hover:shadow-lg cursor-pointer ${
                formData.traveler === item.people &&
                "shadow-xl border-black border-2"
              }`}
              onClick={() => handleInputChange("traveler", item.people)}
            >
              <h2 className="text-4xl">{item.icon}</h2>
              <h2 className="font-bold text-lg break-words">{item.title}</h2>
              <h2 className="text-sm text-gray-600 break-words overflow-hidden text-ellipsis">
                {item.desc}
              </h2>
            </div>
          ))}
        </div>
      </div>
  
      <div className="flex justify-end my-10">
        <Button disabled={loading || !user} onClick={onGenerateTrip}>
          {loading ? (
            <AiOutlineLoading className="h-7 w-7 animate-spin" />
          ) : (
            "Generate Trip"
          )}
        </Button>
      </div>
    </div>
  );
}  

export default CreateTrip;
