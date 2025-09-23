using DrawingLib.Input;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Input
{
    public class CustomKeyboard : ICustomKeyboard
    {
        private KeyboardState _previous;
        private KeyboardState _current;

        private static CustomKeyboard _instance = null;
        public static CustomKeyboard Instance
        {
            get
            {
                if( _instance == null)
                {
                    _instance = new CustomKeyboard();
                }
                return _instance;
            }
        }

        public CustomKeyboard() {
            _previous = Keyboard.GetState();
            _current = Keyboard.GetState();
        }
        public bool IsKeyClicked(Keys key)
        {
            return _previous.IsKeyDown(key) && _current.IsKeyUp(key);
        }
        public bool IsKeyDown(Keys key)
        {
            return _current.IsKeyDown(key);
        }
        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }
    }
}
