using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeLibrary
{
    internal interface IParallelogram : IShape
    {
        /// <summary>
        /// The x coord of the upper left corner of the parallelogram
        /// </summary>
        public float X { get; }
        /// <summary>
        /// The y coord of the upper left corner of the parallelogram
        /// </summary>
        public float Y { get; }
        /// <summary>
        /// The constant acute angle on the inside of the parallelogram
        /// </summary>
        public float Angle { get; }
        /// <summary>
        /// The width of the side of the parallelogram
        /// </summary>
        public float SideWidth { get; }
        /// <summary>
        /// The height of the side of the parallelogram
        /// </summary>
        public float SideHeight { get; }
    }
}
