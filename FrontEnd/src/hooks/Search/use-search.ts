import { useQuery } from "@tanstack/react-query";
import { Search } from "../../services/Search";
import type { SearchProjectResult } from "../../types/Search";

export function useSearch(keyword: string) {
  return useQuery<SearchProjectResult[]>({
    queryKey: ["search", keyword],
    enabled: keyword.trim().length > 0,
    retry: false,

    queryFn: async () => {
      const result = await Search(keyword.trim());

      if (!result.success) {
        throw new Error(result.message);
      }

      return result.data;
    },
  });
}
