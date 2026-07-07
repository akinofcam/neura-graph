import { create } from 'zustand';

interface Store2State {
  data: any;
  setData: (data: any) => void;
}

export const useStore2 = create<Store2State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore2;
