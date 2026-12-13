using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support.Transporte
{
    public class Vale
    {

        public string SetType(int times)
        {
            string type = string.Empty;

            switch (times)
            {
                case <= 2:
                    type = "BUS";
                    break;

                case > 2:
                    type = "TRAIN";
                    break;

                default:
                    break;
            }

            return type;
        }

        void OtherMethod()
        {
            var f = SetType(2);
        }
    }
}
