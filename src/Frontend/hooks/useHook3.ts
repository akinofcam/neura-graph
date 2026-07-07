import { useState, useEffect } from 'react';

export const useHook3 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 3 logic
  }, []);

  return { state };
};

export default useHook3;
