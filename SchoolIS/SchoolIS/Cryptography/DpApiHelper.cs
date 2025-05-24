using SchoolIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.Cryptography
{
    internal static class DpApiHelper
    {
        /* Member Methods */

        //
        // Summary:
        //     ProtectedData.Protect() // this method uses AES-256-bits symmetric encryption
        public static void EncryptedData(ref string ur, ref string pd)
        {
            try
            {
                byte[] b = Encoding.UTF8.GetBytes(ur);
                ur = Convert.ToBase64String(ProtectedData.Protect(b, Encoding.UTF8.GetBytes(ConstantLiterals.ENTROPY_VALUE), DataProtectionScope.LocalMachine));

                b = Encoding.UTF8.GetBytes(pd);
                pd = Convert.ToBase64String(ProtectedData.Protect(b, Encoding.UTF8.GetBytes(ConstantLiterals.ENTROPY_VALUE), DataProtectionScope.LocalMachine));
            }
            catch (CryptographicException Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            catch (FormatException Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        //
        // Summary:
        public static void DecryptData(ref string ur, ref string pd)
        {
            try
            {
                byte[] b = Convert.FromBase64String(ur);
                ur = Encoding.UTF8.GetString(ProtectedData.Unprotect(b, Encoding.UTF8.GetBytes(ConstantLiterals.ENTROPY_VALUE), DataProtectionScope.LocalMachine));

                b = Convert.FromBase64String(pd);
                pd = Encoding.UTF8.GetString(ProtectedData.Unprotect(b, Encoding.UTF8.GetBytes(ConstantLiterals.ENTROPY_VALUE), DataProtectionScope.LocalMachine));
            }
            catch (CryptographicException Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            catch (FormatException Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
    }
}