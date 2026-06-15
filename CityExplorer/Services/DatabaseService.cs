using CityExplorer.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityExplorer.Services
{
    public class DatabaseService
    {
        private readonly string _dbPath;
        private SQLiteAsyncConnection? _db;

        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
        }

        private async Task InitAsync()
        {
            if (_db is not null)
                return;

            _db = new SQLiteAsyncConnection(_dbPath);
            await _db.CreateTableAsync<Place>();
        }

        
        public async Task<List<Place>> GetFavoritesAsync()
        {
            await InitAsync();
            return await _db!.Table<Place>().ToListAsync();
        }

        
        public async Task<bool> SaveFavoriteAsync(Place place)
        {
            await InitAsync();

            bool exists = await _db!.Table<Place>()
                .Where(p => p.Name == place.Name)
                .CountAsync() > 0;
            if (exists)
                return false;

            
            var copy = new Place
            {
                Name = place.Name,
                ImageUrl = place.ImageUrl,
                ShortDescription = place.ShortDescription,
                FullDescription = place.FullDescription,
                CategoryEmoji = place.CategoryEmoji
            };
            await _db.InsertAsync(copy);
            return true;
        }

        public async Task DeleteFavoriteAsync(Place place)
        {
            await InitAsync();
            await _db!.DeleteAsync(place);
        }

        public async Task<bool> IsFavoriteAsync(string name)
        {
            await InitAsync();
            return await _db!.Table<Place>().Where(p => p.Name == name).CountAsync() > 0;
        }
    }
}
