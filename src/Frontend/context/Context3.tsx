import React, { createContext } from 'react';

export const Context3 = createContext<any>(null);

export const Context3Provider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const value = { /* context value */ };
  return (
    <Context3.Provider value={value}>
      {children}
    </Context3.Provider>
  );
};
