import { useRef, useState } from "react";
import toast from "react-hot-toast";
import { apiRequest } from "../../services/Api";
import type { ProjectInvitationResponse } from "../../types/project";
import { useNavigate } from "react-router-dom";
import { useQuery, useQueryClient } from "@tanstack/react-query";

//Hiển thị
export function GetInvitations() {
  return apiRequest<ProjectInvitationResponse[]>(
    "/api/ProjectInvitation/invitations",
    { method: "GET" },
  );
}

//Chấp nhận
export function AcceptInvitation(invitationId: number) {
  return apiRequest<ProjectInvitationResponse>(
    `/api/ProjectInvitation/invitations/${invitationId}/accept`,
    { method: "PUT" },
  );
}

//từ chối
export function RejectInvitation(invitationId: number) {
  return apiRequest<ProjectInvitationResponse>(
    `/api/ProjectInvitation/invitations/${invitationId}/reject`,
    { method: "PUT" },
  );
}

export default function ProjectInvitationNotification() {
  const [hidden, setHidden] = useState(false);
  const actionInProgressRef = useRef(false);
  const [pendingAction, setPendingAction] = useState<
    "accept" | "reject" | null
  >(null);
  const navigate = useNavigate();
  const queryClient = useQueryClient(); //queryClient giúp đồng bộ giao diện với dữ liệu mới trên server sau khi bạn thay đổi dữ liệu.
  const {
    data: invitations = [],
    isLoading,
    error,
  } = useQuery({
    queryKey: ["invitations"],
    queryFn: async () => {
      const response = await GetInvitations();
      if (!response.success) {
        throw new Error(response.message);
      }
      return response.data;
    },
    retry: false,
    staleTime: 30_000,
  });

  //Chấp nhận
  const handleAccept = async (invitationId: number, projectId: number) => {
    if (actionInProgressRef.current) return;
    actionInProgressRef.current = true;
    setPendingAction("accept");

    try {
      const response = await AcceptInvitation(invitationId);

      if (response.success) {
        toast.success("Bạn đã chấp nhận lời mời");
        queryClient.setQueryData<ProjectInvitationResponse[]>(
          ["invitations"],
          (previous = []) =>
            previous.filter((item) => item.id !== invitationId),
        );
        await queryClient.invalidateQueries({
          queryKey: ["projects"],
        });
        navigate(`/BoardPage/${projectId}`);
        setHidden(true);
      } else {
        toast.error(response.message);
      }
    } finally {
      actionInProgressRef.current = false;
      setPendingAction(null);
    }
  };

  //từ chối
  const handReject = async (invitationId: number) => {
    if (actionInProgressRef.current) return;
    actionInProgressRef.current = true;
    setPendingAction("reject");

    try {
      const response = await RejectInvitation(invitationId);
      if (response.success) {
        toast.success("Bạn đã từ chối lời mời");
        queryClient.setQueryData<ProjectInvitationResponse[]>(
          ["invitations"],
          (previous = []) =>
            previous.filter((item) => item.id !== invitationId),
        );
        setHidden(true);
      } else {
        toast.error(response.message);
      }
    } finally {
      actionInProgressRef.current = false;
      setPendingAction(null);
    }
  };

  if (hidden) return null; // nếu hiden là true thì ẩn component

  return (
    <div className="w-fit rounded-xl border bg-white">
      <h2 className="border-b p-4 text-lg font-semibold">
        Thông báo ({invitations.length})
      </h2>

      <div className="max-h-50 overflow-y-auto scrollbar-none">
        {isLoading && <p className="p-6 text-center text-sm">Đang tải...</p>}
        {error && (
          <p className="p-6 text-center text-sm text-red-600" role="alert">
            {error.message}
          </p>
        )}
        {!isLoading && !error && invitations.length === 0 && (
          <p className="p-6 text-center text-sm text-gray-500">
            Không có thông báo nào
          </p>
        )}

        {invitations.map((item) => (
          <div key={item.id} className="border-b p-4">
            <p className="text-sm">
              <span className="text-indigo-600 font-bold">
                {item.invitedByUserEmail}
              </span>{" "}
              đã mời bạn tham gia dự án:{" "}
              <span className="text-indigo-600 font-bold">
                {item.projectName}
              </span>
            </p>

            <div className="mt-3 flex gap-2">
              <button
                type="button"
                disabled={pendingAction !== null}
                className="rounded bg-blue-600 px-3 py-1 text-xs text-white"
                onClick={() => {
                  handleAccept(item.id, item.projectId);
                }}
              >
                {pendingAction === "accept" ? "Đang xử lý..." : "Chấp nhận"}
              </button>
              <button
                type="button"
                disabled={pendingAction !== null}
                className="rounded border px-3 py-1 text-xs"
                onClick={() => {
                  handReject(item.id);
                }}
              >
                {pendingAction === "reject" ? "Đang xử lý..." : "Từ chối"}
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
