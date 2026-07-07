import React from 'react';

interface Component4Props {
  label?: string;
}

export const Component4: React.FC<Component4Props> = ({ label }) => {
  return (
    <div className="component-4">
      <p>{label || 'Component 4'}</p>
    </div>
  );
};

export default Component4;
