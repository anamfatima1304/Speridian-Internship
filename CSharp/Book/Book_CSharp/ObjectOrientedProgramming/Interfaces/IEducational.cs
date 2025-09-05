using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming.Interfaces
{
    public interface IEducational
    {
        string Subject { get; }
        string EducationalLevel { get; }
        void ShowSyllabus();
    }
}
