import React from 'react';

interface Component2Props {
  label?: string;
}

export const Component2: React.FC<Component2Props> = ({ label }) => {
  return (
    <div className="component-2">
      <p>{label || 'Component 2'}</p>
    </div>
  );
};

export default Component2;
