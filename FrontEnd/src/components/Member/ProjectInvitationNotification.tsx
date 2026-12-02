import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { apiRequest } from "../../services/Api";
import type { ProjectInvitationResponse } from "../../types/project";
import { useNavigate } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";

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
  const [invitations, setInvitations] = useState<ProjectInvitationResponse[]>(
    [],
  );
  const [hidden, setHidden] = useState(false);

  //Hiển thị
  useEffect(() => {
    async function loadInvitations() {
      const response = await GetInvitations();
      if (response.success) {
        setInvitations(response.data);
      } else {
        toast.error(response.message);
      }
    }

    loadInvitations();
  }, []);

  const navigate = useNavigate();
  const queryClient = useQueryClient(); //queryClient giúp đồng bộ giao diện với dữ liệu mới trên server sau khi bạn thay đổi dữ liệu.
  //Chấp nhận
  const handleAccept = async (invitationId: number, projectId: number) => {
    const response = await AcceptInvitation(invitationId);

    if (response.success) {
      toast.success("Bạn đã chấp nhận lời mời");
      setInvitations((prev) => prev.filter((item) => item.id !== invitationId));
      await queryClient.invalidateQueries({
        queryKey: ["projects"],
      });
      navigate(`/BoardPage/${projectId}`);
      setHidden(true);
    } else {
      toast.error(response.message);
    }
  };

  //từ chối
  const handReject = async (invitationId: number) => {
    const response = await RejectInvitation(invitationId);
    if (response.success) {
      toast.success("Bạn đã từ chối lời mời");
      setInvitations((p) => p.filter((item) => item.id !== invitationId));
      setHidden(true);
    } else {
      toast.error(response.message);
    }
  };

  if (hidden) return null; // nếu hiden là true thì ẩn component

  return (
    <div className="w-fit rounded-xl border bg-white">
      <h2 className="border-b p-4 text-lg font-semibold">
        Thông báo ({invitations.length})
      </h2>

      <div className="max-h-50 overflow-y-auto scrollbar-none">
        {invitations.length === 0 && (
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
                className="rounded bg-blue-600 px-3 py-1 text-xs text-white"
                onClick={() => {
                  handleAccept(item.id, item.projectId);
                }}
              >
                Chấp nhận
              </button>
              <button
                className="rounded border px-3 py-1 text-xs"
                onClick={() => {
                  handReject(item.id);
                }}
              >
                Từ chối
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
