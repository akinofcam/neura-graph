import React from 'react';

interface Component5Props {
  label?: string;
}

export const Component5: React.FC<Component5Props> = ({ label }) => {
  return (
    <div className="component-5">
      <p>{label || 'Component 5'}</p>
    </div>
  );
};

export default Component5;
