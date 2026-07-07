import React from 'react';

interface Component1Props {
  label?: string;
}

export const Component1: React.FC<Component1Props> = ({ label }) => {
  return (
    <div className="component-1">
      <p>{label || 'Component 1'}</p>
    </div>
  );
};

export default Component1;
