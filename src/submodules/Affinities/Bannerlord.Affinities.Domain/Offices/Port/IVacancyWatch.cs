namespace Bannerlord.Affinities.Domain.Offices.Port;

/// <summary>Told whenever an office is emptied or passes from one house to another, whatever the cause.</summary>
public interface IVacancyWatch
{
    void Vacated(string officeId);
}
