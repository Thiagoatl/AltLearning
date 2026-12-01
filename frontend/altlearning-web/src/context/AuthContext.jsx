import { createContext, useContext, useEffect, useState } from 'react';
import api from '../services/api';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [activeSubscription, setActiveSubscription] = useState(null);
  const [loading, setLoading] = useState(true);

  const refreshMe = async () => {
    const token = localStorage.getItem('altlearning_token');
    if (!token) {
      setUser(null);
      setActiveSubscription(null);
      setLoading(false);
      return;
    }

    try {
      const { data } = await api.get('/auth/me');
      setUser(data.user);
      setActiveSubscription(data.activeSubscription);
    } catch {
      localStorage.removeItem('altlearning_token');
      setUser(null);
      setActiveSubscription(null);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    refreshMe();
  }, []);

  const login = async (email, password) => {
    const { data } = await api.post('/auth/login', { email, password });
    localStorage.setItem('altlearning_token', data.token);
    setUser(data.user);
    await refreshMe();
    return data.user;
  };

  const register = async (formData) => {
    const { data } = await api.post('/auth/register', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
    localStorage.setItem('altlearning_token', data.token);
    setUser(data.user);
    await refreshMe();
    return data.user;
  };

  const logout = () => {
    localStorage.removeItem('altlearning_token');
    setUser(null);
    setActiveSubscription(null);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        activeSubscription,
        loading,
        login,
        register,
        logout,
        refreshMe,
        setUser,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
