using System;
using System.Collections.Generic;

namespace Cwiczenia12_APBD.DTOs;

public class GetPatientsDTO
{
    public string Pesel { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int Age { get; set; }

    public string Sex { get; set; }

    public ICollection<AdmissionDTO> Admissions { get; set; } = new List<AdmissionDTO>();

    public ICollection<BedAssignmentDTO> BedAssignments { get; set; } = new List<BedAssignmentDTO>();
}

public class AdmissionDTO
{
    public int Id { get; set; }

    public DateTime AdmissionDate { get; set; }

    public DateTime? DischargeDate { get; set; }
    
    public WardDTO Ward { get; set; } = null!;
}

public class WardDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;
}

public class BedAssignmentDTO
{
    public int Id { get; set; }
    public DateTime From { get; set; }

    public DateTime? To { get; set; }

    public BedDTO Bed { get; set; } = null!;
}

public class BedDTO
{
    public int Id { get; set; }
    public BedTypeDTO BedType { get; set; } = null!;
    public RoomDTO Room { get; set; } = null!;
}

public class BedTypeDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;
}

public class RoomDTO
{
    public string Id { get; set; } = null!;
    public bool HasTv { get; set; }
    public WardDTO Ward { get; set; } = null!;
}