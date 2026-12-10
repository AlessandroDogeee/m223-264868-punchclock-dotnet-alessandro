using M223PunchclockDotnet.Model;
using Microsoft.EntityFrameworkCore;

namespace M223PunchclockDotnet.Service
{
    public class EntryService
    {
        private DatabaseContext _databaseContext;

        public EntryService(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public Task<List<Entry>> FindAll()
        {
            return _databaseContext.Entries.Include(entry => entry.Tags).ToListAsync();
        }

        public Task<List<Entry>> FindAllWithDetails()
        {
            return _databaseContext.Entries
                .Include(entry => entry.Category)
                .Include(entry => entry.Tags)
                .ToListAsync();
        }

        public Task<Entry?> FindByIdWithDetails(int id)
        {
            return _databaseContext.Entries
                .Include(entry => entry.Category)
                .Include(entry => entry.Tags)
                .FirstOrDefaultAsync(entry => entry.Id == id);
        }

        public async Task<Entry> AddEntry(Entry entry)
        {
            _databaseContext.Entries.Add(entry);
            await _databaseContext.SaveChangesAsync();

            return entry;
        }

        public async Task<Entry> DeleteEntry(Entry entry)
        {
            _databaseContext.Entries.Remove(entry);
            await _databaseContext.SaveChangesAsync();

            return entry;
        }
        public async Task<Entry?> UpdateEntry(int id, Entry updatedEntry)
        {
            var entry = await _databaseContext.Entries
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entry == null)
            {
                return null;
            }

            entry.CheckIn = updatedEntry.CheckIn;
            entry.CheckOut = updatedEntry.CheckOut;
            entry.CategoryId = updatedEntry.CategoryId;

            // Replace the tag links; EF adds/removes the matching rows in entry_tag
            entry.Tags.Clear();
            foreach (var tag in updatedEntry.Tags)
            {
                entry.Tags.Add(tag);
            }

            await _databaseContext.SaveChangesAsync();

            return entry;
        }
    }
}
