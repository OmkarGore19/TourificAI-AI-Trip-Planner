import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import api from "@/service/api";

function HotelCardItem({hotel,index}) {
  const [photoURL, setPhotoURL] = useState();  

  useEffect(() => {
      if(hotel) {
        GetPlacePhoto();
      }
  }, [hotel]);

  const GetPlacePhoto = async () => {
    try {
      const response = await api.post("/places/photo", {
        textQuery: hotel?.HotelName || hotel?.hotelName || hotel?.hotel_name || hotel?.name || ""
      });
      if(response.data && response.data.photoUrl) {
        setPhotoURL(response.data.photoUrl);
      }
    } catch (error) {
      console.error("Failed to load image for hotel", error);
    }
  };

  return (
    <div>
      <Link
        to={`https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(
          hotel?.HotelName || hotel?.hotelName || hotel?.hotel_name || hotel?.name || ""
        )}+${encodeURIComponent(hotel?.Address || hotel?.address || hotel?.["Hotel address"] || hotel?.["hotel address"] || hotel?.hotel_address || "")}`}
        target="_blank"
        key={index}
      >
        <div className="hover:scale-110 transition-all cursor-pointer border hover:shadow-xl rounded-xl p-3 font-ubuntu">
          <img src={photoURL ? photoURL : '/placeholder.jpg'} className="rounded-xl h-[180px] w-full object-cover" />
          <div className="my-2">
            <h2 className="font-medium">{hotel?.HotelName || hotel?.hotelName || hotel?.hotel_name || hotel?.name}</h2>
            <h2 className="text-xs text-gray-600 my-1">
              📍 {hotel?.Address || hotel?.address || hotel?.["Hotel address"] || hotel?.["hotel address"] || hotel?.hotel_address}
            </h2>
            <h2 className="text-sm text-gray-600">🪙 {hotel?.Price || hotel?.price}</h2>
            <h2 className="text-sm text-gray-600">⭐ {hotel?.Rating || hotel?.rating}</h2>
          </div>
        </div>
      </Link>
    </div>
  );
}

export default HotelCardItem;
