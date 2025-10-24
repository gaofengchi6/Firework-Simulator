using System.Collections.Generic;

namespace Fireworks
{
    public class FireworkEnvironment
    {
        private readonly List<IFirework> _fireworks = new List<IFirework>();

        public void AddFirework(IFirework f)
        {
            f.Launch();
            _fireworks.Add(f);
        }

        public void Update()
        {
            for (int i = _fireworks.Count - 1; i >= 0; i--)
            {
                _fireworks[i].Update();
                if (_fireworks[i].Exploded && _fireworks[i].Particles.Count == 0)
                    _fireworks.RemoveAt(i);
            }
            Clear();
        }

        public void Clear()
        {
            if (_fireworks.Count > 50)
                _fireworks.Clear();
        }

        public List<IFirework> ActiveFireworks => _fireworks;
    }
}
