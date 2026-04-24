namespace CarolErpPublicWebApp.Contracts
{
    public interface IjwtUtils
    {
        public int? ValidateToken(string token);
    }
}
