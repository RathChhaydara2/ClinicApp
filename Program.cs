
ClinicContext db = new ClinicContext();
db.Database.EnsureCreated();

Operation operation  = new Operation();
operation.AddPatientSampleData();
operation.AddDoctorSampleData();
operation.AddMedicineSampleData();

System.Console.WriteLine("Success");
Console.ReadLine();