public class SaleRecordRepository : ISaleRecordRepository
{
    private readonly string _filePath = "sales.json";

    public List<SaleRecord> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<SaleRecord>();
        var json = File.ReadAllText(_filePath);
        return System.Text.Json.JsonSerializer.Deserialize<List<SaleRecord>>(json) ?? new List<SaleRecord>();
    }

    public void Add(SaleRecord saleRecord)
    {
        var sales = GetAll();
        sales.Add(saleRecord);
        var json = System.Text.Json.JsonSerializer.Serialize(sales);
        File.WriteAllText(_filePath, json);
    }

    public void AddRange(List<SaleRecord> saleRecords)
    {
        var sales = GetAll();
        sales.AddRange(saleRecords);
        var json = System.Text.Json.JsonSerializer.Serialize(sales);
        File.WriteAllText(_filePath, json);
    }
}
