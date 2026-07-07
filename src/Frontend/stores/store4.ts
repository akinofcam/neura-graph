import { create } from 'zustand';

interface Store4State {
  data: any;
  setData: (data: any) => void;
}

export const useStore4 = create<Store4State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore4;
