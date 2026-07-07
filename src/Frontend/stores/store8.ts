import { create } from 'zustand';

interface Store8State {
  data: any;
  setData: (data: any) => void;
}

export const useStore8 = create<Store8State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore8;
