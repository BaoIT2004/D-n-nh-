import { useMutation, useQueryClient } from "@tanstack/react-query";
import { DeleteMember } from "../../services/ViewMember";

const useDeleteMember = (projectId: number) => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (memberId: number) => DeleteMember(projectId, memberId),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["members", projectId],
      });
    },
  });
};

export default useDeleteMember;
