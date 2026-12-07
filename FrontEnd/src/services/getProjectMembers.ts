import { apiRequest, type ServiceResult } from "./Api";

export interface Member {
  id: number;
  email: string;
  role: string;
}

export function getProjectMembers(
  projectId: number,
): Promise<ServiceResult<Member[]>> {
  return apiRequest<Member[]>(`/api/ProjectMembers/view/${projectId}`);
}
