/*
This small program loops through the list of patient IDs read from Available_Patients.txt on TBOX Desktop
and prints out the list of treatment approved (TA) plans for each patient. 
The input file should contain one patient ID per line. 
The output will be printed to the console in the format: PatientID, LastName, FirstName, CourseID/PlanID.

Patients are accessed in try.. catch.. block to avoid crashing on corrupt patients or smth.
The case of no patient for patient ID or no TA plans is handled.
*/


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
//using System.Windows;
using System.Windows.Documents;
using VMS.TPS.Common.Model.API;
using VMS.TPS.Common.Model.Types;

// TODO: Replace the following version attributes by creating AssemblyInfo.cs. You can do this in the properties of the Visual Studio project.
[assembly: AssemblyVersion("1.0.0.1")]
[assembly: AssemblyFileVersion("1.0.0.1")]
[assembly: AssemblyInformationalVersion("1.0")]

// TODO: Uncomment the following line if the script requires write access.
// [assembly: ESAPIScript(IsWriteable = true)]

namespace patients_loop
{
  class Program
  {
    [STAThread]
    static void Main(string[] args)
    {
      try
      {
        using (Application app = Application.CreateApplication())
        {
          Execute(app, args);
        }
      }
      catch (Exception e)
      {
        Console.Error.WriteLine(e.ToString());
      }
    }
        static void Execute(Application app, string[] args)
        {
            // Check if the input file is specified 
            if (args.Length == 0)
            {
                Console.WriteLine("ERROR: No input file specified.");
                return;
            }

            string file = Path.GetFullPath(args[0]);


            // Check if the input file exists
            if (!File.Exists(file))
            {
                Console.WriteLine($"ERROR: File not found: {file}");
                return;
            }

            var lines = File.ReadAllLines(file).ToList();
            foreach (var line in lines)
            {
                /* FOR LIST OF IDs ONLY WITHOUT CAPTION
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                */

                var parts = line.Split((char[])null,
                           StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0 || !parts[0].All(char.IsDigit))
                    continue;

                string patientId = parts[0];
                // DEBUGGING
                //Console.WriteLine(patientId);

                try
                {
                    var patient = app.OpenPatientById(patientId);

                    if (patient == null)
                    {
                        Console.WriteLine($"{patientId}: Patient not found");
                        continue;
                    }

                    var approvedPlans = patient.Courses
                        .SelectMany(c => c.PlanSetups)
                        .Where(p => p.ApprovalStatus ==
                                    PlanSetupApprovalStatus.TreatmentApproved)
                        .ToList();

                    if (approvedPlans.Count == 0)
                    {
                        Console.WriteLine(
                            $"{patient.Id}, {patient.LastName}, {patient.FirstName}: No TA plans");
                        
                    }
                    else
                    {
                        foreach (var plan in approvedPlans)
                        {
                            Console.WriteLine(
                                $"{patient.Id}, {patient.LastName}, {patient.FirstName}, " +
                                $"{plan.Course.Id}/{plan.Id}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{patientId}: ERROR: {ex.Message}");
                }
                finally
                {
                    app.ClosePatient();
                }


            }
        } // Execute
  }
}
