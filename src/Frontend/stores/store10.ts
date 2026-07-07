import { create } from 'zustand';

interface Store10State {
  data: any;
  setData: (data: any) => void;
}

export const useStore10 = create<Store10State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore10;
