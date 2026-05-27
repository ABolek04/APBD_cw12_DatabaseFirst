using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cwiczenia12_APBD.Data;
using Cwiczenia12_APBD.DTOs;
using Cwiczenia12_APBD.Exceptions;
using Cwiczenia12_APBD.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Cwiczenia12_APBD.Services;

public class DbService : IDbService 
{
    private readonly Cwiczenia12Context _context;

    public DbService(Cwiczenia12Context context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetPatientsDTO>> GetPatients(string? search)
    {
        var searchQuery = _context.Patients.AsQueryable();
        if (!string.IsNullOrEmpty(search))
        {
            searchQuery = searchQuery.Where(s => s.FirstName.Contains(search) || s.LastName.Contains(search));
        }
        var result = await searchQuery
            .Select(p => new GetPatientsDTO()
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = p.Admissions.Select(a => new AdmissionDTO()
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = new WardDTO
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDTO()
                {
                    Id = ba.Id,
                    From =  ba.From,
                    To =  ba.To,
                    Bed = new BedDTO
                    {
                        Id = ba.Bed.Id,
                        BedType = new BedTypeDTO
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new RoomDTO
                        {
                            Id = ba.Bed.Room.Id,
                            HasTv =  ba.Bed.Room.HasTv,
                            Ward = new WardDTO
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList(),
            }).ToListAsync();
        return result;
    }

    public async Task AssignBeds(string pesel, AssignBedDTO assignBedDto)
    {
        if (assignBedDto.To != null && assignBedDto.To < assignBedDto.From)
        {
            throw new ArgumentException("Data zakończenia nie może być przed datą rozpoczęcia");
        }
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var patient = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
            if (!patient)
            {
                throw new NotFoundException("Nie ma takiego pacjenta");
            }

            var bed = await _context.Beds
                .Where(b => (b.BedType.Name == assignBedDto.BedType) && (b.Room.Ward.Name == assignBedDto.Ward))
                .Where(b => !b.BedAssignments.Any(
                    ba => (assignBedDto.To == null || assignBedDto.To > ba.From) && 
                          (ba.To == null || assignBedDto.From < ba.To))
                ).FirstOrDefaultAsync();
            if (bed == null)
            {
                throw new NotFoundException("Dane łóżka są niezgodne");
            }

            var newBedAssignment = new BedAssignment()
            {
                PatientPesel = pesel,
                BedId = bed.Id,
                From =  assignBedDto.From,
                To =  assignBedDto.To
            };
            await _context.BedAssignments.AddAsync(newBedAssignment);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch(Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}