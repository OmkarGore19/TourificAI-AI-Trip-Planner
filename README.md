# TourificAI - AI Trip Planner 🌍✨
TourificAI is a full-stack, AI-powered travel planning application. Users can simply input their desired destination, travel dates, and budget, and the application leverages **Google Gemini AI** to generate highly personalized, multi-day itineraries complete with hotel recommendations, daily activities, and integrated imagery from the Google Places API.
## 🚀 Tech Stack (Modernized Architecture)
This project was recently migrated from a standard React+Firebase architecture to a highly robust **.NET full-stack** ecosystem:
### Frontend (`/frontend_v2`)
* **Framework:** React.js (built with Vite)
* **Styling:** Tailwind CSS & ShadCN UI
* **Routing:** React Router DOM
* **External APIs:** Google Places API Autocomplete
### Backend (`/backend/TravelPlanner.API`)
* **Framework:** ASP.NET Core (.NET 8/9) Web API
* **Database ORM:** Entity Framework Core (EF Core)
* **Database:** Microsoft SQL Server
* **Authentication:** Custom JWT (JSON Web Tokens) with HttpOnly Cookies (Replaced Firebase)
* **AI Integration:** Google Gemini AI REST API integration
## ✨ Key Features
- **AI-Powered Trip Generation**: Describe your travel preferences and let Gemini AI instantly build a structured, day-by-day itinerary.
- **Secure Authentication**: Robust custom JWT authentication system ensuring users can securely sign up, log in, and manage their trips.
- **Visual Richness**: Dynamic rendering of hotel and location photos fetched seamlessly from the Google Places API.
- **Persistent Storage**: All user accounts and generated trips are safely stored in a local SQL Server database.
- **Highly Responsive UI**: Beautiful, accessible, and perfectly aligned UI components across all screen sizes.
