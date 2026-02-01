using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Emprestimos.Libs
{
    internal class AdDomain
    {
        internal static bool CheckDomain(out string domainName)
        {
            bool isInDomain = true;
            string _domainName = "";
            try
            {
                var domain = Domain.GetComputerDomain();
                _domainName = domain.Name;
                MessageBox.Show(_domainName);
            }
            catch (ActiveDirectoryObjectNotFoundException)
            {
                // Computer is in a Workgroup
                isInDomain = false;
            }
            catch (Exception)
            {
                // Network or other error
                isInDomain = false;
            }
            domainName = _domainName;
            return isInDomain;
        }
    }
}
