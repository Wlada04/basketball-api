
namespace Application.Exceptions
{
    public class ParticipationNotFoundException : NotFoundException
    {
        public ParticipationNotFoundException(int seasonId, int clubId) : base("Participation not found", $"Participation with SeasonID: {seasonId} and ClubID: {clubId} doesn't exist.")
        {
        }
    }
}
