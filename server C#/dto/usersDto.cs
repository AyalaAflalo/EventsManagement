namespace dto
{
    public class usersDto
    {
        //public int UserCode { get; set; }
        public int UserId{ get; set; }
        public string UserFirstName { get; set; } = null!;

        public string UserLastName { get; set; } = null!;

        public string UserMail { get; set; } = null!;

        public int UserPhone { get; set; }
    }
}