using Draw.src.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace Draw
{
    /// <summary>
    /// Класът, който ще бъде използван при управляване на диалога.
    /// </summary>
    public class DialogProcessor : DisplayProcessor
	{
		#region Constructor

		public DialogProcessor()
		{
		}

		#endregion

		#region Properties

		/// <summary>
		/// Избран елемент.
		/// </summary>
		private Shape selection;
		public Shape Selection
		{
			get { return selection; }
			set { selection = value; }
		}

		/// <summary>
		/// Дали в момента диалога е в състояние на "влачене" на избрания елемент.
		/// </summary>
		private bool isDragging;
		public bool IsDragging
		{
			get { return isDragging; }
			set { isDragging = value; }
		}

		/// <summary>
		/// Последна позиция на мишката при "влачене".
		/// Използва се за определяне на вектора на транслация.
		/// </summary>
		private PointF lastLocation;
		public PointF LastLocation
		{
			get { return lastLocation; }
			set { lastLocation = value; }
		}

		#endregion

		/// <summary>
		/// Добавя примитив - правоъгълник на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomRectangle()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			RectangleShape rect = new RectangleShape(new Rectangle(x, y, 100, 200));
			rect.FillColor = Color.White;

			ShapeList.Add(rect);

            //GroupAllShapes();
        }
		/// <summary>
		/// Добавя примитив - елипса на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomEllipse()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			EllipseShape ellipse = new EllipseShape(new Rectangle(x, y, 100, 200));

			ellipse.FillColor = Color.White;
			ellipse.StrokeColor = Color.Black;
			ellipse.StrokeWidth = 10;

			ShapeList.Add(ellipse);

            ///GroupAllShapes();
        }
		/// <summary>
		/// Добавя примитив - триъгълник на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomTriangle()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			TriangleShape triangle = new TriangleShape(new Rectangle(x, y, 100, 200));

			triangle.FillColor = Color.White;
			triangle.StrokeColor = Color.Black;
			triangle.StrokeWidth = 5;

			ShapeList.Add(triangle);
            //GroupAllShapes();
        }

        public void AddRandomCircle()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            CircleShape circle = new CircleShape(new Rectangle(x, y, 100, 200));

            circle.FillColor = Color.White;
            circle.StrokeColor = Color.Black;
            circle.StrokeWidth = 1;

            ShapeList.Add(circle);
        }

        public void AddRandomSegment()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			SegmentShape segment = new SegmentShape(new RectangleF(x, y, 100, 200));

			segment.FillColor = Color.White;
			segment.StrokeColor = Color.Black;
			segment.StrokeWidth = 5;

			ShapeList.Add(segment);

			//GroupAllShapes();
		}

        public void AddRandomFigure7()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            Figure7 circle = new Figure7(new Rectangle(x, y, 100, 200));

            circle.FillColor = Color.White;
            circle.StrokeColor = Color.Black;
            circle.StrokeWidth = 1;

            ShapeList.Add(circle);
        }

        /// <summary>
        /// Променя размера на избраната фигура
        /// </summary>
        public void Scale(float scaleX, float scaleY)
		{
			if (Selection != null)
			{
				Selection.ScaleShape(scaleX, scaleY);
			}
		}
		/// <summary>
		/// Проверява дали дадена точка е в елемента.
		/// Обхожда в ред обратен на визуализацията с цел намиране на
		/// "най-горния" елемент т.е. този който виждаме под мишката.
		/// </summary>
		/// <param name="point">Указана точка</param>
		/// <returns>Елемента на изображението, на който принадлежи дадената точка.</returns>
		public Shape ContainsPoint(PointF point)
		{
			for (int i = ShapeList.Count - 1; i >= 0; i--)
			{
				if (ShapeList[i].Contains(point))
				{
					ShapeList[i].FillColor = Color.Red;

					return ShapeList[i];
				}
			}
			return null;
		}

		/// <summary>
		/// Транслация на избраният елемент на вектор определен от <paramref name="p>p</paramref>
		/// </summary>
		/// <param name="p">Вектор на транслация.</param>
		public void TranslateTo(PointF p)
		{
			if (selection != null)
			{
				selection.Location = new PointF(selection.Location.X + p.X - lastLocation.X, selection.Location.Y + p.Y - lastLocation.Y);
				lastLocation = p;
			}
		}

		public void DeleteSelectedShape()
		{
			if (Selection != null)
			{
				ShapeList.Remove(Selection);
				Selection = null;
			}
		}

		public void SaveShapesFile(List<Shape> shapes, string path)
		{
			var options = new JsonSerializerOptions
			{
				WriteIndented = true,
				Converters = 
				{ 
					new ConvertShapeJson(),
					new ConvertColorJson(),
					new ConvertMatrixJson(),
                }
			};

			var json = JsonSerializer.Serialize(shapes, options);
			File.WriteAllText(path, json);
		}

		public List<Shape> OpenShapesFile(string path)
		{
			var options = new JsonSerializerOptions
			{
                Converters =
                {
                    new ConvertShapeJson(),
                    new ConvertColorJson(),
                    new ConvertMatrixJson(),
                }
            };

			var json = File.ReadAllText(path);
			return JsonSerializer.Deserialize<List<Shape>>(json, options);
		}
	}
}
