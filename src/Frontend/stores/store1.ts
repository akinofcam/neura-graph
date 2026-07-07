import { create } from 'zustand';

interface Store1State {
  data: any;
  setData: (data: any) => void;
}

export const useStore1 = create<Store1State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore1;
