using Apbd6.DTOs;

namespace Apbd6.Services
{
    public interface IPatientService
    {

        Task<IEnumerable<PatientDto>> GetPatients(string search);

        Task AssignBed(string Pesel, CreateBedAssingmentDto dto);


    }
}
