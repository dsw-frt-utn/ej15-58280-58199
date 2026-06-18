using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej15.Domain
{
    public interface IPersistence
    {
        void addDoctor (Doctor doctor);

        List<Doctor> getDoctors ();

        List<Doctor> getActiveDoctors();

        Doctor? getDoctorById (Guid id);

        void disableDoctor (Doctor doctor);

        void removeDoctor (Doctor doctor);

        Speciality GetSpecialityById(Guid id);
    }
}
