using Dsw2026Ej15.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej15.Data
{
    public class PersistenceEf : IPersistence
    {
        private readonly Dsw2026Ej15DbContext _context;

        public PersistenceEf(Dsw2026Ej15DbContext context)
        {
            _context = context;
        }
        void IPersistence.addDoctor(Doctor doctor)
        {
           _context.Doctors.Add(doctor);
           _context.SaveChanges();
        }

        void IPersistence.disableDoctor(Doctor doctor)
        {
            _context.Doctors.Remove(_context.Doctors.FirstOrDefault(d => d.Id == doctor.Id));
            _context.SaveChanges();
            doctor.isActive = false;
            _context.Doctors.Add(doctor);
            _context.SaveChanges();
        }

        List<Doctor> IPersistence.getActiveDoctors()
        {
            return _context.Doctors.Where(d => d.isActive).ToList();
        }

        Doctor? IPersistence.getDoctorById(Guid id)
        {
            return _context.Doctors.FirstOrDefault(d => d.Id == id && d.isActive);
        }

        List<Doctor> IPersistence.getDoctors()
        {
            return _context.Doctors.Where(_d => _d.isActive).ToList();
        }

        Speciality IPersistence.GetSpecialityById(Guid id)
        {
            return _context.Specialities.FirstOrDefault(d => d.Id == id);
        }

        void IPersistence.removeDoctor(Doctor doctor)
        {
            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
        }
    }
}
