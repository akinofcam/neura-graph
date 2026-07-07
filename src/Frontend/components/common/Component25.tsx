import React from 'react';

interface Component25Props {
  label?: string;
}

export const Component25: React.FC<Component25Props> = ({ label }) => {
  return (
    <div className="component-25">
      <p>{label || 'Component 25'}</p>
    </div>
  );
};

export default Component25;
