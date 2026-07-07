import React from 'react';

interface Component23Props {
  label?: string;
}

export const Component23: React.FC<Component23Props> = ({ label }) => {
  return (
    <div className="component-23">
      <p>{label || 'Component 23'}</p>
    </div>
  );
};

export default Component23;
