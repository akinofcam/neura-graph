import React from 'react';

interface Component26Props {
  label?: string;
}

export const Component26: React.FC<Component26Props> = ({ label }) => {
  return (
    <div className="component-26">
      <p>{label || 'Component 26'}</p>
    </div>
  );
};

export default Component26;
