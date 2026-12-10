using M223PunchclockDotnet.Model;
using Microsoft.EntityFrameworkCore;

namespace M223PunchclockDotnet.Service
{
    public class TagService
    {
        private DatabaseContext _databaseContext;

        public TagService(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public Task<List<Tag>> FindAll()
        {
            return _databaseContext.Tags.ToListAsync();
        }

        public async Task<Tag?> FindById(int id)
        {
            return await _databaseContext.Tags.FindAsync(id);
        }

        public Task<List<Tag>> FindByIds(List<int> ids)
        {
            return _databaseContext.Tags.Where(tag => ids.Contains(tag.Id)).ToListAsync();
        }

        public async Task<Tag> AddTag(Tag tag)
        {
            _databaseContext.Tags.Add(tag);
            await _databaseContext.SaveChangesAsync();

            return tag;
        }

        public async Task<Tag?> UpdateTag(int id, Tag updatedTag)
        {
            var tag = await _databaseContext.Tags.FindAsync(id);
            if (tag == null)
            {
                return null;
            }

            tag.Title = updatedTag.Title;

            await _databaseContext.SaveChangesAsync();

            return tag;
        }

        public async Task<Tag> DeleteTag(Tag tag)
        {
            _databaseContext.Tags.Remove(tag);
            await _databaseContext.SaveChangesAsync();

            return tag;
        }

    }
}