import React from 'react';

interface Component7Props {
  label?: string;
}

export const Component7: React.FC<Component7Props> = ({ label }) => {
  return (
    <div className="component-7">
      <p>{label || 'Component 7'}</p>
    </div>
  );
};

export default Component7;
