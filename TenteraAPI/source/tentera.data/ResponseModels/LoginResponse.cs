public class LoginResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long IcNum { get; set; }

    public long MobNum { get; set; }

    public string Email { get; set; } = null!;    

    public bool? IsBiometric { get; set; }
}