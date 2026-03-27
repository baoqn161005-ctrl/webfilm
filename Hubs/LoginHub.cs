using Microsoft.AspNetCore.SignalR;

namespace webfilm.Hubs // Thay webfilm bằng tên dự án của ông
{
    public class LoginHub : Hub
    {
        // Khi Laptop vào trang chờ, nó sẽ gọi hàm này để "đăng ký" theo Email
        public async Task WaitLogin(string email)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, email);
        }
    }
}