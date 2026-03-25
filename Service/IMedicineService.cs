public interface IMedicineService
{

    List<Medicine> GetAllMedicines();
    void AddMedicines(List<Medicine> medicines);
    void AddMedicine(Medicine medicine);
}
