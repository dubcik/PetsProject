using System.Collections.Concurrent;

namespace PetsProject.Server.Query.Token
{
    public static class TokenBlacklist
    {
        private static readonly ConcurrentDictionary<string, DateTime> _blacklist = new ConcurrentDictionary<string, DateTime>();

        public static bool IsTokenBlacklisted(string? tokenId)
        {
            if (tokenId == null)
            {
                return false;
            }
            return _blacklist.ContainsKey(tokenId);
        }

        public static Task BlacklistTokenAsync(string tokenId, DateTime expiration)
        {
            _blacklist.TryAdd(tokenId, expiration); 
            return Task.CompletedTask;
        }

        public static void CleanupExpiredTokens()
        {
            var now = DateTime.UtcNow;
            var expiredTokens = _blacklist.Where(kvp => kvp.Value <= now).Select(kvp => kvp.Key).ToList();
            foreach (var tokenId in expiredTokens)
            {
                _blacklist.TryRemove(tokenId, out _);
            }
        }
    }

}
