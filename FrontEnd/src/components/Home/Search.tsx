import { useNavigate } from "react-router-dom";
import { PiCodesandboxLogoDuotone } from "react-icons/pi";
import { IoMdHelpCircleOutline } from "react-icons/io";
import { logoutUser } from "../../services/UserService";
import { useEffect, useRef, useState } from "react";
import { useCurrentUser } from "../../hooks/projects/use-projects";
import { useSearch } from "../../hooks/Search/use-search";

function Search() {
  const [open, setOpen] = useState(false);
  const navigate = useNavigate();
  const { data: user } = useCurrentUser();
  const email = user?.email ?? null;
  const [isLoggingOut, setIsLoggingOut] = useState(false);
  const loggingOutRef = useRef(false);

  const handleLogout = async () => {
    if (loggingOutRef.current) return;
    loggingOutRef.current = true;
    setIsLoggingOut(true);
    try {
      const result = await logoutUser();
      if (!result.success) {
        alert(result.message);
        return;
      }
      navigate("/login");
    } finally {
      loggingOutRef.current = false;
      setIsLoggingOut(false);
    }
  };

  const [keyword, setKeyword] = useState(""); // chữ đang có trong ô input
  const [debouncedKeyword, setDebouncedKeyword] = useState(""); // chữ khi gõ chỉ đổi sau khi ngừng gõ
  const { data: results, isLoading, isError } = useSearch(debouncedKeyword);

  useEffect(() => {
    const timeout = window.setTimeout(() => {
      setDebouncedKeyword(keyword.trim()); //Khi hết 400ms mà không gõ thêm, setDebouncedKeyword(keyword.trim()) mới chạy (trim() bỏ khoảng trắng đầu và cuối).
    }, 400); //Mỗi lần keyword thay đổi, một timer 400ms mới được đặt

    return () => window.clearTimeout(timeout); //Nếu người dùng gõ tiếp trước khi hết 400ms, hàm cleanup (clearTimeout) sẽ hủy timer cũ.
  }, [keyword]);

  const [showResults, setShowResults] = useState(true);

  return (
    <div className="relative flex w-full items-center justify-center gap-5">
      <div className="absolute mr-350 text-3xl">
        <PiCodesandboxLogoDuotone />
      </div>

      <div className="relative">
        <input
          type="text"
          value={keyword}
          onChange={(e) => {
            setKeyword(e.target.value);
            setShowResults(true);
          }}
          placeholder="Tìm kiếm"
          className="box-border h-6.25 w-125 rounded-lg border border-[#1F2937] px-5 text-[15px] leading-[normal]"
        />

        {showResults && debouncedKeyword && (
          <>
            <div
              className="fixed inset-0 z-65"
              onClick={() => setShowResults(false)}
            />
            <div className="absolute left-0 top-full z-70 mt-2 w-full rounded-lg border border-gray-200 bg-white p-1 shadow-lg">
              {isLoading && (
                <p className="p-2 text-sm text-gray-500">Đang tìm</p>
              )}
              {isError && (
                <p className="p-2 text-sm text-red-500">Có lỗi xảy ra</p>
              )}
              {results?.length === 0 && (
                <p className="p-2 text-sm text-gray-500">Không có kết quả</p>
              )}
              {results?.map((p) => (
                <div
                  className="cursor-pointer rounded-lg p-2 text-sm hover:bg-blue-100"
                  onClick={() => navigate(`/BoardPage/${p.id}`)}
                >
                  {p.nameProject}
                </div>
              ))}
            </div>
          </>
        )}
      </div>

      <div className="flex items-center">
        <IoMdHelpCircleOutline
          title="Trợ giúp"
          className="absolute ml-55 text-[18px]"
        />
      </div>

      <div className="absolute right-10 mr-10 ml-auto flex items-center gap-3.75 text-[13px]">
        {email ? (
          <>
            <span
              onClick={() => setOpen(!open)}
              className="px-4 py-2 rounded-lg text-gray-700  hover:text-blue-600 transition duration-200 cursor-pointer"
            >
              {email}
            </span>
            {open && (
              <div className="absolute right-0 top-full mt-2 w-40 bg-white border border-gray-200 rounded-lg shadow-lg z-50 p-1">
                <button
                  type="button"
                  disabled={isLoggingOut}
                  onClick={handleLogout}
                  className="flex h-7 w-full cursor-pointer items-center justify-center rounded-lg bg-[#1F2937] px-5 py-2.5 text-sm text-white hover:bg-red-50 transition disabled:cursor-not-allowed disabled:opacity-60"
                >
                  {isLoggingOut ? "Đang đăng xuất..." : "Đăng xuất"}
                </button>
              </div>
            )}
          </>
        ) : (
          <>
            <button
              className="flex h-7 cursor-pointer items-center justify-center rounded-lg bg-[#1F2937] px-5 py-2.5 text-white"
              onClick={() => navigate("/register")}
            >
              Đăng ký
            </button>

            <button
              className="flex h-7 cursor-pointer items-center justify-center rounded-lg bg-[#1F2937] px-5 py-2.5 text-white"
              onClick={() => navigate("/login")}
            >
              Đăng nhập
            </button>
          </>
        )}
      </div>
    </div>
  );
}

export default Search;
