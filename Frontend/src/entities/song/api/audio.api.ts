import { http } from "@/shared/api/axios.ts";

export const audioApi = {
  getFile: async (url: string, signal?: AbortSignal) => {
    const { data } = await http.get<Blob>(url, { responseType: "blob", signal });
    return data;
  },
};