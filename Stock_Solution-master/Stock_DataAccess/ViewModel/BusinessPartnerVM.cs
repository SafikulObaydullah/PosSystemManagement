using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Stock_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_DataAccess.ViewModel
{
    public class SalesMasterVMS
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int SupplierId { get; set; }
        public int PaymodeID { get; set; }
        public int VoucherTypeID { get; set; }
        public DateTime SalesDate { get; set; }
        public string InvoiceNo { get; set; }
        public decimal OrderTax { get; set; }
        public decimal Discount { get; set; }
        public decimal Shipping { get; set; }
        public decimal GrandTotal { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<SalesDetailsVM> SalesDetails { get; set; } = new List<SalesDetailsVM>();
    }

    public class SalesDetailsVM
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Subtotal { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string ImageUrl { get; set; }
    }

    //public class BusinessPartnerVM
    //{
    //    public int? Id { get; set; }
    //    public string Name { get; set; }
    //    public string Email { get; set; }
    //    public string Phone { get; set; }
    //    public string Address { get; set; }
    //    public int inBranchsId { get; set; }
    //    public int insId { get; set; }
    //}

    public class ProductVMS
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public string ImageUrl { get; set; }
        public int inBranchsId { get; set; }
        public int insId { get; set; }
    }

    //public class PaymentMethodVM
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //}

    //public class VoucherTypeVM
    //{
    //    public int Id { get; set; }
    //    public string VoucharName { get; set; }
    //}
    public class BusinessPartnerVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; } = "Dhaka";
        public string? ContactNo { get; set; }
        [DataType(DataType.Date)]
        public DateTime ContactDate { get; set; } = DateTime.Now;
        public string? ContactPerson { get; set; } = "p";
        public int EntryBy { get; set; } = 1;
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string Mobile { get; set; } = "";
        public int SubDistrictID { get; set; } = 2;
        public int insId { get; set; } = 2;
        public string InsttituteName { get; set; }
        public int inBranchsId { get; set; } = 3;
        public string InstituteBranchName { get; set; }
    }
    public class ExpenseVM
    { 
        public int Id { get; set; }
        public DateTime ExpenceDate { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public double Amount { get; set; }
        public string Payment { get; set; }
        public string Notes { get; set; }
    }
    public class StudentViewModel
    {
        public List<Student> students = new List<Student>();
    }
}
