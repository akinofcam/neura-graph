import { create } from 'zustand';

interface Store3State {
  data: any;
  setData: (data: any) => void;
}

export const useStore3 = create<Store3State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore3;
