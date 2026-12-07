import { useMutation, useQueryClient } from "@tanstack/react-query";
import { UpdateMemberRole } from "../../services/ViewMember";

interface UpdateMemberRoleParams {
  projectId: number;
  memberId: number;
  role: string;
}

const useUpdateMemberRole = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({
      projectId,
      memberId,
      role,
    }: UpdateMemberRoleParams) => {
      const result = await UpdateMemberRole(projectId, memberId, role);

      if (!result.success) {
        throw new Error(result.message);
      }

      return result.data;
    },

    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({
        queryKey: ["members", variables.projectId],
      });
    },

    onError: (error: Error) => {
      console.error(error.message);
    },
  });
};

export default useUpdateMemberRole;
