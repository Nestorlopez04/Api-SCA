using SAPbobsCOM;

namespace API_SCA.Services
{
    public class SapConnection
    {
        private readonly IConfiguration _configuration;
        private readonly FileLogger _logger;

        public SapConnection(IConfiguration configuration, FileLogger logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public Company Connect()
        {
            var company = new Company();

            company.Server = _configuration["SapSettings:SapServer"] ??
                throw new ArgumentNullException("SapSettings:SapServer");
            company.CompanyDB = _configuration["SapSettings:SapCompanyDB"] ??
                throw new ArgumentNullException("SapSettings:SapCompanyDB");
            company.UserName = _configuration["SapSettings:SapUserName"] ??
                throw new ArgumentNullException("SapSettings:SapUserName");
            company.Password = _configuration["SapSettings:SapPassword"] ??
                throw new ArgumentNullException("SapSettings:SapPassword");
            company.DbUserName = _configuration["SapSettings:DBUser"] ??
                throw new ArgumentNullException("SapSettings:DBUser");
            company.DbPassword = _configuration["SapSettings:DBPassword"] ??
                throw new ArgumentNullException("SapSettings:DBPassword");
            company.DbServerType = (BoDataServerTypes)Enum.Parse(
                typeof(BoDataServerTypes),
                _configuration["SapSettings:SapDbServerType"] ??
                throw new ArgumentNullException("SapSettings:SapDbServerType")
            );

            _logger.Info("Conectando a SAP por DI API...");
            _logger.Info($"Server: {company.Server}");
            _logger.Info($"CompanyDB: {company.CompanyDB}");
            _logger.Info($"UserName: {company.UserName}");
            _logger.Info($"DbUserName: {company.DbUserName}");
            _logger.Info($"DbServerType: {company.DbServerType}");

            int result = company.Connect();

            if (result != 0)
            {
                company.GetLastError(out int errCode, out string errMsg);
                throw new Exception($"Error SAP [{errCode}]: {errMsg}");
            }

            _logger.Info("Conexión SAP exitosa.");
            return company;
        }
    }
}
