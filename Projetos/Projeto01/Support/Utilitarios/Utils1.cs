using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support.Utilitarios
{
    public static partial class Utils
    {
        public static int CreateSpecialAccountNumber()
        {
            int maxNumber = int.Parse(new string('9', accountDigitsSize));
            Random rnd = new Random();
            int accountNumber = rnd.Next(0001, maxNumber);

            return accountNumber;
        }
    }
}
