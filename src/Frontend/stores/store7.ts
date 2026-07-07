import { create } from 'zustand';

interface Store7State {
  data: any;
  setData: (data: any) => void;
}

export const useStore7 = create<Store7State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore7;
