import { create } from 'zustand';

interface Store14State {
  data: any;
  setData: (data: any) => void;
}

export const useStore14 = create<Store14State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore14;
