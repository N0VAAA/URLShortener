using Microsoft.EntityFrameworkCore;
using UrlShort.Data;

namespace URLShort.Services
{
    public class UrlShortenService
    {
        public const int NUMBER_CHARACTERS_SHORT_LINK = 7;
        private const string ALLOWED_CHARACTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private readonly Random random = new();
        private readonly UrlShortenDbContext dbContext;

        public UrlShortenService(UrlShortenDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<string> GenerateUniqueCode()
        {
            var code = new char[NUMBER_CHARACTERS_SHORT_LINK];
            while (true)
            {
                for (int i = 0; i < NUMBER_CHARACTERS_SHORT_LINK; i++)
                {
                    code[i] = ALLOWED_CHARACTERS[random.Next(ALLOWED_CHARACTERS.Length)];
                }

                string uniqueCode = new string(code);

                if (!await dbContext.ShortenUrls.AnyAsync(s => s.Code == uniqueCode))
                {
                    return uniqueCode;
                }
            }


        }
    }
}