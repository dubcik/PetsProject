namespace PetsProject.Server.Query.LoginQuery
{
    public interface ILogin
    {
        public Task<string> LoginAsync(LoginModel login);
        public Task<string> LogoutAsync(string tokenId);
    }
}
