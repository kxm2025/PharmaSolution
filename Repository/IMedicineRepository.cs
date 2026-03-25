public interface IMedicineRepository
{
    List<Medicine> GetAll();
    void Add(Medicine medicine);
    void SaveAll(List<Medicine> medicines);
}
