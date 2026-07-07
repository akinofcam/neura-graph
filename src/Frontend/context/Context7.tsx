import React, { createContext } from 'react';

export const Context7 = createContext<any>(null);

export const Context7Provider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const value = { /* context value */ };
  return (
    <Context7.Provider value={value}>
      {children}
    </Context7.Provider>
  );
};
