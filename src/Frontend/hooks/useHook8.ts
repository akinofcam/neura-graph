import { useState, useEffect } from 'react';

export const useHook8 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 8 logic
  }, []);

  return { state };
};

export default useHook8;
