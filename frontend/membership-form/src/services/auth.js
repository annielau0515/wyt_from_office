// src/services/auth.js
import axiosClient from '../router/axios';

export const authService = {
  async checkAuth() {
    try {
      // Use the status endpoint first (doesn't require auth)
      const statusResponse = await axiosClient.get('/Auth/status');
      
      if (statusResponse.data.Authenticated) {
        return true;
      }
      
      // If not authenticated, try the check endpoint (will trigger auth dialog)
      const checkResponse = await axiosClient.get('/Auth/check');
      return checkResponse.status === 200;
    } catch (error) {
      if (error.response?.status === 401) {
        console.log('Authentication required (expected)');
        return false;
      }
      console.error('Auth check error:', error);
      return false;
    }
  },

  async getUserInfo() {
    try {
      const response = await axiosClient.get('/Auth/userinfo');
      return response.data;
    } catch (error) {
      console.error('Failed to get user info:', error);
      return null;
    }
  }
};