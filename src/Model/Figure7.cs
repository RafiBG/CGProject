using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    /// <summary>
    /// Класът CircleShape представлява фигура кръг, която е наследник на базовия Shape.
    /// </summary>
    [Serializable]
    public class Figure7 : Shape
    {
        #region Constructors

        public Figure7(RectangleF rect) : base(TurnToCircle(rect))
        {
        }

        public Figure7(Shape shape) : base(TurnToCircle(shape.Rectangle))
        {
        }

        // Конструктор по подразбиране – нужен при зареждане от файл
        public Figure7() : base(new RectangleF()) { }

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
        /// Рисува кръга на зададената
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            base.DrawSelf(grfx);
            var state = grfx.Save();
            grfx.Transform = TransformationMatrix;

            Color fill = Color.FromArgb(FillOpacity, FillColor.R, FillColor.G, FillColor.B);
            Brush brush = new SolidBrush(fill);
            Pen pen = new Pen(Color.Black, StrokeWidth);

            // кръг
            float size = Math.Min(Rectangle.Width, Rectangle.Height);
            float x = Rectangle.X;
            float y = Rectangle.Y;
            RectangleF circleBounds = new RectangleF(x, y, size, size);

            float cx = x + size / 2;
            float cy = y + size / 2;
            float radius = size / 2;

            grfx.FillEllipse(brush, circleBounds);
            grfx.DrawEllipse(pen, circleBounds);

            // хоризонтални
            float h1 = y + size * 0.15f;
            float h2 = y + size * 0.50f;
            float h3 = y + size * 0.85f;

            
            grfx.DrawLine(pen, x + size * 0.15f, h1, x + size * 0.85f , h1); // горна 
            grfx.DrawLine(pen, x , h2, x + size , h2);                      // централна
            grfx.DrawLine(pen, x + size * 0.15f, h3, x + size * 0.85f, h3); // долна

            // вертикална централна
            grfx.DrawLine(pen, cx, y , cx, y + size );

            grfx.Restore(state);
        }

         
    }
}