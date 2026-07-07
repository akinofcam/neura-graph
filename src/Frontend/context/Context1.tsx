import React, { createContext } from 'react';

export const Context1 = createContext<any>(null);

export const Context1Provider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const value = { /* context value */ };
  return (
    <Context1.Provider value={value}>
      {children}
    </Context1.Provider>
  );
};
