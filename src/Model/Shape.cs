using Draw.src.Model;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.Json.Serialization;

namespace Draw
{
    /// <summary>
    /// Базовия клас на примитивите, който съдържа общите характеристики на примитивите.
    /// </summary>
    [JsonConverter(typeof(ConvertShapeJson))]
    public abstract class Shape
    {
        #region Constructors

        public Shape()
        {
        }

        public Shape(RectangleF rect)
        {
            rectangle = rect;
        }

        public Shape(Shape shape)
        {
            this.Height = shape.Height;
            this.Width = shape.Width;
            this.Location = shape.Location;
            this.rectangle = shape.rectangle;

            this.FillColor = shape.FillColor;
            this.FillOpacity = shape.FillOpacity;
        }
        #endregion

        #region Properties

        /// <summary>
        /// Обхващащ правоъгълник на елемента.
        /// </summary> 
        private RectangleF rectangle;
        [JsonInclude]
        public virtual RectangleF Rectangle
        {
            get { return rectangle; }
            set { rectangle = value; }
        }

        /// <summary>
        /// Широчина на елемента.
        /// </summary>
        [JsonInclude]
        public virtual float Width
        {
            get { return Rectangle.Width; }
            set { rectangle.Width = value; }
        }

        /// <summary>
        /// Височина на елемента.
        /// </summary>
        [JsonInclude]
        public virtual float Height
        {
            get { return Rectangle.Height; }
            set { rectangle.Height = value; }
        }

        /// <summary>
        /// Горен ляв ъгъл на елемента.
        /// </summary>
        [JsonInclude]
        public virtual PointF Location
        {
            get { return Rectangle.Location; }
            set { rectangle.Location = value; }
        }

        /// <summary>
        /// Цвят на елемента.
        /// </summary>
        private Color fillColor;
        [JsonInclude]
        public virtual Color FillColor
        {
            get { return fillColor; }
            set { fillColor = value; }
        }

        /// <summary>
        /// Цвят на контура.
        /// </summary>
        private Color strokeColor;
        [JsonInclude]
        public virtual Color StrokeColor
        {
            get { return strokeColor; }
            set { strokeColor = value; }
        }

        /// <summary>
        /// Дебелина на контура.
        /// </summary>
        private float strokeWidth;
        [JsonInclude]
        public virtual float StrokeWidth
        {
            get { return strokeWidth; }
            set { strokeWidth = value; }
        }

        /// <summary>
        /// Определя прозрачност.
        /// </summary>
        private int fillOpacity = 255;
        [JsonInclude]
        public virtual int FillOpacity
        {
            get { return fillOpacity; }
            set { fillOpacity = value; }
        }

        /// <summary>
        /// Завърта фигурата.
        /// </summary>
        private int rotateShape = 0;
        [JsonInclude]
        public virtual int RotateShape
        {
            get { return rotateShape; }
            set { rotateShape = value; }
        }

        private Matrix transformationMatrix = new Matrix();
        [JsonInclude]
        public virtual Matrix TransformationMatrix
        {
            get { return transformationMatrix; }
            set { transformationMatrix = value; }
        }

        /// <summary>
        /// Мащабира фигурата.
        /// </summary>
        public virtual void ScaleShape(float scaleX, float scaleY)
        {
            PointF center = new PointF(Location.X + Width / 2, Location.Y + Height / 2);
            TransformationMatrix.Translate(-center.X, -center.Y, MatrixOrder.Append);
            TransformationMatrix.Scale(scaleX, scaleY, MatrixOrder.Append);
            TransformationMatrix.Translate(center.X, center.Y, MatrixOrder.Append);
        }

        public virtual void Move(int x, int y)
        {
            Rectangle = new RectangleF(Rectangle.X + x, Rectangle.Y + y, Rectangle.Width, Rectangle.Height);
        }

        #endregion


        /// <summary>
        /// Проверка дали точка point принадлежи на елемента.
        /// </summary>
        /// <param name="point">Точка</param>
        /// <returns>Връща true, ако точката принадлежи на елемента и
        /// false, ако не пренадлежи</returns>
        public virtual bool Contains(PointF point)
        {
            return Rectangle.Contains(point.X, point.Y);
        }

        /// <summary>
        /// Визуализира елемента.
        /// </summary>
        /// <param name="grfx">Къде да бъде визуализиран елемента.</param>
        public virtual void DrawSelf(Graphics grfx)
        {
            // shape.Rectangle.Inflate(shape.BorderWidth, shape.BorderWidth);
        }

    }
}
