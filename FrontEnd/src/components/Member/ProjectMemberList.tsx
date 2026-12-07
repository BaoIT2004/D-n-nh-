import { useParams } from "react-router-dom";
import useViewMember from "../../hooks/Member/use-view-members";
import useUpdateMemberRole from "../../hooks/Member/use-update-member-role";
import toast from "react-hot-toast";
import useDeleteMember from "../../hooks/Member/use-delete-member";

const roleStyle: Record<string, string> = {
  Owner: "bg-purple-100 text-purple-700",
  Editor: "bg-blue-100 text-blue-700",
  Viewer: "bg-gray-100 text-gray-600",
};

const fmt = (d?: string | null) =>
  d ? new Date(d).toLocaleDateString("vi-VN") : "-";

export function ProjectMemberList() {
  const { projectId } = useParams();

  const {
    data: members = [],
    isLoading,
    error,
  } = useViewMember(Number(projectId));

  const updateRole = useUpdateMemberRole();

  const handleUpdateRole = (memberId: number, role: string) => {
    updateRole.mutate(
      {
        projectId: Number(projectId),
        memberId,
        role,
      },
      {
        onSuccess: () => {
          toast.success("Cập nhật Role thành công");
        },
        onError: (error) => {
          toast.error(error.message || "Cập nhật Role thất bại");
        },
      },
    );
  };

  const deleteMember = useDeleteMember(Number(projectId));

  const handleDelete = (memberId: number) => {
    if (!window.confirm("Bạn có chắc chắn muốn xóa thành viên này?")) {
      return;
    }

    deleteMember.mutate(memberId, {
      onSuccess: () => {
        toast.success("Xóa thành viên thành công");
      },
      onError: () => {
        toast.error("Xóa thành viên thất bại");
      },
    });
  };

  if (isLoading) return <p>Đang tải...</p>;
  if (error) return <p className="text-red-500">{error.message}</p>;

  return (
    <div className="mx-auto max-w-5xl rounded-xl bg-white p-4 shadow">
      <h2 className="mb-4 text-lg font-semibold text-gray-800">
        Thành viên dự án ({members.length})
      </h2>

      <div className="grid grid-cols-12 gap-4 border-b bg-gray-50 px-3 py-3 text-sm font-semibold text-gray-500">
        <span className="col-span-4">Thành viên</span>
        <span className="col-span-2">Vai trò</span>
        <span className="col-span-2">Ngày tham gia</span>
        <span className="col-span-2">Ngày cập nhật</span>
        <span className="col-span-2">Thao tác</span>
      </div>

      <ul className="divide-y divide-gray-100">
        {members.map((m) => (
          <li
            key={m.id}
            className="grid grid-cols-12 items-center gap-4 px-3 py-4"
          >
            <div className="col-span-4 flex items-center gap-3">
              <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-indigo-500 font-medium text-white">
                {m.email[0].toUpperCase()}
              </div>
              <span className="truncate text-gray-800">{m.email}</span>
            </div>

            <div className="col-span-2">
              {m.role === "Owner" ? (
                <span
                  className={`rounded-full px-3 py-1 text-xs font-medium ${roleStyle[m.role]}`}
                >
                  Owner
                </span>
              ) : (
                <select
                  value={m.role}
                  onChange={(e) => handleUpdateRole(m.id, e.target.value)}
                  disabled={updateRole.isPending}
                  className={`rounded-full border-0 px-3 py-1 text-xs font-medium outline-none ${roleStyle[m.role]}`}
                >
                  <option value="Editor">Editor</option>
                  <option value="Viewer">Viewer</option>
                </select>
              )}
            </div>

            <span className="col-span-2 text-sm text-gray-500">
              {fmt(m.createAt)}
            </span>

            <span className="col-span-2 text-sm text-gray-500">
              {fmt(m.updateAt)}
            </span>
            <div className="col-span-2">
              {m.role !== "Owner" && (
                <button
                  onClick={() => handleDelete(m.id)}
                  disabled={deleteMember.isPending}
                  className="rounded px-3 py-1 text-sm text-red-600 hover:bg-red-50 disabled:opacity-50"
                >
                  Xóa
                </button>
              )}
            </div>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default ProjectMemberList;
