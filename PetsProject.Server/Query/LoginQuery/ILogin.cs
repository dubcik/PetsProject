using PetsProject.Server.Dto;

namespace PetsProject.Server.Query.LoginQuery
{
    public interface ILogin
    {
        public Task<string> LoginAsync(LoginModel login);
        public Task<string> OAuthLoginAsync(string email, IEnumerable<ClaimsGoogle>? claimsGoogle = null);
        public Task<ApiResponse<string>> LogoutAsync(string tokenId);
    }
}
