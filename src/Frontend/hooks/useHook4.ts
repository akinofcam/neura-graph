import { useState, useEffect } from 'react';

export const useHook4 = () => {
  const [state, setState] = useState(null);

  useEffect(() => {
    // Hook 4 logic
  }, []);

  return { state };
};

export default useHook4;
