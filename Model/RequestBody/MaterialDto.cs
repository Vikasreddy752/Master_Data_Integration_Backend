using WinITTask.Exceptions;

namespace WinITTask.Model.RequestBody
{
    public class MaterialDto
    {
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? ArabicDescription { get; set; }
        public string? SalesOrgCode { get; set; }
        public string? BaseUom { get; set; }
        public string? BrandCode { get; set; }
        public string? BrandName { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public string? IsActive { get; set; }
        public bool IsBatchEnabled { get; set; }
        public string? BusinessType { get; set; }
        public string? BusinessTypeDescription { get; set; }
        public List<MaterialUom>? UomList { get; set; }
    }
}

