import { useEffect, useState } from "react";
import toast from "react-hot-toast";
import { apiRequest } from "../../services/Api";
import type { ProjectInvitationResponse } from "../../types/project";

export function GetInvitations() {
  return apiRequest<ProjectInvitationResponse[]>(
    "/api/ProjectInvitation/invitations",
    { method: "GET" },
  );
}

export default function ProjectInvitationNotification() {
  const [invitations, setInvitations] = useState<ProjectInvitationResponse[]>(
    [],
  );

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

  return (
    <div className="w-full max-w-md rounded-xl border bg-white">
      <h2 className="border-b p-4 text-lg font-semibold">
        Thông báo ({invitations.length})
      </h2>

      {invitations.length === 0 && (
        <p className="p-6 text-center text-sm text-gray-500">
          Không có thông báo nào
        </p>
      )}

      {invitations.map((item) => (
        <div key={item.id} className="border-b p-4">
          <p className="text-sm">
            Người dùng #{item.invitedByUserId} đã mời bạn tham gia dự án #
            {item.projectId}
          </p>
          <p className="mt-1 text-xs text-gray-400">
            Trạng thái: {item.status}
          </p>

          <div className="mt-3 flex gap-2">
            <button className="rounded bg-blue-600 px-3 py-1 text-xs text-white">
              Chấp nhận
            </button>
            <button className="rounded border px-3 py-1 text-xs">
              Từ chối
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
