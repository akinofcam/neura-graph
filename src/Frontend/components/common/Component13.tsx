import React from 'react';

interface Component13Props {
  label?: string;
}

export const Component13: React.FC<Component13Props> = ({ label }) => {
  return (
    <div className="component-13">
      <p>{label || 'Component 13'}</p>
    </div>
  );
};

export default Component13;
