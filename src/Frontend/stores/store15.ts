import { create } from 'zustand';

interface Store15State {
  data: any;
  setData: (data: any) => void;
}

export const useStore15 = create<Store15State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore15;
