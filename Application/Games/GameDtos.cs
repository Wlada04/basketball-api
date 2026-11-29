
namespace Application.Games
{
    public record GameDto(int Id,int HomeClubScore,int AwayClubScore,DateTime DateTime, int Attendance, int HomeClubId, int AwayClubId, int ArenaId,int SeasonId);
}
