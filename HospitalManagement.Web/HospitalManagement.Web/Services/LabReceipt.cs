namespace HospitalManagement.Web.Services;

public record LabTestLine(string? TestName, decimal Price);

public record LabReceipt(List<LabTestLine> Tests, decimal Total);
