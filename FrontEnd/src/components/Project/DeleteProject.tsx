import toast from "react-hot-toast";
import { useDeleteTaskItem } from "../../hooks/tasks/use-task-item-mutations";
import { useRef, useState } from "react";

type DeleteTaskModalProps = {
  onClose: () => void;
  taskItemId: number;
  statusId: number;
};

export default function DeleteTaskModal({
  onClose,
  taskItemId,
  statusId,
}: DeleteTaskModalProps) {
  const { mutate: deleteTaskItem, isPending } = useDeleteTaskItem();
  const [confirmText, setConfirmText] = useState("");
  const deleteTaskRef = useRef(false);
  //xóa dự án
  function handleDeleteTaskItem(taskItemId: number) {
    if (deleteTaskRef.current || isPending) return;
    deleteTaskRef.current = true;

    deleteTaskItem(
      {
        taskItemId,
        statusId,
      },
      {
        onSuccess: () => {
          toast.success("Xóa thành công");
          onClose();
        },
        onError: (Error) => {
          toast.error(Error.message);
        },
        onSettled: () => {
          deleteTaskRef.current = false;
        },
      },
    );
  }
  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      onClick={onClose}
    >
      <div
        className="w-full max-w-125 rounded-2xl bg-white p-6 shadow-xl"
        onClick={(e) => e.stopPropagation()} //stopPropagation() ngăn sự kiện lan lên div cha.
      >
        <div className="w-full max-w-125 rounded-2xl bg-white p-6 shadow-xl">
          <div className="flex items-center justify-between">
            <h2 className="text-xl font-semibold">Delete task PROJ-3</h2>
            <button
              type="button"
              onClick={onClose}
              className="text-2xl text-gray-500"
              aria-label="Đóng"
            >
              ×
            </button>
          </div>

          <p className="mt-6 text-gray-700">
            You're about to permanently delete this task. All comments,
            attachments, data, and associated work will be deleted.
            Alternatively, you can archive this task to preserve its data while
            removing it from active work.
          </p>

          <label className="mt-6 block text-sm">
            Type <b className="text-red-400 font-bold">delete</b> to continue
          </label>
          <input
            className="mt-2 w-full rounded-md border border-gray-400 p-3"
            value={confirmText}
            onChange={(e) => setConfirmText(e.target.value)}
          />

          <div className="mt-6 flex justify-end gap-3">
            <button type="button" onClick={onClose} className="px-4 py-2">
              Cancel
            </button>
            <button
              type="button"
              disabled={confirmText !== "delete" || isPending}
              onClick={() => handleDeleteTaskItem(taskItemId)}
              className={`rounded-md bg-gray-200 px-4 py-2 text-gray-400 ${confirmText === "delete" ? "bg-red-500 text-white" : "bg-gray-200"}`}
            >
              {isPending ? "Deleting..." : "Delete"}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
