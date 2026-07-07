import { useState, useEffect } from 'react';

export const useHook2 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 2 logic
  }, []);

  return { state };
};

export default useHook2;
