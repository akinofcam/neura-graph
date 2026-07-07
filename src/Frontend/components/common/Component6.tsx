import React from 'react';

interface Component6Props {
  label?: string;
}

export const Component6: React.FC<Component6Props> = ({ label }) => {
  return (
    <div className="component-6">
      <p>{label || 'Component 6'}</p>
    </div>
  );
};

export default Component6;
