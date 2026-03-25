public class SaleRecordService : ISaleRecordService
{
    private readonly ISaleRecordRepository _repository;

    public SaleRecordService(ISaleRecordRepository repository)
    {
        _repository = repository;
    }

    public List<SaleRecord> GetAllSales() => _repository.GetAll();


    public void AddSales(List<SaleRecord> sales)
    {
        _repository.AddRange(sales);
    }
}
