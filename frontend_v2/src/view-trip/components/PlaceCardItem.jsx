import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import api from "@/service/api";

function PlaceCardItem({ place }) {
  const [photoURL, setPhotoURL] = useState();

  useEffect(() => {
    if (place) {
      GetPlacePhoto();
    }
  }, [place]);

  const GetPlacePhoto = async () => {
    try {
      const response = await api.post("/places/photo", {
        textQuery: place?.placeName || place?.PlaceName || place?.place_name || place?.name || ""
      });
      if(response.data && response.data.photoUrl) {
        setPhotoURL(response.data.photoUrl);
      }
    } catch (error) {
      console.error("Failed to load image for place", error);
    }
  };

  return (
    <Link
      to={`https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(
        place?.placeName || place?.PlaceName || place?.place_name || place?.name || ""
      )}`}
      target="_blank"
    >
      <div className="border rounded-xl p-5 mt-2 flex flex-col gap-5 hover:scale-105 cursor-pointer transition-all hover:shadow-md font-ubuntu">
        <img
          src={photoURL ? photoURL : "/placeholder.jpg"}
          className="w-full h-[130px] rounded-xl object-cover"
        />
        <div className="flex-1">
          <h2 className="font-bold text-lg break-words">
            {place?.placeName || place?.PlaceName || place?.place_name || place?.name}
          </h2>
          <p className="text-sm text-gray-500 break-words overflow-hidden text-ellipsis">
            {place?.placeDetails || place?.PlaceDetails || place?.["Place Details"] || place?.place_details || place?.details || place?.description}
          </p>
          <div className="mt-2 flex flex-col gap-1">
            <p>🎫 {place?.ticketPricing || place?.TicketPricing || place?.["ticket Pricing"] || place?.ticket_pricing || place?.pricing || place?.price}</p>
            <p className="text-sm text-gray-600">⏱️ {place?.timeTravel || place?.["time travel"] || place?.time_travel || place?.travel_time_from_previous || place?.travelTime}</p>
          </div>
        </div>
      </div>
    </Link>
  );
}

export default PlaceCardItem;
