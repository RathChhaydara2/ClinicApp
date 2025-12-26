using System.Runtime.InteropServices.Java;

public class Operation
{
    private ClinicContext db = new ClinicContext();
    private string[] Doctors = { "Dr.Smith", "Dr.Johnson", "Dr.Williams", "Dr.Brown" };
    private string[] Patients = { "Dara", "Sovann", "Thida", "David", "Chenda" };
    private string[] Medicines = { "Paracetamol", "Ibuprofen", "Aspirin", "Amoxicillin" };
    private Random random = new Random();
    public void AddDoctorSampleData()
    {
        for (int i = 1; i <= 10; i++)
        {
            Doctor doctor = new Doctor();
            doctor.Name = "Doctor-" + Doctors[random.Next(Doctors.Length)];
            doctor.DoctorId = random.Next(1000,9999);
            doctor.Specialty = "Specialty " + random.Next(1, 5);
            db.Doctors.Add(doctor);
            db.SaveChanges();
        }
        
    }
    public void AddPatientSampleData()
    {
        for (int i = 1; i <= 10; i++)
        {
            Patient patient = new Patient();
            patient.Name = "Patient " + i;
            patient.PatientId = random.Next(1000,9999);
            patient.Age = random.Next(1,100);
            db.Patients.Add(patient);
            db.SaveChanges();
        }
    }
    public void AddMedicineSampleData()
    {
        string[] medicineNames = { "Paracetamol", "Ibuprofen", "Aspirin", "Amoxicillin", "Metformin" };
        for (int i = 1; i <= 9; i++)
        {
            MedicineStock medicine = new MedicineStock();
            medicine.MedicineName = medicineNames[i - 1];
            medicine.MedicineStockId = random.Next(1000, 9999);
            medicine.Qty = random.Next(1, 100);
            medicine.UnitPrice = random.Next(10, 500);
            db.MedicineStocks.Add(medicine);
            db.SaveChanges();
        }
    }
}
