import { useState, useEffect } from 'react';

export const useHook1 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 1 logic
  }, []);

  return { state };
};

export default useHook1;
