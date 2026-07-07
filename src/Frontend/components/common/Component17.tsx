import React from 'react';

interface Component17Props {
  label?: string;
}

export const Component17: React.FC<Component17Props> = ({ label }) => {
  return (
    <div className="component-17">
      <p>{label || 'Component 17'}</p>
    </div>
  );
};

export default Component17;
