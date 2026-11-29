namespace ApplicationService.Dtos.PersonDtos
{
    public class PutPersonDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
