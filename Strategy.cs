using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_9_Sorting
{
    public interface IStrategy
    {
        void Algorithm(int[] array, bool flag = true);
    }

    public class Context
    {
        public IStrategy ContextStrategy { get; set; }
        public static int[]? Array;  

        public Context(IStrategy strategy)
        {
            ContextStrategy = strategy;
        }

        public Context() { }

        public void ExecuteAlgorithm(bool flag = true)
        {
            if (Array != null)
                ContextStrategy.Algorithm(Array, flag);
        }
    }
}
