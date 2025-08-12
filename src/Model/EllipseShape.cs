using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    /// <summary>
    /// Класът правоъгълник е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    [Serializable]    
	public class EllipseShape : Shape
	{
		#region Constructor
		
		public EllipseShape(RectangleF rect) : base(rect)
		{
		}
		
		public EllipseShape(RectangleShape rectangle) : base(rectangle)
		{
		}

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към правоъгълника.
        /// В случая на правоъгълник този метод може да не бъде пренаписван, защото
        /// Реализацията съвпада с тази на абстрактния клас Shape, който проверява
        /// дали точката е в обхващащия правоъгълник на елемента (а той съвпада с
        /// елемента в този случай).
        /// </summary>
        public override bool Contains(PointF point)
        {
            Matrix m = TransformationMatrix.Clone();
            m.Invert();

            PointF[] points = new PointF[] { point };

            m.TransformPoints(points);
            PointF trasformedPoint = points[0];

            float x = point.X;
            float y = point.Y;
            float h = Location.X + Width / 2;
            float k = Location.Y + Height / 2;

            float rX = Width / 2;
            float rY = Height / 2;

            float resultX = (float)Math.Pow((x - h), 2) / (float)Math.Pow(rX, 2);
            float resultY = (float)Math.Pow((y - k), 2) / (float)Math.Pow(rY, 2);

            double result = resultX + resultY;



            // Проверка дали е в обекта само, ако точката е в обхващащия правоъгълник.
            // В случая на правоъгълник - директно връщаме true
            if (result <= 1)
            {
                return true;
            }
            // Ако не е в обхващащия правоъгълник, то не може да е в обекта и => false
            return false;
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
		{
            base.DrawSelf(grfx);

            var state = grfx.Save();

            Color color = Color.FromArgb(
                FillOpacity,
                FillColor.R,
                FillColor.G,
                FillColor.B
            );

            grfx.Transform = TransformationMatrix; // За въртене на фигурата

            grfx.FillEllipse(new SolidBrush(color), Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);
            grfx.DrawEllipse(new Pen(StrokeColor, StrokeWidth), Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);

            grfx.Restore(state);
        }

        // Тази част от кода ми трябва за да мога да достъпя този вид фигура
        // и да я заредя при отваряне на запазения файл
        public EllipseShape() : base(new RectangleF()) { }
    }

}
