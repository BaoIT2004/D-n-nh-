import { apiRequest, type ServiceResult } from "./Api";
import type { SearchProjectResult } from "../types/Search";

export function Search(
  keyword: string,
): Promise<ServiceResult<SearchProjectResult[]>> {
  return apiRequest<SearchProjectResult[]>(`/api/Search/Search`, {
    method: "POST",
    body: JSON.stringify({
      keyword,
    }),
  });
}
