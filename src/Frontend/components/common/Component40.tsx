import React from 'react';

interface Component40Props {
  label?: string;
}

export const Component40: React.FC<Component40Props> = ({ label }) => {
  return (
    <div className="component-40">
      <p>{label || 'Component 40'}</p>
    </div>
  );
};

export default Component40;
