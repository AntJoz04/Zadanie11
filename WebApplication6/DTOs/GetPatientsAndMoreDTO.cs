namespace WebApplication6.DTOs;

public class GetPatientsAndMoreDTO
{
    public string Pesel { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public int Age { get; set; }
    public string Sex { get; set; }
    public List<GetAdmissionDTO> Admissions { get; set; }
    public List<GetBedAssignmentsDTO> BedAssignments { get; set; }
}
public class GetAdmissionDTO
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetWardDto Ward { get; set; }
}
public class GetWardDto
{
    public int Id { get; set; }
    public string Name {get; set;}
    public string Description {get; set;}
}

public class GetBedAssignmentsDTO
{
    public int Id { get; set; }
    public DateTime From{get; set;}
    public DateTime? To{get; set;}
    public GetBedDTO Bed {get; set;}
}
public class GetBedDTO
{
    public int Id { get; set; }
    public GetBedTypeDTO BedType {get; set;}
    public GetRoomDto Room {get; set;}
}

public class GetBedTypeDTO
{
    public int Id { get; set; }
    public string Name {get; set;}
    public string Description {get; set;}
    
}

public class GetRoomDto
{
    public string Id { get; set; }
    public bool HasTV { get; set; }
    public GetWardDto Ward { get; set; }
}