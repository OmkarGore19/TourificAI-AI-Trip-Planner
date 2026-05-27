import axios from 'axios';

// Configure Axios to always send cookies (for JWT HttpOnly authentication)
const api = axios.create({
  baseURL: 'http://localhost:5264/api', // Matches ASP.NET Core backend port
  withCredentials: true, // This is CRITICAL for sending the HttpOnly cookie cross-origin
  headers: {
    'Content-Type': 'application/json',
  }
});

// Optionally, you can add response interceptors to handle 401s or 429s globally
api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 429) {
      console.error('Rate limit exceeded');
    }
    return Promise.reject(error);
  }
);

export default api;
