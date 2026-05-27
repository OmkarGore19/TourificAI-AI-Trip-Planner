import React from "react";
import PlaceCardItem from "./PlaceCardItem";

function ItineraryDays({ trip }) {
  return (
    <div className="font-ubuntu">
      <h2 className="text-xl font-bold mt-5">Places to Visit</h2>
      <div>
        {trip?.tripData?.itinerary ? (Array.isArray(trip.tripData.itinerary) ? trip.tripData.itinerary : Object.values(trip.tripData.itinerary)).map((item, index) => {
          const places = item?.Plan || item?.plan || item?.places || item?.Places || item?.activities || item?.schedule || item?.daily_plan || item?.day_plan || [];
          return (
          <div key={index} className="mt-2">
            <h2 className="font-medium text-xl">Day {item.Day || item.day || index + 1}</h2>
            <div className="grid md:grid-cols-2 gap-5">
              {Array.isArray(places) && places.map((place, index) => (
                <div className="my-1" key={index}>
                  <h2 className="font-medium text-sm text-[#ed4069]">
                    {place?.bestTimeToVisit || place?.["best time to visit"] || place?.best_time_to_visit || place?.time || ""}
                  </h2>
                  <PlaceCardItem place={place} />
                </div>
              ))}
            </div>
          </div>
        )}) : null}
      </div>
    </div>
  );
}

export default ItineraryDays;
