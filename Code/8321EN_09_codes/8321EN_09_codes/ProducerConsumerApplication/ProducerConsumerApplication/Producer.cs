using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading.Tasks.Dataflow;

namespace ProducerConsumerApplication
{
    class Producer
    {
        public Producer(ITargetBlock<byte[]> TargetBlock)
        {

            Random rand = new Random();

            for (int i = 0; i < 100; i++)
            { 
                byte[] buffer = new byte[1024];

                rand.NextBytes(buffer);

                TargetBlock.Post(buffer);
            }

            TargetBlock.Complete();
        }
    }
}
