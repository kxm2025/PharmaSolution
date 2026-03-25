public interface ISaleRecordService
{
    List<SaleRecord> GetAllSales();
    void AddSales(List<SaleRecord> sales);
}
