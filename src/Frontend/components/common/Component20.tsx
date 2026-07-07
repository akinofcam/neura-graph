import React from 'react';

interface Component20Props {
  label?: string;
}

export const Component20: React.FC<Component20Props> = ({ label }) => {
  return (
    <div className="component-20">
      <p>{label || 'Component 20'}</p>
    </div>
  );
};

export default Component20;
