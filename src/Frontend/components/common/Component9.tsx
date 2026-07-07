import React from 'react';

interface Component9Props {
  label?: string;
}

export const Component9: React.FC<Component9Props> = ({ label }) => {
  return (
    <div className="component-9">
      <p>{label || 'Component 9'}</p>
    </div>
  );
};

export default Component9;
