import React from 'react';

interface Component21Props {
  label?: string;
}

export const Component21: React.FC<Component21Props> = ({ label }) => {
  return (
    <div className="component-21">
      <p>{label || 'Component 21'}</p>
    </div>
  );
};

export default Component21;
