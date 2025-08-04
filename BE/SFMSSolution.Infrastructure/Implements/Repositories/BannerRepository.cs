using Microsoft.EntityFrameworkCore;
using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Database.AppDbContext;
using SFMSSolution.Infrastructure.Implements.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Repositories
{
    public class BannerRepository : GenericRepository<Banner>, IBannerRepository
    {
        public BannerRepository(SFMSDbContext context) : base(context) { }



        public async Task<Banner?> GetBannerByIdAsync(Guid id)
        {
            return await _context.Banners
                .Include(b => b.Images)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Banner>> SearchBannersByTitleAsync(string title, int pageNumber = 1, int pageSize = 10)
        {
            var lowerTitle = title.ToLower();

            var query = _context.Banners
                .Where(b => b.Title.ToLower().Contains(lowerTitle));

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountBannersByTitleAsync(string title)
        {
            var lowerTitle = title.ToLower();

            return await _context.Banners
                .Where(b => b.Title.ToLower().Contains(lowerTitle))
                .CountAsync();
        }

        public async Task<List<Banner>> GetBannersByOwnerIdAsync(Guid ownerId)
        {
            return await _context.Banners
                .Where(b => b.OwnerId == ownerId)
                .Include(b => b.Images)
                .ToListAsync();
        }
        public async Task<IEnumerable<Banner>> GetAllWithImagesAsync()
        {
            return await _context.Banners
                .Include(b => b.Images) // 👈 ensure Images được nạp
                .ToListAsync();
        }
    }
}
