using Dsw2026Ej15.Domain;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using System.Text.Json;


namespace Dsw2026Ej15.Data
{
    public class PersistenceInMemory : IPersistence 
    {

        private List<Doctor> doctors;

        private List<Speciality> specialities;

        public PersistenceInMemory()
        {
            doctors = new List<Doctor>();
            specialities = LoadSpecialities();
        }

        public void addDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
        }

        public List<Doctor> getDoctors()
        {
            return doctors;
        }

        public List<Doctor> getActiveDoctors()
        {
            return doctors.Where(x => x.isActive == true).ToList();
        }

        public Doctor? getDoctorById(Guid id)
        {
            Doctor? doctor = null;

            doctor = doctors.FirstOrDefault(x => x.Id == id);

            if (doctor == null) 
            { 
                throw new ArgumentNullException("id");
            }

            return doctor;
        }

        public void removeDoctor(Doctor doctor)
        {
            doctors.Remove(doctor);
        }

        public void disableDoctor(Doctor doctor)
        {
            Doctor? doctor1 = getDoctorById(doctor.Id);

            doctors.Remove(doctor1);

            doctor1.isActive = false;

            doctors.Add(doctor1);
        }

        private List<Speciality> LoadSpecialities()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "specialities.json");

            if (!File.Exists(path))
            {
                return new List<Speciality>();
            }

            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<List<Speciality>>(json)
                   ?? new List<Speciality>();
        }

        public Speciality GetSpecialityById(Guid id)
        {
            return specialities.Find(x => x.Id == id);
        }
    }
}
