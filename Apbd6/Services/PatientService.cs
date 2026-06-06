using Apbd6.Data;
using Apbd6.DTOs;
using Apbd6.Exceptions;
using Apbd6.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Apbd6.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApbdContext _context;  

        public PatientService(ApbdContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PatientDto>> GetPatients(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                search = string.Empty;
            }
            var patients = await _context.Patients.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search)).
                Select(p => new PatientDto
                {
                    Pesel = p.Pesel,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Age = p.Age,
                    Sex = p.Sex? "Male":"Female",
                    Admissions = p.Admissions.Where(c => c.PatientPesel == p.Pesel).
                    Select(c => new AdmissionDto
                    {
                        Id = c.Id,
                        AdmissionDate = c.AdmissionDate,
                        DischargeDate = c.DischargeDate,
                        Ward = new WardDto
                        {
                            Id = c.WardId,
                            Name = c.Ward.Name,
                            Description = c.Ward.Description,
                        }
                    } ),
                    BedAssignments = p.BedAssignments.Where(b => b.PatientPesel == p.Pesel).
                    Select(b=> new BedAssignmentDto
                    {
                        Id = b.Id,
                        From = b.From,
                        To = b.To,
                        Bed = new BedDto
                        {
                            Id = b.BedId,
                            BedType = new BedTypeDto
                            {
                                Id = b.Bed.BedTypeId,
                                Name = b.Bed.BedType.Name,
                                Description = b.Bed.BedType.Description,
                            },
                            Room = new RoomDto { 
                                Id = b.Bed.Room.Id,
                                HasTv = b.Bed.Room.HasTv,
                                Ward = new WardDto
                                {
                                    Id = b.Bed.Room.Ward.Id,
                                    Name = b.Bed.Room.Ward.Name,
                                    Description = b.Bed.Room.Ward.Description
                                }

                            }
                        }
                    })
                   
                }).ToListAsync();
            return patients;
        }

        public async Task AssignBed(string Pesel, CreateBedAssingmentDto dto)
        {
            var patient = await _context.Patients.FindAsync(Pesel);
            if( patient == null)
            {
                throw new NotFoundException("Patient not found");
            }
            var bedType = await _context.BedTypes.FirstOrDefaultAsync(bt => bt.Name == dto.BedType);
            if(bedType == null)
            {
                throw new NotFoundException("Bed type not found");
            }
            var ward = await _context.Wards.FirstOrDefaultAsync(w => w.Name == dto.Ward);
            if (ward == null)
            {
                throw new NotFoundException("Ward not found");
            }

            var bed = await _context.Beds.Where(b => b.BedTypeId == bedType.Id && b.Room.WardId == ward.Id)
                .Where(b => !b.BedAssignments.Any(a => (dto.To == null || a.From < dto.To) && (a.To == null || a.To > dto.From))).FirstOrDefaultAsync();

            if (bed == null)
            {
                throw new NotFoundException("Bed not found");
            }
            var bedA = new BedAssignment
            {
                PatientPesel = Pesel,
                BedId = bed.Id,
                From = dto.From,
                To = dto.To,
            };

            _context.BedAssignments.Add(bedA);
            await _context.SaveChangesAsync();


        }

        

    }
}
