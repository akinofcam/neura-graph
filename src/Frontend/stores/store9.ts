import { create } from 'zustand';

interface Store9State {
  data: any;
  setData: (data: any) => void;
}

export const useStore9 = create<Store9State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore9;
