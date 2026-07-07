import React from 'react';

interface Component45Props {
  label?: string;
}

export const Component45: React.FC<Component45Props> = ({ label }) => {
  return (
    <div className="component-45">
      <p>{label || 'Component 45'}</p>
    </div>
  );
};

export default Component45;
