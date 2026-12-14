using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Core.Domain.Settings
{
    public class AzureStorageSettings
    {
        public string ConnectionString { get; set; }
        public bool UseDevelopmentStorage { get; set; }
        public string PublicUrlBase { get; set; }
        public string PropertiesContainer { get; set; }
        public string UsersContainer { get; set; }
        public string AccountName { get; set; }
        public string AccountKey { get; set; }
    }
}
