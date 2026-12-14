import type { Member } from "../hooks/Member/use-view-members";
import { apiRequest, type ServiceResult } from "./Api";

export function getProjectMembers(
  projectId: number,
): Promise<ServiceResult<Member[]>> {
  return apiRequest<Member[]>(`/api/ProjectMembers/view/${projectId}`);
}
