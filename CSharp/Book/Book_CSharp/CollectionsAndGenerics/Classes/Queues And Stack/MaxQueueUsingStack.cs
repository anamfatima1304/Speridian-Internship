using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class MaxQueue
    {
        public Stack<(int val, int max)> input = new Stack<(int val, int max)>();
        public Stack<(int val, int max)> output = new Stack<(int val, int max)>();
        
        public MaxQueue() { }
        public void Enqueue(int x) =>
            input.Push((x, input.Count == 0 ? x : Math.Max(x, input.Peek().max)));

        public void MoveInputToOutput()
        {
            while (input.Count > 0)
            {
                var val = input.Pop().val;
                output.Push((val, output.Count == 0 ? val : Math.Max(val, output.Peek().max)));
                output.Push((val, output.Count == 0 ? val : Math.Max(val, output.Peek().max)));
            }
        }

        public int Dequeue()
        {
            if (output.Count == 0) MoveInputToOutput();
            return output.Pop().val;
        }


        public int GetMax() =>
            input.Count == 0 ? output.Peek().max :
            output.Count == 0 ? input.Peek().max :
            Math.Max(input.Peek().max, output.Peek().max);
    }

}
    
