using System.Collections.Generic;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Pool
    {
        private readonly List<Enemy> _enemies = new();
        private readonly List<Skull> _skulls = new();
        private readonly List<PopUp> _popUps = new();


        public IReadOnlyList<Enemy> Enemies => _enemies;
        // public List<Skull> Skulls => _skulls;
        public IReadOnlyList<PopUp> PopUps => _popUps;

        public void AddEnemies(List<Enemy> enemies)
        {
            _enemies.AddRange(enemies);
        }

        public bool HasActiveEnemies()
        {
            foreach (var enemy in _enemies)
            {
                if (enemy.gameObject.activeSelf)
                    return true;
            }

            return false;
        }

        public void AddSkulls(List<Skull> skulls)
        {
            _skulls.AddRange(skulls);
        }

        public void AddSkull(Skull skull)
        {
            _skulls.Add(skull);
        }

        public Skull GetInactiveSkull()
        {
            foreach (var skull in _skulls)
            {
                if (!skull.gameObject.activeSelf)
                {
                    return skull;
                }
            }

            return null;
        }

        public void AddPopUps(List<PopUp> popUps)
        {
            _popUps.AddRange(popUps);
        }

        public int CountActivePopUps()
        {
            int activePopUps = 0;
            foreach (var item in _popUps)
            {
                if (item.gameObject.activeSelf)
                {
                    activePopUps++;
                }
            }
            return activePopUps;
        }

        public PopUp GetInactivePopUp()
        {
            foreach (PopUp item in _popUps)
            {
                if (!item.gameObject.activeSelf)
                {
                    return item;
                }
            }
            return null;
        }
    }
}
