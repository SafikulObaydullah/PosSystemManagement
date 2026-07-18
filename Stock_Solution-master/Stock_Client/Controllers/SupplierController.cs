using Microsoft.AspNetCore.Mvc;
using Stock_DataAccess.ViewModel;

namespace Stock_Client.Controllers
{
    public class SupplierController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
        public List<BusinessPartnerVM> GetSuppliers()
        {
            List<BusinessPartnerVM> list = new List<BusinessPartnerVM>();
            using (var client = new HttpClient())
            {
                try
                {
                    string baseUri = "https://localhost:7065/api/Supplier/GetAll";
                    var result = client.GetAsync(baseUri).Result;
                    if (result.IsSuccessStatusCode)
                    {
                        list = result.Content.ReadFromJsonAsync<List<BusinessPartnerVM>>().Result;
                    }
                }
                catch (Exception ex)
                {
                    // Log error
                }
            }
            return list.OrderBy(e => e.Name).ToList();
        }
    }
}
