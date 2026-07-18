using Stock_DataAccess.Models;
using Stock_DataAccess.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_DataAccess.Repositories
{
    public interface ISupplierRepository : IBaseRepository<Supplier>
    {
        List<SupplierVM> GetSupplier();
    }
    public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
    {
        private readonly StockModel _context;

        public SupplierRepository(StockModel context) : base(context)
        {
            _context = context;
        }

        public List<SupplierVM> GetSupplier()
        {
            var query = (from s in _context.Suppliers
                         select new SupplierVM
                         {
                             Id = s.Id,
                             SupplierName = s.SupplierName,
                             Email = s.Email,
                             Phone = s.Phone,
                             CountryId = s.CountryId,
                             CityId = s.CityId,
                             Address = s.Address,
                             Description = s.Description,
                             IsActive = s.IsActive,
                             CreatedDate = s.CreatedDate,
                             CreatedBy = s.CreatedBy,
                             UpdatedDate = s.UpdatedDate,
                             UpdatedBy = s.UpdatedBy
                         }).ToList();

            return query;
        }
    }
}
