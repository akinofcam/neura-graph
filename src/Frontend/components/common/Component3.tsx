import React from 'react';

interface Component3Props {
  label?: string;
}

export const Component3: React.FC<Component3Props> = ({ label }) => {
  return (
    <div className="component-3">
      <p>{label || 'Component 3'}</p>
    </div>
  );
};

export default Component3;
