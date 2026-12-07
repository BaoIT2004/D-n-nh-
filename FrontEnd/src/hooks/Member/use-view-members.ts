import { useQuery } from "@tanstack/react-query";
import { getProjectMembers } from "../../services/getProjectMembers";

export interface Member {
  id: number;
  email: string;
  role: string;
  createAt: string | null;
  updateAt: string | null;
}
export function useViewMember(projectId: number) {
  return useQuery<Member[]>({
    queryKey: ["members", projectId],
    queryFn: async () => {
      const res = await getProjectMembers(projectId);
      if (!res.success) throw new Error("Không tải được danh sách thành viên");
      return res.data;
    },
    enabled: !!projectId,
  });
}

export default useViewMember;
