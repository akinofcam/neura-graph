import React from 'react';

interface Component8Props {
  label?: string;
}

export const Component8: React.FC<Component8Props> = ({ label }) => {
  return (
    <div className="component-8">
      <p>{label || 'Component 8'}</p>
    </div>
  );
};

export default Component8;
