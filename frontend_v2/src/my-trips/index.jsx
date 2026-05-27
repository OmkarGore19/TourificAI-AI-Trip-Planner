import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import UserTripCardItem from "./components/UserTripCardItem";
import api from "@/service/api";
import { toast } from "sonner";

function MyTrips() {
  const navigate = useNavigate();
  const [usertrips, setUserTrips] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    getUserTrips();
  }, []);

  const getUserTrips = async () => {
    try {
      const response = await api.get("/trips");
      setUserTrips(response.data);
    } catch (error) {
      if (error.response?.status === 401 || error.response?.status === 403) {
        navigate("/");
      } else {
        console.error("Error fetching trips: ", error);
        toast("Failed to load your trips.");
      }
    } finally {
      setLoading(false);
    }
  };

  const deleteTrip = async (tripId) => {
    try {
      await api.delete(`/trips/${tripId}`);
      setUserTrips((prevTrips) =>
        prevTrips.filter((trip) => trip.id !== tripId)
      );
      toast("Trip deleted successfully");
    } catch (error) {
      console.error("Error deleting trip: ", error);
      toast("Failed to delete trip");
    }
  };

  return (
    <div className="px-5 sm:px-10 md:px-32 lg:px-56 xl:px-72 mt-10 font-ubuntu">
      <h2 className="font-bold text-3xl">My Trips</h2>
      <div className="grid grid-cols-2 md:grid-cols-3 gap-5 mt-10">
        {loading ? (
          [1, 2, 3, 4, 5, 6].map((item, index) => (
            <div
              key={index}
              className="h-[300px] w-full bg-slate-200 animate-pulse rounded-xl"
            ></div>
          ))
        ) : usertrips.length > 0 ? (
          usertrips.map((trip, index) => (
            <UserTripCardItem
              key={trip.id}
              index={index}
              trip={trip}
              onDelete={deleteTrip}
            />
          ))
        ) : (
          <div className="flex flex-col justify-center items-center gap-5 col-span-2 md:col-span-3">
            <img
              src="/notraveldatafound.svg"
              alt="No trips found"
              className="w-full max-w-xs md:max-w-md lg:max-w-lg"
            />
            <h2 className="text-bold text-2xl">No Trips Generated Yet!!</h2>
          </div>
        )}
      </div>
    </div>
  );
}

export default MyTrips;
