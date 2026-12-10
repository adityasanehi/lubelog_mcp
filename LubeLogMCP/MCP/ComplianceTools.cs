using System.ComponentModel;
using ModelContextProtocol.Server;

namespace LubeLogMCP.MCP;

public partial class LubeLoggerMCP
{
    [McpServerTool(Name = "get_insurance_records", ReadOnly = true), Description("List a vehicle's saved insurance policies and check their expiry status and days remaining.")]
    public Task<string> GetInsuranceRecords(int vehicleId) => ReadRecords("insurance", vehicleId);

    [McpServerTool(Name = "get_puc_records", ReadOnly = true), Description("List a vehicle's saved Pollution Under Control (PUC) certificates and check their expiry status and days remaining.")]
    public Task<string> GetPucRecords(int vehicleId) => ReadRecords("puc", vehicleId);

    [McpServerTool(Name = "add_insurance_record", ReadOnly = false, Destructive = false), Description("Save a new insurance policy or renewal. Use YYYY-MM-DD dates and a policy type of Comprehensive, ThirdParty or OwnDamage. dryRun validates without saving.")]
    public Task<string> AddInsuranceRecord(int vehicleId, DateOnly startDate, DateOnly expiryDate,
        string? policyNumber = null, string? insurerName = null, string? policyType = null,
        decimal? premium = null, string? notes = null, List<string>? tags = null, bool dryRun = false)
        => WriteComplianceRecord("insurance", vehicleId, null, dryRun,
            new { startDate, expiryDate, policyNumber, insurerName, policyType, premium, notes, tags });

    [McpServerTool(Name = "update_insurance_record", ReadOnly = false, Destructive = false), Description("Edit a saved insurance policy. Use YYYY-MM-DD dates. Omitted fields and existing files are preserved. dryRun validates without saving.")]
    public Task<string> UpdateInsuranceRecord(int vehicleId, int recordId, DateOnly? startDate = null,
        DateOnly? expiryDate = null, string? policyNumber = null, string? insurerName = null,
        string? policyType = null, decimal? premium = null, string? notes = null,
        List<string>? tags = null, bool dryRun = false)
        => WriteComplianceRecord("insurance", vehicleId, recordId, dryRun,
            new { startDate, expiryDate, policyNumber, insurerName, policyType, premium, notes, tags });

    [McpServerTool(Name = "add_puc_record", ReadOnly = false, Destructive = false), Description("Save a new PUC certificate or renewal. Use YYYY-MM-DD dates. Supply either expiryDate or validityMonths (3, 6, 12 or 36). dryRun returns the resolved expiry without saving.")]
    public Task<string> AddPucRecord(int vehicleId, DateOnly testDate, DateOnly? expiryDate = null,
        int? validityMonths = null, string? certificateNumber = null, string? testCenter = null,
        string? notes = null, List<string>? tags = null, bool dryRun = false)
        => WriteComplianceRecord("puc", vehicleId, null, dryRun,
            new { testDate, expiryDate, validityMonths, certificateNumber, testCenter, notes, tags });

    [McpServerTool(Name = "update_puc_record", ReadOnly = false, Destructive = false), Description("Edit a saved PUC certificate. Use YYYY-MM-DD dates. To change expiry, supply expiryDate or validityMonths (3, 6, 12 or 36). Omitted fields and existing files are preserved. dryRun validates without saving.")]
    public Task<string> UpdatePucRecord(int vehicleId, int recordId, DateOnly? testDate = null,
        DateOnly? expiryDate = null, int? validityMonths = null, string? certificateNumber = null,
        string? testCenter = null, string? notes = null, List<string>? tags = null, bool dryRun = false)
        => WriteComplianceRecord("puc", vehicleId, recordId, dryRun,
            new { testDate, expiryDate, validityMonths, certificateNumber, testCenter, notes, tags });

    private Task<string> WriteComplianceRecord(string type, int vehicleId, int? recordId, bool dryRun, object data)
    {
        if (vehicleId <= 0 || recordId <= 0) throw new ArgumentException("Vehicle and record IDs must be positive.");
        var path = $"/api/vehicle/{type}records" + (recordId.HasValue ? $"/{recordId}" : "");
        return Send(new HttpRequestMessage(recordId.HasValue ? HttpMethod.Put : HttpMethod.Post,
            $"{instance}{path}?vehicleId={vehicleId}&dryRun={dryRun}") { Content = JsonContent.Create(data) });
    }
}
