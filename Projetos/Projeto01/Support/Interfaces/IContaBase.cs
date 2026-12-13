using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support.Interfaces
{
    public interface IContaBase
    {
        public void Debit(double value);

        public void Debit(int value);

        public void Debit(double value, DateTime dataOperacao);


    }
}
