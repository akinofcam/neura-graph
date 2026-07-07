import { create } from 'zustand';

interface Store5State {
  data: any;
  setData: (data: any) => void;
}

export const useStore5 = create<Store5State>((set) => ({
  data: null,
  setData: (data) => set({ data }),
}));

export default useStore5;
