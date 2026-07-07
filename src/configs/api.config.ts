// API Configuration
export const apiConfig = {
  baseUrl: process.env.API_BASE_URL || 'http://localhost:5000',
  timeout: 30000,
  retryAttempts: 3,
  retryDelay: 1000,
};

export default apiConfig;
