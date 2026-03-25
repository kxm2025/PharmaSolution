public class MedicineRepository : IMedicineRepository
{
    private readonly string _filePath = "medicines.json";

    public List<Medicine> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Medicine>();
        var json = File.ReadAllText(_filePath);
        return System.Text.Json.JsonSerializer.Deserialize<List<Medicine>>(json) ?? new List<Medicine>();
    }

    public void Add(Medicine medicine)
    {
        var medicines = GetAll();
        medicines.Add(medicine);
        SaveAll(medicines);
    }

    public void SaveAll(List<Medicine> medicines)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(medicines);
        File.WriteAllText(_filePath, json);
    }
}
