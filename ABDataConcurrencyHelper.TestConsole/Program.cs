using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AB.DataConcurrencyHelper.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Type testclass = typeof(ABDataConcurrencyHelperTest);
            NUnit.ConsoleRunner.Runner.Main(new string[] {
                testclass.Assembly.Location, "/basepath="+"../../../" + testclass.Assembly.ManifestModule.Name.Substring(0, testclass.Assembly.ManifestModule.Name.Length - 4) + "/bin/Debug"
            });
            Console.ReadKey();
        }
    }
}
