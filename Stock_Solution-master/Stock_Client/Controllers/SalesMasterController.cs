
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stock_Client.Models;
using Stock_DataAccess.Models;
using Stock_DataAccess.Repositories;
//using Stock_DataAccess.Repositories;
using Stock_DataAccess.ViewModel;
using System.Diagnostics;

namespace Stock_Client.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering; 
    using Stock_DataAccess.Models;
    using Stock_DataAccess.Repositories;
    using Stock_DataAccess.ViewModel;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net.NetworkInformation;

    namespace Stock_Client.Controllers
    {
        public class SalesMasterController : Controller
        {
            private readonly ILogger<HomeController> _logger;
            private readonly IUnitofWork _unitofWork;
            private readonly StockModel _context;

            public SalesMasterController(ILogger<HomeController> logger)
            {
                _logger = logger;
            }

            string baseUri = "https://localhost:7065/api/Sales/GetInitialData";

            private List<SalesMasterVM> GetAllSalesInfo()
            {
                List<SalesMasterVM> list = new List<SalesMasterVM>();
                using (var client = new HttpClient())
                {
                    try
                    {
                        var result = client.GetAsync(baseUri).Result;
                        if (result.IsSuccessStatusCode)
                        {
                            list = result.Content.ReadFromJsonAsync<List<SalesMasterVM>>().Result;
                        }
                        else
                        {
                            ModelState.AddModelError("", "Retrieve failed");
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                }
                return list;
            }

            // GET: Sales/Index
            public ActionResult Index()
            {
                return View(GetAllSalesInfo());
            }

            public IActionResult SalesDetails()
            {
                return View();
            }

            public IActionResult SalesList()
            {
                return View();
            }

            public IActionResult PosDetail()
            {
                return View();
            }

            public IActionResult SalesReturnList()
            {
                return View();
            }

            public IActionResult CreateSalesReturn()
            {
                return View();
            }

            // GET: Sales/AddSales
            public IActionResult AddSales()
            {
                SalesMasterVMS salesmaster = new SalesMasterVMS();

                // Add initial empty detail row
                salesmaster.SalesDetails.Add(
                    new SalesDetailsVM
                    {
                        Id = 1,
                        UnitQty = 1,
                        UnitPrice = 0,
                        Discount = 0,
                        Tax = 0,
                        Subtotal = 0
                    });

                // Populate dropdowns
                ViewBag.CustomerID = new SelectList(new BusinessPartnerController().GetBusinessPartner(), "Id", "Name");
                ViewBag.SupplierID = new SelectList(new SupplierController().GetSuppliers(), "Id", "Name");
                ViewBag.ProductId = new SelectList(new ProductController().GetProducts(), "Id", "Name");
                ViewBag.PaymodeID = new SelectList(new PaymentMethodController().GetPaymentMethod(), "Id", "Name");
                ViewBag.VoucherTypeID = new SelectList(new VoucherTypeController().GetVoucherType(), "Id", "VoucharName");

                return View(salesmaster);
            }

            // POST: Sales/AddSales - Save Sales
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> SaveSales(SalesMasterVMS salesmaster)
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        // Repopulate dropdowns if validation fails
                        ViewBag.CustomerID = new SelectList(new BusinessPartnerController().GetBusinessPartner(), "Id", "Name");
                        ViewBag.SupplierID = new SelectList(new SupplierController().GetSuppliers(), "Id", "Name");
                        ViewBag.ProductId = new SelectList(new ProductController().GetProducts(), "Id", "Name");
                        ViewBag.PaymodeID = new SelectList(new PaymentMethodController().GetPaymentMethod(), "Id", "Name");
                        ViewBag.VoucherTypeID = new SelectList(new VoucherTypeController().GetVoucherType(), "Id", "VoucharName");

                        TempData["Error"] = "Please fill all required fields correctly.";
                        return View("AddSales", salesmaster);
                    }

                    // Validate that at least one product is added
                    if (salesmaster.SalesDetails == null || !salesmaster.SalesDetails.Any() ||
                        salesmaster.SalesDetails.All(d => d.ProductId == 0 || d.ProductId == null))
                    {
                        TempData["Error"] = "Please add at least one product to the sale.";

                        // Repopulate dropdowns
                        ViewBag.CustomerID = new SelectList(new BusinessPartnerController().GetBusinessPartner(), "Id", "Name");
                        ViewBag.SupplierID = new SelectList(new SupplierController().GetSuppliers(), "Id", "Name");
                        ViewBag.ProductId = new SelectList(new ProductController().GetProducts(), "Id", "Name");
                        ViewBag.PaymodeID = new SelectList(new PaymentMethodController().GetPaymentMethod(), "Id", "Name");
                        ViewBag.VoucherTypeID = new SelectList(new VoucherTypeController().GetVoucherType(), "Id", "VoucharName");

                        return View("AddSales", salesmaster);
                    }

                    using (var client = new HttpClient())
                    {
                        string saveUri = "https://localhost:7065/api/SaveSalesMaster";

                        // Set the created date and other meta data
                        salesmaster.CreatedDate = DateTime.Now; 

                        // Calculate totals if not already calculated
                        if (salesmaster.GrandTotal == 0)
                        {
                            decimal subtotal = 0;
                            foreach (var detail in salesmaster.SalesDetails)
                            {
                                detail.Subtotal = detail.UnitQty * detail.UnitPrice;
                                // Apply discount and tax
                                if (detail.Discount > 0)
                                {
                                    detail.Subtotal = detail.Subtotal - (detail.Subtotal * (detail.Discount / 100));
                                }
                                if (detail.Tax > 0)
                                {
                                    detail.Subtotal = detail.Subtotal + (detail.Subtotal * (detail.Tax / 100));
                                }
                                subtotal += detail.Subtotal;
                            }

                            // Calculate order level tax and discount
                            decimal orderTaxAmount = subtotal * (salesmaster.OrderTax / 100);
                            decimal orderDiscountAmount = subtotal * (salesmaster.Discount / 100);
                            salesmaster.GrandTotal = subtotal + orderTaxAmount - orderDiscountAmount + salesmaster.Shipping;
                        }

                        var result = await client.PostAsJsonAsync(saveUri, salesmaster);

                        if (result.IsSuccessStatusCode)
                        {
                            var response = await result.Content.ReadFromJsonAsync<ApiResponse>();
                            if (response != null && response.Success)
                            {
                                TempData["Success"] = $"Sales saved successfully! Invoice No: {response.InvoiceNo ?? "N/A"}";
                                return RedirectToAction("Index");
                            }
                            else
                            {
                                TempData["Error"] = response?.Message ?? "Failed to save sales.";
                            }
                        }
                        else
                        {
                            var errorContent = await result.Content.ReadAsStringAsync();
                            TempData["Error"] = $"Failed to save sales: {errorContent}";
                            _logger.LogError($"SaveSales API Error: {errorContent}");
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "HTTP error while saving sales");
                    TempData["Error"] = "Network error: Unable to connect to the server.";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving sales");
                    TempData["Error"] = $"An error occurred while saving: {ex.Message}";
                }

                // If we reach here, something went wrong - repopulate dropdowns and return view
                ViewBag.CustomerID = new SelectList(new BusinessPartnerController().GetBusinessPartner(), "Id", "Name");
                ViewBag.SupplierID = new SelectList(new SupplierController().GetSuppliers(), "Id", "Name");
                ViewBag.ProductId = new SelectList(new ProductController().GetProducts(), "Id", "Name");
                ViewBag.PaymodeID = new SelectList(new PaymentMethodController().GetPaymentMethod(), "Id", "Name");
                ViewBag.VoucherTypeID = new SelectList(new VoucherTypeController().GetVoucherType(), "Id", "VoucharName");

                return View("AddSales", salesmaster);
            }

            // Alternative: Update AddSales to handle both GET and POST
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> AddSales(SalesMasterVMS salesmaster)
            {
                // This method can be used if you want to keep the name AddSales for POST
                // Or you can redirect to SaveSales
                return await SaveSales(salesmaster);
            }

            [HttpGet]
            public async Task<IActionResult> GetProductsBySearch(string searchTerm)
            {
                List<ProductVM> products = new List<ProductVM>();
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = $"https://localhost:7065/api/Sales/SearchProducts?searchTerm={searchTerm}";
                        var result = await client.GetAsync(baseUri);
                        if (result.IsSuccessStatusCode)
                        {
                            products = await result.Content.ReadFromJsonAsync<List<ProductVM>>();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error searching products");
                    }
                }
                return Json(products);
            }

            // GET: Sales/GetProducts
            [HttpGet]
            public async Task<IActionResult> GetProducts()
            {
                List<ProductVM> products = new List<ProductVM>();
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = "https://localhost:7065/api/Product/GetAll";
                        var result = await client.GetAsync(baseUri);
                        if (result.IsSuccessStatusCode)
                        {
                            products = await result.Content.ReadFromJsonAsync<List<ProductVM>>();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error getting products");
                    }
                }
                return Json(products);
            }

            // GET: Sales/GetProductById
            [HttpGet]
            public async Task<IActionResult> GetProductById(int id)
            {
                ProductVM product = null;
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = $"https://localhost:7065/api/Sales/GetProduct/{id}";
                        var result = await client.GetAsync(baseUri);
                        if (result.IsSuccessStatusCode)
                        {
                            product = await result.Content.ReadFromJsonAsync<ProductVM>();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error getting product");
                    }
                }
                return Json(product);
            }

            // GET: Sales/GetCustomers
            [HttpGet]
            public async Task<IActionResult> GetCustomers()
            {
                List<BusinessPartnerVM> customers = new List<BusinessPartnerVM>();
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = "https://localhost:7065/api/Sales/GetCustomers";
                        var result = await client.GetAsync(baseUri);
                        if (result.IsSuccessStatusCode)
                        {
                            customers = await result.Content.ReadFromJsonAsync<List<BusinessPartnerVM>>();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error getting customers");
                    }
                }
                return Json(customers);
            }

            // POST: Sales/SaveCustomer
            [HttpPost]
            public async Task<IActionResult> SaveCustomer([FromBody] BusinessPartnerVM customer)
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = "https://localhost:7065/api/Sales/SaveCustomer";
                        var result = await client.PostAsJsonAsync(baseUri, customer);
                        if (result.IsSuccessStatusCode)
                        {
                            var response = await result.Content.ReadFromJsonAsync<ApiResponse>();
                            return Json(new { success = true, message = response?.Message ?? "Customer saved successfully", data = response?.Data });
                        }
                        else
                        {
                            var errorContent = await result.Content.ReadAsStringAsync();
                            return Json(new { success = false, message = $"Failed to save customer: {errorContent}" });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error saving customer");
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }

            // GET: Sales/GetInvoiceNumber
            [HttpGet]
            public async Task<IActionResult> GetInvoiceNumber()
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        string baseUri = "https://localhost:7065/api/Sales/GetNextInvoiceNumber";
                        var result = await client.GetAsync(baseUri);
                        if (result.IsSuccessStatusCode)
                        {
                            var invoiceNo = await result.Content.ReadAsStringAsync();
                            return Json(new { success = true, invoiceNo = invoiceNo });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error getting invoice number");
                    }
                }
                return Json(new { success = false, message = "Failed to get invoice number" });
            }

            public IActionResult SalesReport()
            {
                return View();
            }
        } 
    }
}