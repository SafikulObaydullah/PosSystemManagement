using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stock_API.Utility;
using Stock_API.ViewModels;
using Stock_DataAccess.Models;
using Stock_DataAccess.Repositories;
using Stock_DataAccess.ViewModel;
using System.Dynamic;

namespace POS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("POS")]
    public class SupplierController : ControllerBase
    {
        private IUnitofWork _unitofWork;
        private ModelsMessage modelsMessage;
        private readonly UserManager<ApplicationUser> _userManager;

        public SupplierController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }

        // GET: api/Supplier
        [HttpGet]
        public IEnumerable<SupplierVM> GetAll()
        {
            List<SupplierVM> all = new List<SupplierVM>();
            try
            {
                all = _unitofWork.SupplierRepository.GetSupplier().ToList();
            }
            catch (Exception)
            {
                all = new List<SupplierVM>();
            }
            return all;
        }

        // GET: api/Supplier/GetByID
        [HttpGet("GetByID")]
        public IEnumerable<Supplier> GetByID(int Id)
        {
            List<Supplier> all = new List<Supplier>();
            try
            {
                all = _unitofWork.SupplierRepository.GetByID(t => t.Id.Equals(Id)).ToList();
            }
            catch (Exception)
            {
                all = new List<Supplier>();
            }
            return all;
        }

        // GET: api/Supplier/GetSupplierById/{id}
        [HttpGet("GetSupplierById/{id}")]
        public IActionResult GetSupplierById(int id)
        {
            try
            {
                var supplier = _unitofWork.SupplierRepository
                    .GetByID(t => t.Id.Equals(id))
                    .FirstOrDefault();

                if (supplier == null)
                    return NotFound(new { Message = "Supplier not found" });

                return Ok(supplier);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // GET: api/Supplier/Search
        [HttpGet("Search")]
        public IActionResult Search(string term)
        {
            var suppliers = _unitofWork.SupplierRepository.GetSupplier();

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.ToLower();

                suppliers = suppliers.Where(s =>
                    (!string.IsNullOrEmpty(s.SupplierName) && s.SupplierName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.Email) && s.Email.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.Phone) && s.Phone.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.Address) && s.Address.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.Description) && s.Description.ToLower().Contains(term))
                ).ToList();
            }

            return Ok(suppliers);
        }

        // GET: api/Supplier/GetSuppliersByCountry
        [HttpGet("GetSuppliersByCountry")]
        public IActionResult GetSuppliersByCountry(int countryId)
        {
            try
            {
                var suppliers = _unitofWork.SupplierRepository
                    .GetSupplier()
                    .Where(s => s.CountryId == countryId)
                    .ToList();

                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // GET: api/Supplier/GetSuppliersByCity
        [HttpGet("GetSuppliersByCity")]
        public IActionResult GetSuppliersByCity(int cityId)
        {
            try
            {
                var suppliers = _unitofWork.SupplierRepository
                    .GetSupplier()
                    .Where(s => s.CityId == cityId)
                    .ToList();

                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // POST: api/Supplier/SaveSupplier
        [HttpPost("SaveSupplier")]
        public IActionResult SaveSupplier(SupplierVM entity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Supplier obj = new Supplier()
            {
                SupplierName = entity.SupplierName,
                Email = entity.Email,
                Phone = entity.Phone,
                CountryId = entity.CountryId.HasValue ? entity.CountryId.Value :0,
                CityId = entity.CityId.HasValue ? entity.CityId.Value : 0,
                Address = entity.Address,
                Description = entity.Description,
                IsActive = entity.IsActive ?? true,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = entity.CreatedBy ?? "Admin",
                UpdatedDate = DateTime.UtcNow,
                UpdatedBy = entity.UpdatedBy ?? "Admin"
            };

            try
            {
                _unitofWork.SupplierRepository.Add(obj);
                var m = _unitofWork.Save();
                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        Data = obj,
                        result = m,
                        Message = "Supplier saved successfully",
                        Id = obj.Id
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // POST: api/Supplier/SaveSuppliers (Bulk Save)
        [HttpPost("SaveSuppliers")]
        public IActionResult SaveSuppliers(List<SupplierVM> entities)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            List<Supplier> suppliers = new List<Supplier>();
            foreach (var entity in entities)
            {
                Supplier obj = new Supplier()
                {
                    SupplierName = entity.SupplierName,
                    Email = entity.Email,
                    Phone = entity.Phone,
                    CountryId = entity.CountryId.HasValue ? entity.CountryId.Value : 0,
                    CityId = entity.CityId.HasValue ? entity.CityId.Value : 0,
                    Address = entity.Address,
                    Description = entity.Description,
                    IsActive = entity.IsActive ?? true,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = entity.CreatedBy ?? "Admin",
                    UpdatedDate = DateTime.UtcNow,
                    UpdatedBy = entity.UpdatedBy ?? "Admin"
                };
                suppliers.Add(obj);
            }

            try
            {
                //_unitofWork.SupplierRepository.AddRange(suppliers);
                var m = _unitofWork.Save();
                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        Data = suppliers,
                        result = m,
                        Message = "Suppliers saved successfully",
                        Count = suppliers.Count
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // PUT: api/Supplier/UpdateSupplier
        [HttpPut("UpdateSupplier")]
        public IActionResult UpdateSupplier(SupplierVM supplierVM)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var data = _unitofWork.SupplierRepository
                .GetByID(t => t.Id.Equals(supplierVM.Id))
                .FirstOrDefault();

            if (data == null)
                return NotFound(new { Message = "Supplier not found" });

            // Update fields
            data.SupplierName = supplierVM.SupplierName;
            data.Email = supplierVM.Email;
            data.Phone = supplierVM.Phone;
            data.CountryId = supplierVM.CountryId.HasValue ? supplierVM.CountryId.Value : 0;
            data.CityId = supplierVM.CityId.HasValue ? supplierVM.CityId.Value : 0;
            data.Address = supplierVM.Address;
            data.Description = supplierVM.Description;
            data.IsActive = supplierVM.IsActive ?? true;
            data.UpdatedDate = DateTime.UtcNow;
            data.UpdatedBy = supplierVM.UpdatedBy ?? "Admin";

            try
            {
                _unitofWork.SupplierRepository.Update(data);
                var m = _unitofWork.Save();
                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        Data = data,
                        result = m,
                        Message = "Supplier updated successfully"
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // DELETE: api/Supplier/DeleteSupplier?id=1
        [HttpDelete("DeleteSupplier")]
        public IActionResult DeleteSupplier(int id)
        {
            try
            {
                var supplier = _unitofWork.SupplierRepository
                    .GetByID(t => t.Id.Equals(id))
                    .FirstOrDefault();

                if (supplier == null)
                    return NotFound(new { Message = "Supplier not found" });

                // Soft delete - mark as inactive
                supplier.IsActive = false;
                supplier.UpdatedDate = DateTime.UtcNow;
                supplier.UpdatedBy = "Admin";

                _unitofWork.SupplierRepository.Update(supplier);
                var m = _unitofWork.Save();

                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        result = m,
                        Message = "Supplier deleted successfully"
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // DELETE: api/Supplier/HardDeleteSupplier?id=1
        [HttpDelete("HardDeleteSupplier")]
        public IActionResult HardDeleteSupplier(int id)
        {
            try
            {
                _unitofWork.SupplierRepository.DeletebyID(t => t.Id.Equals(id));
                var m = _unitofWork.Save();
                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        result = m,
                        Message = "Supplier permanently deleted"
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // DELETE: api/Supplier/DeleteRange
        [HttpDelete("DeleteRange")]
        public IActionResult DeleteRange([FromBody] List<int> ids)
        {
            try
            {
                var suppliers = _unitofWork.SupplierRepository
                    .GetByID(t => ids.Contains(t.Id))
                    .ToList();

                if (suppliers.Count == 0)
                    return NotFound(new { Message = "No suppliers found to delete" });

                // Soft delete - mark as inactive
                foreach (var supplier in suppliers)
                {
                    supplier.IsActive = false;
                    supplier.UpdatedDate = DateTime.UtcNow;
                    supplier.UpdatedBy = "Admin";
                }

                _unitofWork.SupplierRepository.UpdateRange(suppliers);
                var m = _unitofWork.Save();

                if (m.IsSuccess)
                {
                    return Ok(new
                    {
                        result = m,
                        Message = $"{suppliers.Count} suppliers deleted successfully"
                    });
                }
                else
                {
                    return Problem(m.Message);
                }
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // GET: api/Supplier/GetInitialSupplierData
        [HttpGet("GetInitialSupplierData")]
        public JsonResult GetInitialSupplierData()
        {
            dynamic result = new ExpandoObject();
            try
            {
                //result.countries = _unitofWork.CountryRepository.GetAll(null, null).ToList();
                //result.cities = _unitofWork.CityRepository.GetAll(null, null).ToList();
                result.suppliers = _unitofWork.SupplierRepository.GetSupplier().ToList();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Failed", ex.Message);
            }
            return Json(result);
        }

        // GET: api/Supplier/GetSupplierCount
        [HttpGet("GetSupplierCount")]
        public IActionResult GetSupplierCount()
        {
            try
            {
                var count = _unitofWork.SupplierRepository.GetSupplier().Count();
                return Ok(new { Count = count });
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // GET: api/Supplier/GetActiveSuppliers
        [HttpGet("GetActiveSuppliers")]
        public IActionResult GetActiveSuppliers()
        {
            try
            {
                var suppliers = _unitofWork.SupplierRepository
                    .GetSupplier()
                    .Where(s => s.IsActive == true)
                    .ToList();

                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        // GET: api/Supplier/ExportSuppliers
        [HttpGet("ExportSuppliers")]
        public IActionResult ExportSuppliers()
        {
            try
            {
                var suppliers = _unitofWork.SupplierRepository.GetSupplier().ToList();
                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [NonAction]
        public virtual JsonResult Json(object? data)
        {
            return new JsonResult(data);
        }
    }
}