import { create } from 'zustand';

interface Store13State {
  data: any;
  setData: (data: any) => void;
}

export const useStore13 = create<Store13State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore13;
