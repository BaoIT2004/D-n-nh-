import { apiRequest, type ServiceResult } from "./Api";
import type { Member } from "../hooks/Member/use-view-members";

export interface UpdateMemberRoleResponse {
  role: string;
}

export function getProjectMembers(projectId: number) {
  return apiRequest<Member[]>(`/api/Project/view/${projectId}`, {
    method: "GET",
  });
}

export const UpdateMemberRole = (
  projectId: number,
  memberId: number,
  role: string,
): Promise<ServiceResult<UpdateMemberRoleResponse>> => {
  return apiRequest<UpdateMemberRoleResponse>(
    `/api/ProjectMembers/${projectId}/members/${memberId}/role`,
    {
      method: "PUT",
      body: JSON.stringify({ role }),
    },
  );
};

export const DeleteMember = (
  projectId: number,
  memberId: number,
): Promise<ServiceResult<null>> => {
  return apiRequest<null>(
    `/api/ProjectMembers/${projectId}/members/${memberId}`,
    {
      method: "DELETE",
    },
  );
};
