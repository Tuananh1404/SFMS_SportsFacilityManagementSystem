using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Interfaces
{
    public interface IBannerRepository : IGenericRepository<Banner>
    {
        Task<Banner?> GetBannerByIdAsync(Guid id);
        Task<List<Banner>> SearchBannersByTitleAsync(string title, int pageNumber = 1, int pageSize = 10);
        Task<int> CountBannersByTitleAsync(string title);
        Task<List<Banner>> GetBannersByOwnerIdAsync(Guid ownerId);
        Task<IEnumerable<Banner>> GetAllWithImagesAsync();
    }
}
