 using DrawingLib.Graphics;
using DrawingLib.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Input
{
    public class CustomMouse : ICustomMouse
    {
        private MouseState _previous;
        private MouseState _current;

        public Point WindowPosition
        {
            get
            {
                return new Point(_current.X, _current.Y);
            }
        }

        private IScreen _screen;
        private Rectangle _scaledScreen;
        private int _scaledX;
        private int _scaledY;
        private float _scaledScreenRatio;
        private float _finalX;
        private float _finalY;

        private int _scrollWheel;

        private static CustomMouse _instance = null;
        public static CustomMouse Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CustomMouse();
                }
                return _instance;
            }
        }

        public CustomMouse() {
            _previous = Mouse.GetState();
            _current = Mouse.GetState();
        }

        public int GetDeltaScroll()
        {
            //Console.WriteLine(_previous.ScrollWheelValue);
            //Console.WriteLine(_current.ScrollWheelValue);
            return _current.ScrollWheelValue - _previous.ScrollWheelValue;
        }

        public Vector2? GetScreenPosition(IScreen screen)
        {
            if (screen == null)
                return null;

            _screen = screen; //get screen object
            _scaledScreen = _screen.CalculateDestinationRectangle(); //get scaled screen as rectangle

            _scaledX = WindowPosition.X - _scaledScreen.X;  //subtract width of padding from window coordinate
            _scaledY = WindowPosition.Y - _scaledScreen.Y; //subtract length of padding from window coordinate

            // Return null if mouse is outside the scaled screen area
            if (_scaledX < 0 || _scaledX > _scaledScreen.Width ||
                _scaledY < 0 || _scaledY > _scaledScreen.Height)
                return null;

            _scaledScreenRatio = (float)_scaledScreen.Width / _screen.Width;  //divide width of scaled screen by width of screen

            _finalX = _scaledX / _scaledScreenRatio;    //divide X in screen by ratio to get final X
            _finalY = _scaledY / _scaledScreenRatio;    //divide Y in screen by ratio to get final X

            return new Vector2(_finalX, _finalY);
        }

        public bool IsLeftButtonClicked()
        {
            return _previous.LeftButton == ButtonState.Pressed && _current.LeftButton == ButtonState.Released;
        }
        public bool IsLeftButtonDown()
        {
            return _current.LeftButton == ButtonState.Pressed;
        }
        public bool IsLeftButtonUp()
        {
            return _current.LeftButton == ButtonState.Released;
        }
        public bool IsMiddleButtonClicked()
        {
            return _previous.MiddleButton == ButtonState.Pressed && _current.MiddleButton == ButtonState.Released;
        }
        public bool IsMiddleButtonDown()
        {
            return _current.MiddleButton == ButtonState.Pressed;
        }
        public bool IsRightButtonClicked()
        {
            return _previous.RightButton == ButtonState.Pressed && _current.RightButton == ButtonState.Released;
        }
        public bool IsRightButtonDown()
        {
            return _current.RightButton == ButtonState.Pressed;
        }
        public void Update()
        {
            _previous = _current;
            _current = Mouse.GetState();
        }
    }
}
