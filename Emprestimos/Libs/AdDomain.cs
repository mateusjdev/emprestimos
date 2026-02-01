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
        internal static bool CheckDomain(ref string domainName)
        {
            bool isInDomain = true;
            try
            {
                var domain = Domain.GetComputerDomain();
                domainName = domain.Name;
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
            return isInDomain;
        }
    }
}
