namespace MisConsultas
{
    public class Users
    {
        public int IdUsers { get; set; }

        public int IdMethod { get; set; }

        public string? Firstname { get; set; }

        public string? Lastname { get; set; }

        public string? Email { get; set; }

        public string? cellphone { get; set; }

        public string? PasswordHash { get; set; }

        public string? UserImage { get; set; }

        public int Suscrito { get; set; }
    }
}
