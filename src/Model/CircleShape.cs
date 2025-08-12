using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    /// <summary>
    /// Класът CircleShape представлява фигура кръг, която е наследник на базовия Shape.
    /// </summary>
    [Serializable]
    public class CircleShape : Shape
    {
        #region Constructors

        public CircleShape(RectangleF rect) : base(TurnToCircle(rect))
        {
        }

        public CircleShape(Shape shape) : base(TurnToCircle(shape.Rectangle))
        {
        }

        // Конструктор по подразбиране – нужен при зареждане от файл
        public CircleShape() : base(new RectangleF()) { }

        #endregion

        /// <summary>
        /// Преобразува даден правоъгълник в квадрат със страната на по-малкия му размер.
        /// Използва се при създаване на фигурата, за да гарантира, че тя винаги е кръг, а не елипса.
        /// </summary>
        private static RectangleF TurnToCircle(RectangleF rect)
        {
            float size = Math.Min(rect.Width, rect.Height);
            return new RectangleF(rect.X, rect.Y, size, size);
        }


        /// <summary>
        /// Проверява дали дадена точка се намира вътре в кръга.
        /// Взима предвид трансформации като мащабиране, завъртане и преместване.
        /// </summary>
        public override bool Contains(PointF point)
        {
            // Клонираме и инвертираме матрица, за да върнем точката обратно в локалната система
            Matrix m = TransformationMatrix.Clone();
            m.Invert();

            // Преобразуваме точката обратно към координатите на оригиналната фигура
            PointF[] points = new PointF[] { point };
            m.TransformPoints(points);
            PointF transformedPoint = points[0];

            // Центъра и радиуса на кръга
            float centerX = Rectangle.X + Rectangle.Width / 2;
            float centerY = Rectangle.Y + Rectangle.Height / 2;
            float radius = Rectangle.Width / 2;  // Width = Height

            // Проверка на разтояние дали е между точката и центъра е по малко или равно на радиуса
            float dx = transformedPoint.X - centerX;
            float dy = transformedPoint.Y - centerY;

            return dx * dx + dy * dy <= radius * radius;
        }

        /// <summary>
        /// Рисува кръга на зададената графика.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            base.DrawSelf(grfx);
            var state = grfx.Save();

            grfx.Transform = TransformationMatrix;

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(FillOpacity, FillColor)))
            using (Pen pen = new Pen(StrokeColor, StrokeWidth))
            {
                // Рисуване на кръга
                grfx.FillEllipse(brush, Rectangle);
                grfx.DrawEllipse(pen, Rectangle);

                // Център и радиус
                float cx = Rectangle.X + Rectangle.Width / 2f;
                float cy = Rectangle.Y + Rectangle.Height / 2f;
                float radius = Rectangle.Width / 2f;  
            }

            grfx.Restore(state);
        }
    }
}