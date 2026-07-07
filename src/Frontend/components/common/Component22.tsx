import React from 'react';

interface Component22Props {
  label?: string;
}

export const Component22: React.FC<Component22Props> = ({ label }) => {
  return (
    <div className="component-22">
      <p>{label || 'Component 22'}</p>
    </div>
  );
};

export default Component22;
