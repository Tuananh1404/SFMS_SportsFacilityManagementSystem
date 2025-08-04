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
    public class BannerImgRepository : GenericRepository<BannerImg>, IBannerImgRepository
    {
        public BannerImgRepository(SFMSDbContext context) : base(context) { }

        public async Task<List<BannerImg>> GetImagesByBannerIdAsync(Guid bannerId)
        {
            return await _context.BannerImgs
                .Where(img => img.BannerId == bannerId)
                .ToListAsync();
        }

    }
}
