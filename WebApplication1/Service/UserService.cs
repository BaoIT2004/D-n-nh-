using WebApplication1.DTOs.ApiResponse;
using WebApplication1.DTOs.Auth;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Service
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public UserService(
            UserRepository userRepository,
            PasswordService passwordService,
            JwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }


        //  Đăng nhập
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // 1. Validate dữ liệu đầu vào
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors.Add("Email không được để trống");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors.Add("Mật khẩu không được để trống");
            }

            if (errors.Count > 0)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Dữ liệu đăng nhập không hợp lệ",
                    Data = null!,
                    Errors = errors
                };
            }
            var email = request.Email.Trim().ToLowerInvariant();
            // 2. Tìm user theo email thông qua Repository
            var user = await _userRepository.GetByEmailAsync(email);

            // 3. Kiểm tra sự tồn tại của user và xác thực mật khẩu
            if (user == null || !_passwordService.VerifyPassword(request.Password, user.passWord))
            {
                return new ApiResponse<LoginResponseDto>
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Status = false,
                    Message = "Email hoặc mật khẩu không đúng",
                    Data = null!,
                    Errors = new List<string> { "Email hoặc mật khẩu không đúng" }
                };
            }
            // 4. Tạo cặp AccessToken & RefreshToken
            var token = await _jwtService.GenerateToken(user);
            // 5. Map sang LoginResponseDto trả về cho Controller
            return new ApiResponse<LoginResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Đăng nhập thành công",
                Data = new LoginResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    AccessToken = token.AccessToken,
                    RefreshToken = token.RefreshToken
                }
            };
        }

        // Đăng ký
        public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            //1. Validate dữ liệu đầu vào
            var errors = new List<string>();  // tạo danh sách trống lưu dạng chuỗi
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                errors.Add("Không được để trống tên");
            }
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors.Add("Email không được để trống");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors.Add("Mật khẩu không được để trống");
            }

            if (errors.Count > 0)
            {
                return new ApiResponse<RegisterResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Dữ liệu đăng ký không hợp lệ",
                    Data = null!,
                    Errors = errors
                };
            }

            var email = request.Email.Trim().ToLowerInvariant();
            //2. Kiểm Email đã tồn tại chưa
            var existingUser = await _userRepository.GetByEmailAsync(email);
            if (existingUser != null)
            {
                return new ApiResponse<RegisterResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Email đã tồn tại trong hệ thống",
                    Data = null!,
                    Errors = new List<string> { "Email đã tồn tại trong hệ thống" }
                };
            }

            //3.Lưu người dùng
            var newUser = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                passWord = _passwordService.HashPassword(request.Password)
            };

            //4.Lưu thông tin người dùng
            await _userRepository.AddUserAsync(newUser);
            //5.Map sang RegisterResponseDto trả về cho Controller

            return new ApiResponse<RegisterResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Đăng ký thành công",
                Data = new RegisterResponseDto
                {
                    Id = newUser.Id,
                    Name = newUser.Name,
                    Email = newUser.Email,
                }
            };
        }

        public async Task<ApiResponse<UpdateUserResponseDto>> UpdateUser(UpdateUserRequestDTo request, int userId)
        {
            var user = await _userRepository.GetUserById(userId);
            if (user == null)
            {
                return new ApiResponse<UpdateUserResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy người dùng",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email))
            {
                return new ApiResponse<UpdateUserResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Tên và email không được để trống",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var email = request.Email.Trim().ToLowerInvariant();
            //Kiểm tra email có trùng hay không
            var emailUser = await _userRepository.GetByEmailAsync(email);
            if (emailUser != null && emailUser.Id != userId)
            {
                return new ApiResponse<UpdateUserResponseDto>
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Status = false,
                    Message = "Email đã được sử dụng",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            user.Name = request.Name.Trim();
            user.Email = email;
            await _userRepository.UpdateUserAsync(user);
            return new ApiResponse<UpdateUserResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "cập nhật thành công",
                Data = new UpdateUserResponseDto
                {
                    Name = user.Name,
                    Email = user.Email
                },
                Errors = new List<string>()
            };
        }


        // Hiển thị thông tin user
        public async Task<ApiResponse<GetAllUsersResponseDto>> GetCurrentUserAsync(int userId)
        {
            //1. Lấy toàn bộ dữ liệu từ db
            var user = await _userRepository.GetUserById(userId); // map sang UserRepository

            if (user == null)
            {
                return new ApiResponse<GetAllUsersResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy người dùng",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            //2.Map sang GetAllUsersAsync trả về cho Controller
            return new ApiResponse<GetAllUsersResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Hiển thị thông tin user",
                Data = new GetAllUsersResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                }
            };
        }

        public async Task<ApiResponse<object>> LogoutAsync(string refreshToken)
        {
            // Xóa token trong DB (nếu không có thì coi như đã đăng xuất)
            await _jwtService.LogoutRefreshTokenAsync(refreshToken);

            return new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Đăng xuất thành công",
                Data = new LogoutResponseDto
                {
                    Message = "Đăng xuất thành công"
                },
            };
        }

        public async Task<ApiResponse<TokenResponseDto>> RefreshAsync(string refreshToken)
        {
            var token = await _jwtService.ValidateToken(refreshToken);
            if (token is null)
            {
                return new ApiResponse<TokenResponseDto>
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Status = false,
                    Message = "Refresh token không hợp lệ hoặc đã hết hạn",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            return new ApiResponse<TokenResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Làm mới token thành công",
                Data = token,
                Errors = new List<string>()
            };
        }
    }
}

