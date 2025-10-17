using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fireworks
{
    internal class FireworkEnvironment
    {
        public List<IFirework> Fireworks { get; }

        public FireworkEnvironment() {
            Fireworks = new List<IFirework>();
        }

        public void AddFirework(IFirework f)
        {
            Fireworks.Add(f);
            f.Launch();
        }

        public void Update()
        {
            foreach (IFirework f in Fireworks)
            {
                f.Update();
            }
        }

        public void Clear()
        {
            if(Fireworks.Count > 50)
            {
                Fireworks.Clear();
            }
        }
    }
}
