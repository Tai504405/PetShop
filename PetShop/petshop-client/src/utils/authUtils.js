// Utility functions for working with auth token (JWT) in localStorage

export const getAuthToken = () => {
  if (typeof window === 'undefined') return null;
  try {
    return localStorage.getItem('jwtToken');
  } catch {
    return null;
  }
};

export default {
  getAuthToken,
};


