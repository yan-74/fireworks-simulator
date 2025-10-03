using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Graphics
{
    public class Screen : IScreen
    {
        public int Height { get; }

        public int Width { get; }

        private RenderTarget2D _renderTarget;
        private GraphicsDevice _graphicsManager;

        private double _screenAspectRatio;
        private double _windowAspectRatio;
        private int _scaledWidth;
        private int _scaledHeight;
        private int _scaledX;
        private int _scaledY;

        public Screen(RenderTarget2D target) {
            _renderTarget = target;
            _graphicsManager = target.GraphicsDevice;
            Width = target.Width;
            Height = target.Height;
        }
        
        public Rectangle CalculateDestinationRectangle()
        {
            _screenAspectRatio = (double)(Width) / (double)(Height);
            _windowAspectRatio = (double)(_graphicsManager.Viewport.Width) / (double)(_graphicsManager.Viewport.Height);   

            if (_windowAspectRatio > _screenAspectRatio)
            {
                _scaledWidth = (int)(_graphicsManager.Viewport.Height * _screenAspectRatio);
                _scaledHeight = (int)(_scaledWidth / _screenAspectRatio);
            }
            else
            {
                _scaledHeight = (int)(_graphicsManager.Viewport.Width / _screenAspectRatio);
                _scaledWidth = (int)(_scaledHeight * _screenAspectRatio);
            }

            _scaledX = (_graphicsManager.Viewport.Width - _scaledWidth) / 2;
            _scaledY = (_graphicsManager.Viewport.Height - _scaledHeight) / 2;

            return new Rectangle(_scaledX, _scaledY, _scaledWidth, _scaledHeight);
        }

        public void Dispose()
        {
            _renderTarget.Dispose();
        }

        public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
        {
            spritesRenderer.Begin(textureFiltering);
            spritesRenderer.Draw(_renderTarget, CalculateDestinationRectangle(), Color.White);
            spritesRenderer.End();
        }

        public void Set()
        {
            _graphicsManager.SetRenderTarget(_renderTarget);
        }

        public void UnSet()
        {
            _graphicsManager.SetRenderTarget(null);
        }
    }
}
