using Application.Interfaces;
using System.DirectoryServices;


namespace Infrastructure.Services
{
    public sealed class ActiveDirectoryService : IActiveDirectoryService
    {
        public string GetEmployeeIdFromActiveDirectory(string username)
        {
            try
            {

                //string ldapDomain = "LDAP://scb.local";
                string ldapDomain = "LDAP://DC22.scb.local";
                string ldapFilter = $"(samAccountName={username})";

                using (var entry = new DirectoryEntry(ldapDomain))
                using (var searcher = new DirectorySearcher(entry, ldapFilter))
                {
                    searcher.PropertiesToLoad.Add("employeeID");

                    // Perform the search
                    SearchResult result = searcher.FindOne();

                    if (result != null)
                    {
                        var employeeId = result.Properties["employeeID"]?[0]?.ToString();
                        //employeeId = "25364";
                        return employeeId;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<string> GetEmailsByEmployeeNumbers(List<string> employeeNumbers)
        {
            List<string> emails = new List<string>();
            if (employeeNumbers == null || !employeeNumbers.Any())
                return emails;
            try
            {
                using (DirectoryEntry entry = new DirectoryEntry("LDAP://scb.local"))
                using (DirectorySearcher searcher = new DirectorySearcher(entry))
                {
                    // Build LDAP filter like:
                    // (&(objectClass=user)(|(employeeID=123)(employeeID=456)))
                    string empFilter = string.Join("", employeeNumbers
                        .Where(e => !string.IsNullOrWhiteSpace(e))
                        .Select(e => $"(employeeID={e})"));
                    searcher.Filter = $"(&(objectClass=user)(|{empFilter}))";
                    searcher.PropertiesToLoad.Add("mail");
                    searcher.PageSize = 500;
                    foreach (SearchResult result in searcher.FindAll())
                    {
                        if (result.Properties.Contains("mail"))
                        {
                            string? email = result.Properties["mail"][0]?.ToString();
                            if (!string.IsNullOrEmpty(email))
                                emails.Add(email);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return emails;
        }
        public bool IsEmployeeActiveActiveDirectory(string username)
        {
            username = username.Contains("\\")
                                 ? username.Split('\\')[1]
                                 : username;
            bool isActive = false;
            try
            {
                // string ldapDomain = "LDAP://scb.local";
                string ldapDomain = "LDAP://DC22.scb.local";
                string ldapFilter = $"(samAccountName={username})";

                using (var entry = new System.DirectoryServices.DirectoryEntry(ldapDomain))
                using (var searcher = new DirectorySearcher(entry, ldapFilter))
                {
                    searcher.PropertiesToLoad.Add("UserAccountControl");

                    // Perform the search
                    SearchResult result = searcher.FindOne();

                    if (result != null)
                    {
                        int isenabledValue = 0;
                        int.TryParse(result.Properties["UserAccountControl"]?[0].ToString(), out isenabledValue);
                        isActive = isenabledValue == 512;

                    }
                    else
                    {
                        isActive = false;
                    }
                }
            }
            catch (Exception ex)
            {
                isActive = false;
            }
            //return false;
            return isActive;
        }
    }
}
