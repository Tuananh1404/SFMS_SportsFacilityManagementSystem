using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Interfaces
{
    public interface IBannerImgRepository : IGenericRepository<BannerImg>
    {
        Task<List<BannerImg>> GetImagesByBannerIdAsync(Guid bannerId);
    }
}
