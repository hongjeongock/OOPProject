using _20260107.Scenes;
using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107.Managers
{
    internal class SceneManager
    {
        public Action OnChangeScene;
        //현재 상태가 뭔지?
        public Scene Current { get; private set; };

        // 어떤 상태들이 있는지?
        private Dictionary<string, Scene> _scenes = new Dictionary<string, Scene>();

        public void AddState(string key, Scene state)
        {
            if (_scenes.ContainsKey(key)) return;

            _scenes.Add(key, state);
        }
        // 상태 바꾸는 기능
        public void Change(string key)
        {
            if(!_scenes.ContainsKey(key)) return;

            State next = _scenes[key];

            if (Current == next) return;

            Current?.Exit();
            next = 
            Current.Enter();

            OnChangeScene?.Invoke(next);

        }
        public void Update()
        {

        }

        public void Render()
        {
            Current?.Render();
        }
    }
}
