public interface ISaleRecordRepository
{
    List<SaleRecord> GetAll();
    void Add(SaleRecord saleRecord);
    void AddRange(List<SaleRecord> saleRecords);
}
