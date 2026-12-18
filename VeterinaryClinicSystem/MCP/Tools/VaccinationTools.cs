
using System.ComponentModel;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using VeterinaryClinicSystem.Services.Interfaces;
using ModelContextProtocol.Server;

namespace VeterinaryClinicSystem.Mcp.Tools;

[McpServerToolType]
public class VaccinationTools
{
    private readonly IVaccinationRecordService _vaccinationService;
    private readonly IPetManagementService _petService;

    public VaccinationTools(
        IVaccinationRecordService vaccinationService,
        IPetManagementService petService)
    {
        _vaccinationService = vaccinationService;
        _petService = petService;
    }

    [McpServerTool(Name = "get_pet_vaccination_schedule")]
    [Description(
        "Gets the vaccination history and upcoming vaccine doses " +
        "for a pet owned by the authenticated user.")]
    [Authorize]
    public async Task<string> GetPetVaccinationSchedule(
        [Description("The exact name of the pet.")]
        string petName,
        ClaimsPrincipal user)
    {
        var ownerId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(ownerId))
            return "Unable to identify the authenticated user.";

        if (string.IsNullOrWhiteSpace(petName))
            return "Please provide a valid pet name.";

        var pets = await _petService.GetPetsAsync(ownerId);

        var matchingPets = pets
            .Where(p => string.Equals(
                p.Name.Trim(),
                petName.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matchingPets.Count == 0)
            return "No pet with this name was found in your account.";
        if (matchingPets.Count > 1)
        {
            return "Multiple pets with this name were found. " +
                   "Please use a more specific pet name.";
        }

        var records = await _vaccinationService.GetByOwnerAsync(ownerId);

        var petIds = matchingPets.Select(p => p.Id).ToHashSet();

        var matchingRecords = records
            .Where(r => petIds.Contains(r.PetId))
            .OrderByDescending(r => r.AdministeredDate)
            .ToList();

        if (matchingRecords.Count == 0)
        {
            return $"No vaccination records found for pet '{petName}'.";
        }

        var today = DateTime.Today;
        var output = new StringBuilder();

        output.AppendLine($"Vaccination schedule for: {petName}");
        output.AppendLine();

        foreach (var pet in matchingPets)
        {
            output.AppendLine($"Pet: {pet.Name} (ID: {pet.Id})");

            var petRecords = matchingRecords
                .Where(r => r.PetId == pet.Id)
                .ToList();

            output.AppendLine("Vaccination history:");

            foreach (var record in petRecords)
            {
                output.AppendLine(
                    $"- {record.VaccineName}: " +
                    $"Administered on {record.AdministeredDate:yyyy-MM-dd}");
            }

            var upcoming = petRecords
                .Where(r => r.NextDoseDate.HasValue &&
                            r.NextDoseDate.Value.Date >= today)
                .OrderBy(r => r.NextDoseDate)
                .ToList();

            output.AppendLine();
            output.AppendLine("Upcoming doses:");

            if (upcoming.Count == 0)
            {
                output.AppendLine("No upcoming doses recorded.");
            }
            else
            {
                foreach (var record in upcoming)
                {
                    output.AppendLine(
                        $"- {record.VaccineName}: " +
                        $"Due on {record.NextDoseDate:yyyy-MM-dd}");
                }
            }

            output.AppendLine();
        }

        return output.ToString();
    }
}
