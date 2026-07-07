import React from 'react';

interface Component10Props {
  label?: string;
}

export const Component10: React.FC<Component10Props> = ({ label }) => {
  return (
    <div className="component-10">
      <p>{label || 'Component 10'}</p>
    </div>
  );
};

export default Component10;
