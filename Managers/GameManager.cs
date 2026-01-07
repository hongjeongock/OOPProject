using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107.Managers
{
    internal class GameManager
    {
        public static bool IsGameOver {  get; set; }
        public const string GameName = "아무튼 RPG";
        private ScenManger scenManger;
        public void Run()
        {
            // 게임 루틴 가동
            Init();

            while (!IsGameOver)
            {
                Console.Clear();
                _sceneManager.Render();
                //키 입력 받고
                InputManager.GetUserInput();
                //데이터 처리
                _sceneManager.Update();
            }
        }
        private void Init()
        {
            IsGameOver = false;
            _sceneManager = new SceneManager();

            _statePattern.AddScene("Title", new TitleScene());
            _statePattern.AddScene("Story", new StoryScene());

            _sceneManager.Change("Title");
        }
    }
}
