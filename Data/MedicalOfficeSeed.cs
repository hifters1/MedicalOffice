using MedicalOffice.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;

namespace MedicalOffice.Data
{
	public static class MedicalOfficeSeed
	{

		/// <summary>
		///Prepares the database and seeds data
		/// </summary>	
		/// <param name="serviceProvider">DI Container</param>
		/// <param name="DeleteDatabase">Delete the database and start from scratch</param>
		/// <param name="UseMigrations">Use Migrations or EnsureCreated</param>
		/// <param name="SeedSampleData">Add optional data</param>
		public static void Initialize(IServiceProvider serviceProvider,
			bool DeleteDatabase = false, bool UseMigrations = true, bool SeedSampleData = true)
		{
			using (var context = new MedicalOfficeDbContext(
				serviceProvider.GetRequiredService<DbContextOptions<MedicalOfficeDbContext>>()))
			{
				// Refresh the database as per the parameter options
				#region Prepare the database
				try
				{
					if (UseMigrations)
					{
						if (DeleteDatabase)
						{
							context.Database.EnsureDeleted();   // Delete the existing version
						}
						context.Database.Migrate();             // Apply all migrations
					}
					else
					{
						if (DeleteDatabase) 
						{
							context.Database.EnsureDeleted();  //Delete the existing version
							context.Database.EnsureCreated();  //Create and update as per model
						}
					}
				}
				catch (Exception ex)
				{
					Debug.WriteLine(ex.GetBaseException().Message);
				}
				#endregion

				// Seed data needed for production and during development
				#region  Seed required data
				try
				{
					// Add some medical trials
					if (!context.MedicalTrials.Any())
					{
						context.MedicalTrials.AddRange(
						 new MedicalTrial
						 {
							 TrialName = "UOT - Lukemia Treatment"
						 }, new MedicalTrial
						 {
							 TrialName = "HyGIeaCare Center -  Microbiome Analysis of Constipated Versus Non-constipation Patients"
						 }, new MedicalTrial
						 {
							 TrialName = "Sunnybrook -  Trial of BNT162b2 versus mRNA-1273 COVID-19 Vaccine Boosters in Chronic Kidney Disease and Dialysis Patients With Poor Humoral Response following COVID-19 Vaccination"
						 }, new MedicalTrial
						 {
							 TrialName = "Altimmune -  Evaluate the Effect of Position and Duration on the Safety and Immunogenicity of Intranasal AdCOVID Administration"
						 }, new MedicalTrial
						 {
							 TrialName = "TUK - Hair Loss Treatment"
						 });
						context.SaveChanges();
					}

					// Conditions - Add medical conditions 
					if (!context.Conditions.Any())
					{
						string[] conditions = new string[] { "Asthma", "Cancer", "Cardiac disease", "Diabetes", "Hypertension", "Eating disorder", "Circulation problems", "Bleeding disorder", "Thyriod problem", "Liver disease", "Measels", "Mumps" };

						foreach (string condition in conditions)
						{
							Condition c = new Condition
							{
								ConditionName = condition
							};
							context.Conditions.Add(c);
						}
						context.SaveChanges();
					}

					// Specialties - Add doctor specialties 
					if (!context.Specialties.Any())
					{
						string[] specialties = new string[] { "Internal medicine", "Pediatrics", "Emergency Medicine", "Family medicine", "Neurology", "Anesthesiology", "Phychaitry", "Radiology", "Obstetrics and Gynaecology", "Physical Therapy","Pathology","Cardiology","Dermatology","Orthopedics","Urology","Oncology", "Surgery" };

						foreach (string s in specialties)
						{
							Specialty sp = new Specialty
							{
								SpecialtyName = s
							};
							context.Specialties.Add(sp);
						}
						context.SaveChanges();
					}

				}
				catch (Exception ex)
				{
					Debug.WriteLine(ex.GetBaseException().Message);
				}
				#endregion

				// Seed meaningless data for development
				#region Seed sample data for testing

				if (SeedSampleData)
				{
					Random random = new Random();

					// Seed some doctor and patient data
					try
					{
						// Seed Doctor data
						// Seed a few specific doctors and patients first,
						// random entries will be generated later
						// Doctors need to be created before patients due to constraints
						if (!context.Doctors.Any())
						{
							context.Doctors.AddRange(
							new Doctor
							{
								FirstName = "Gregory",
								MiddleName = "A",
								LastName = "House"
							},
							new Doctor
							{
								FirstName = "Doogie",
								MiddleName = "R",
								LastName = "Houser"
							},
							new Doctor
							{
								FirstName = "Charles",
								LastName = "Xavier"
							});
							context.SaveChanges();
						}
						// Seed Patients
						if (!context.Patients.Any())
						{
							context.Patients.AddRange(
								new Patient
								{
									FirstName = "Fred",
									MiddleName = "Reginald",
									LastName = "Flintstone",
									Insurance = "1231231234",
									DoB = DateTime.Parse("1955-09-01"),
									ExpVisitsYr = 6,
									Phone = "9055551212",
									EMail = "fflintstone@outlook.com",
									MedicalTrialId = context.MedicalTrials.FirstOrDefault(d => d.TrialName.Contains("UOT")).Id,
									DoctorId = context.Doctors.FirstOrDefault(d => d.FirstName == "Gregory" && d.LastName == "House").Id
								},
								new Patient
								{
									FirstName = "Wilma",
									MiddleName = "Jane",
									LastName = "Flintstone",
									Insurance = "1321321324",
									DoB = DateTime.Parse("1964-04-23"),
									ExpVisitsYr = 2,
									Phone = "9055551212",
									EMail = "wflintstone@outlook.com",
									DoctorId = context.Doctors.FirstOrDefault(d => d.FirstName == "Gregory" && d.LastName == "House").Id
								},
								new Patient
								{
									FirstName = "Barney",
									LastName = "Rubble",
									Insurance = "3213213214",
									DoB = DateTime.Parse("1964-02-22"),
									ExpVisitsYr = 2,
									Phone = "9055551213",
									EMail = "brubble@outlook.com",
									Coverage = Coverage.Insurance,
									MedicalTrialId = context.MedicalTrials.FirstOrDefault(d => d.TrialName.Contains("UOT")).Id,
									DoctorId = context.Doctors.FirstOrDefault(d => d.FirstName == "Doogie" && d.LastName == "Houser").Id
								},
								new Patient
								{
									FirstName = "Jane",
									MiddleName = "Samantha",
									LastName = "Doe",
									//Insurance = "4124124123",
									ExpVisitsYr = 2,
									Phone = "9055551234",
									EMail = "jdoe@outlook.com",
									Coverage = Coverage.OutOfProvince,
									DoctorId = context.Doctors.FirstOrDefault(d => d.FirstName == "Charles" && d.LastName == "Xavier").Id
								},
								new Patient
								{
									FirstName = "Betty",
									MiddleName = "Jean",
									LastName = "Rubble",
									Insurance = "6786789876",
									DoB = DateTime.Parse("1960-09-01"),
									ExpVisitsYr = 2,
									Phone = "9055556789",
									EMail = "bjrubble@outlook.com",
									Coverage = Coverage.Insurance,
									DoctorId = context.Doctors.FirstOrDefault(d => d.FirstName == "Charles" && d.LastName == "Xavier").Id
								}
								);
							context.SaveChanges();
						}

						// Seed some conditions to created patients
						if (!context.PatientConditions.Any())
						{
							context.PatientConditions.AddRange(
								new PatientCondition
								{
									ConditionId = context.Conditions.FirstOrDefault(c => c.ConditionName == "Cardiac disease").Id,
									PatientId = context.Patients.FirstOrDefault(p => p.LastName == "Flintstone" && p.FirstName == "Fred").Id
								},
								new PatientCondition
								{
									ConditionId = context.Conditions.FirstOrDefault(c => c.ConditionName == "Hypertension").Id,
									PatientId = context.Patients.FirstOrDefault(p => p.LastName == "Flintstone" && p.FirstName == "Fred").Id
								},
								new PatientCondition
								{
									ConditionId = context.Conditions.FirstOrDefault(c => c.ConditionName == "Diabetes").Id,
									PatientId = context.Patients.FirstOrDefault(p => p.LastName == "Flintstone" && p.FirstName == "Wilma").Id
								},
								new PatientCondition
								{
									ConditionId = context.Conditions.FirstOrDefault(c => c.ConditionName == "Mumps").Id,
									PatientId = context.Patients.FirstOrDefault(p => p.LastName == "Rubble" && p.FirstName == "Barney").Id
								});
							context.SaveChanges();
						}
					}
					catch (Exception ex)
					{
						Debug.WriteLine(ex.GetBaseException().Message);
					}
					try
					{
						//Add more Doctors
						if (context.Doctors.Count() < 4)
						{
							string[] firstNames = new string[] { "Woodstock", "Violet", "Charlie", "Lucy", "Linus", "Franklin", "Marcie", "Schroeder" };
							string[] lastNames = new string[] { "Hightower", "Broomspun", "Jones", "Bloggs", "Brown", "Smith", "Daniel" };

							//Loop through names and add more
							foreach (string lastName in lastNames)
							{
								foreach (string firstname in firstNames)
								{
									//Construct some details
									Doctor a = new Doctor()
									{
										FirstName = firstname,
										LastName = lastName,
										MiddleName = lastName[1].ToString().ToUpper(),
									};
									context.Doctors.Add(a);
								}
							}
							context.SaveChanges();
						}
						//So we can gererate random data, create collections of the primary keys
						int[] doctorIDs = context.Doctors.Select(a => a.Id).ToArray();
						int doctorIDCount = doctorIDs.Length;// Why does this help efficiency? If getting a value multiple times, it is better to store in a variable
						int[] medicalTrialIDs = context.MedicalTrials.Select(a => a.Id).ToArray();
						int medicalTrialIDCount = medicalTrialIDs.Length;

						//More Patients.  Now it gets more interesting because we
						//have Foreign Keys to worry about
						//and more complicated property values to generate
						if (context.Patients.Count() < 6)
						{
							string[] firstNames = new string[] { "Lyric", "Antoinette", "Kendal", "Vivian", "Ruth", "Jamison", "Emilia", "Natalee", "Yadiel", "Jakayla", "Lukas", "Moses", "Kyler", "Karla", "Chanel", "Tyler", "Camilla", "Quintin", "Braden", "Clarence" };
							string[] lastNames = new string[] { "Watts", "Randall", "Arias", "Weber", "Stone", "Carlson", "Robles", "Frederick", "Parker", "Morris", "Soto", "Bruce", "Orozco", "Boyer", "Burns", "Cobb", "Blankenship", "Houston", "Estes", "Atkins", "Miranda", "Zuniga", "Ward", "Mayo", "Costa", "Reeves", "Anthony", "Cook", "Krueger", "Crane", "Watts", "Little", "Henderson", "Bishop" };
							int firstNameCount = firstNames.Length;

							// Birthdate for randomly produced Patients 
							// We will subtract a random number of days from today
							DateTime startDOB = DateTime.Today;// More efficiency?
							int counter = 1; //Used to help add some Patients to Medical Trials

							foreach (string lastName in lastNames)
							{
								//Choose a random HashSet of 5 (Unique) first names
								HashSet<string> selectedFirstNames = new HashSet<string>();
								while (selectedFirstNames.Count() < 5)
								{
									selectedFirstNames.Add(firstNames[random.Next(firstNameCount)]);
								}

								foreach (string firstName in selectedFirstNames)
								{
									//Construct some Patient details
									Patient patient = new Patient()
									{
										FirstName = firstName,
										LastName = lastName,
										MiddleName = lastName[1].ToString().ToUpper(),
										Insurance = random.Next(2, 9).ToString() + random.Next(213214131, 989898989).ToString(),
										EMail = (firstName.Substring(0, 2) + lastName + random.Next(11, 111).ToString() + "@outlook.com").ToLower(),
										Phone = random.Next(2, 10).ToString() + random.Next(213214131, 989898989).ToString(),
										ExpVisitsYr = (byte)random.Next(2, 12),
										DoB = startDOB.AddDays(-random.Next(60, 34675)),
										DoctorId = doctorIDs[random.Next(doctorIDCount)]
									};
									if (counter % 3 == 0)//Every third Patient gets assigned to a Medical Trial
									{
										patient.MedicalTrialId = medicalTrialIDs[random.Next(medicalTrialIDCount)];
									}
									counter++;
									context.Patients.Add(patient);
									try
									{
										//Could be a duplicate Insurance or combination DoB, FirstName, LastName
										context.SaveChanges();
									}
									catch (Exception)
									{
										// Remove duplicate from context
										// otherwise it will keep trying to add
										//so skip it and go on to the next
										context.Patients.Remove(patient);
									}
								}
							}
							//Since we didn't guarantee that evey Doctor had
							//at least one Patient assigned, let's remove Doctors
							//without any Patients.  We could do this other ways, but it
							//gives a chance to show how to execute 
							//raw SQL through our DbContext.
	
							// uncomment to remove doctors with no patients
							// below shows how to execute raw SQL 
	//						string cmd = "DELETE FROM Doctors WHERE NOT EXISTS(SELECT 1 FROM Patients WHERE Doctors.Id = Patients.DoctorID)";
	//						context.Database.ExecuteSqlRaw(cmd);

						}

						// Seed doctor specialties after doctors are created
						// refresh variable data
						doctorIDs = context.Doctors.Select(d => d.Id).ToArray();
						doctorIDCount = doctorIDs.Length;

						// Create a collection of primary keys of the specialties
						int [] specialtyIds = context.Specialties.Select(d => d.Id).ToArray();
						int specialtyIdCount = specialtyIds.Length;

						// Doctor specialties the intersection
						// Add a few specialties for each doctor
						if (!context.DoctorSpecialties.Any())
						{
							// i loops through primary keys of doctors
							// j a counter for specialties to a doctor
							// k steps through all specialties to ensure all are used
							int k = 0;  // Start with first specialty
							foreach (var i in doctorIDs)
							{
								int howMany = random.Next(1, 10); // up to 10 specialties
								for (int j = 1; j <= howMany; j++)
								{
									k = (k >= specialtyIdCount) ? 0 : k;
									DoctorSpecialty ds = new DoctorSpecialty()
									{
										DoctorId = i,
										SpecialtyId = specialtyIds[k]
									};
									k++;
									context.DoctorSpecialties.Add(ds);
								}
								context.SaveChanges();
							}
						}


					}
					catch (Exception ex)
					{
						Debug.WriteLine(ex.GetBaseException().Message);
					}
				}

				#endregion
			}
		}
	}
}
