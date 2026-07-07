import React from 'react';

interface Component12Props {
  label?: string;
}

export const Component12: React.FC<Component12Props> = ({ label }) => {
  return (
    <div className="component-12">
      <p>{label || 'Component 12'}</p>
    </div>
  );
};

export default Component12;
