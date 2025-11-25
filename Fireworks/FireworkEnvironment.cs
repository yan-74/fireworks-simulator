using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Fireworks
{
    public class FireworkEnvironment
    {
        public List<IFirework> Fireworks { get; }

        private float _totalTime;
        private bool _secondGroupLaunched = false;
        private bool _thirdGroupLaunched = false;

        //list for each group
        private List<IFirework> _group1 = new();
        private List<IFirework> _group2 = new();
        private List<IFirework> _group3 = new();

        public FireworkEnvironment() {
            Fireworks = new List<IFirework>();
        }

        public void AddFirework(IFirework f, bool regularLaunch, int group = 0)
        {
            //add firework to corresponding group
            switch (group)
            {
                case 1: 
                    _group1.Add(f); 
                    break;
                case 2: 
                    _group2.Add(f); 
                    break;
                case 3: 
                    _group3.Add(f); 
                    break;
            }
            Fireworks.Add(f);
            //launch fireworks immediately if not part of the fireworks display
            if (regularLaunch)
            {
                f.Launch();
            }
        }

        //launch fireworks conditionally instead of automatically when added
        public void Update(float deltaTime)
        {
            _totalTime += deltaTime;

            //second group launches after 1 second of time elapsed
            if (!_secondGroupLaunched && _totalTime >= 1f)
            {
                foreach (IFirework f in _group2)
                {
                    f.Launch();
                }
                _secondGroupLaunched = true;
            }
            //third group launches after 2 seconds of time elapsed
            if (!_thirdGroupLaunched && _totalTime >= 2f)
            {
                foreach (IFirework f in _group3)
                {
                    f.Launch();
                }
                _thirdGroupLaunched = true;
            }

            foreach (IFirework f in Fireworks)
            {
                f.Update();
            }
        }

        /*private void LaunchFireworks(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                //only launch display fireworks if there are fireworks
                //prevents index error of trying to launch at app start
                if (i >= 0 && i < Fireworks.Count)
                {
                    Fireworks[i].Launch();
                }
            }
        }*/

        public void Clear()
        {
            if(Fireworks.Count > 50)
            {
                Fireworks.Clear();
                _group1.Clear();
                _group2.Clear();
                _group3.Clear();
            }
        }

        public void Reset()
        {
            _secondGroupLaunched = false;
            _thirdGroupLaunched = false;
            _totalTime = 0f;
        }

        public bool CheckAllFireworksFinished()
        {
            foreach (Firework f in Fireworks)
            {
                if (!f.Exploded || f.Particles.Count > 0)
                {
                    return false;
                }
            } 
            return true;
        }
    }
}
