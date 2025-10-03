namespace tentera.data.ResponseModels
{
    public class AddAccountResponse
    {
        public long id { get; set; }
        public string Name { get; set; } = null!;
        public long IcNum { get; set; }
        public long MobNum { get; set; }
        public string Email { get; set; } = null!;
    }
}