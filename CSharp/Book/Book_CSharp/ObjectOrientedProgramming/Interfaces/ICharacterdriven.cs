using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming.Interfaces
{
    public interface ICharacterDriven
    {
        string Protagonist { get; }
        void DescribeProtagonist();
    }
}
