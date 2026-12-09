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
            return _databaseContext.Entries.ToListAsync();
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
        public async Task<Entry> UpdateEntry(int id, Entry updatedEntry)
        {
            var entry = await _databaseContext.Entries.FindAsync(id);
            if (entry == null)
            {
                return null;
            }

            entry.CheckIn = updatedEntry.CheckIn;
            entry.CheckOut = updatedEntry.CheckOut;

            await _databaseContext.SaveChangesAsync();

            return entry;
        }
    }
}
