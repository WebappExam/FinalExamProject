import { createContext, useContext } from 'react';

// Deler autentiseringsinformasjon mellom komponentene.
export const AuthContext = createContext(null);

// Provides access to authentication state and functions.
export function useAuth() {
  const context = useContext(AuthContext);

  if (context === null) {
    throw new Error('useAuth must be used inside AuthProvider');
  }

  return context;
}
