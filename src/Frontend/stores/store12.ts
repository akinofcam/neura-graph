import { create } from 'zustand';

interface Store12State {
  data: any;
  setData: (data: any) => void;
}

export const useStore12 = create<Store12State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore12;
