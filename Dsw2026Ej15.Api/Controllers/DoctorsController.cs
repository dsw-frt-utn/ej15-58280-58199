using Dsw2026Ej15.Data;
using Dsw2026Ej15.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Dsw2026Ej15.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly  IPersistence persistenceInMemory;
        public DoctorsController(IPersistence persistence)
        {
            persistenceInMemory = persistence;
        }
        [HttpPost]
        public ActionResult<string> insertarDoctor([FromBody]DoctorForm doctor)
        { 
            Doctor doctor1 = new Doctor();
            doctor1.name = doctor.Name;
            doctor1.isActive = true;
            doctor1.Id = Guid.NewGuid();
            doctor1.speciality = persistenceInMemory.GetSpecialityById(doctor.SpecialityId);
            doctor1.licenseNumber = doctor.LicenseNumber;
            persistenceInMemory.addDoctor(doctor1);
            return Created();
        }

        [HttpGet]
        public ActionResult<IEnumerable<Doctor>> obtenerDoctoresActivos()
        {
            List<Doctor> doctores = new List<Doctor>();
            doctores=persistenceInMemory.getActiveDoctors();
            return Ok(doctores);
        }

        [HttpGet("{id}")]
        public ActionResult<Doctor> obtenerDoctorPorId(Guid id)
        {
            Doctor? doctor = null;
            try
            {
                doctor = persistenceInMemory.getDoctorById(id);
            }
            catch (Exception ex) {
                return NotFound();
            }
            return Ok(doctor);
        }

        [HttpDelete("{id}")]
        public ActionResult<string> deshabilitarDoctor(Guid id)
        {
            try
            {
                persistenceInMemory.disableDoctor(persistenceInMemory.getDoctorById(id));
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
    }
}
