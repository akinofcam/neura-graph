import { create } from 'zustand';

interface Store6State {
  data: any;
  setData: (data: any) => void;
}

export const useStore6 = create<Store6State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore6;
