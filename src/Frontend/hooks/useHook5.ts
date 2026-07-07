import { useState, useEffect } from 'react';

export const useHook5 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 5 logic
  }, []);

  return { state };
};

export default useHook5;
