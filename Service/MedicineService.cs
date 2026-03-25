public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _repository;

    public MedicineService(IMedicineRepository repository)
    {
        _repository = repository;
    }

    public List<Medicine> GetAllMedicines() => _repository.GetAll();

    public void AddMedicine(Medicine medicine) => _repository.Add(medicine);

    public void AddMedicines(List<Medicine> medicines)
    {
        foreach (var med in medicines)
        {
            _repository.Add(med);
        }
    }
}
