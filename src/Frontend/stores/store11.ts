import { create } from 'zustand';

interface Store11State {
  data: any;
  setData: (data: any) => void;
}

export const useStore11 = create<Store11State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore11;
