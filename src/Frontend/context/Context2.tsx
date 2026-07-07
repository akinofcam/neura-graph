import React, { createContext } from 'react';

export const Context2 = createContext<any>(null);

export const Context2Provider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const value = { /* context value */ };
  return (
    <Context2.Provider value={value}>
      {children}
    </Context2.Provider>
  );
};
