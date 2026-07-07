import React from 'react';

interface Component41Props {
  label?: string;
}

export const Component41: React.FC<Component41Props> = ({ label }) => {
  return (
    <div className="component-41">
      <p>{label || 'Component 41'}</p>
    </div>
  );
};

export default Component41;
