using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Fireworks
{
    public class FireworkEnvironment
    {
        public List<IFirework> Fireworks { get; }

        private float _totalTime;
        private bool _secondGroupLaunched = false;
        private bool _thirdGroupLaunched = false;

        public FireworkEnvironment() {
            Fireworks = new List<IFirework>();
        }

        //launch fireworks immediately if not part of the fireworks display
        public void AddFirework(IFirework f, bool regularLaunch)
        {
            Fireworks.Add(f);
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
                LaunchFireworks(6, 8);
                _secondGroupLaunched = true;
            }
            //third group launches after 2 seconds of time elapsed
            if (!_thirdGroupLaunched && _totalTime >= 2f)
            {
                LaunchFireworks(9, 11);
                _thirdGroupLaunched = true;
            }

            foreach (IFirework f in Fireworks)
            {
                f.Update();
            }
        }

        private void LaunchFireworks(int start, int end)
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
        }

        public void Clear()
        {
            if(Fireworks.Count > 50)
            {
                Fireworks.Clear();
            }
        }

        public void Reset()
        {
            _secondGroupLaunched = false;
            _thirdGroupLaunched = false;
            _totalTime = 0f;
        }
    }
}
