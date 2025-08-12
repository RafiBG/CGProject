using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Draw
{
	/// <summary>
	/// Върху главната форма е поставен потребителски контрол,
	/// в който се осъществява визуализацията
	/// </summary>
	public partial class MainForm : Form
	{
		/// <summary>
		/// Агрегирания диалогов процесор във формата улеснява манипулацията на модела.
		/// </summary>
		private DialogProcessor dialogProcessor = new DialogProcessor();

		private List<Shape> Shapes = new List<Shape>();
		private List<Shape> SelectedShapes = new List<Shape>();
		
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}

		/// <summary>
		/// Изход от програмата. Затваря главната форма, а с това и програмата.
		/// </summary>
		void ExitToolStripMenuItemClick(object sender, EventArgs e)
		{
			Close();
		}
		
		/// <summary>
		/// Събитието, което се прихваща, за да се превизуализира при изменение на модела.
		/// </summary>
		void ViewPortPaint(object sender, PaintEventArgs e)
		{
			dialogProcessor.ReDraw(sender, e);
		}
		
		/// <summary>
		/// Бутон, който поставя на произволно място правоъгълник със зададените размери.
		/// Променя се лентата със състоянието и се инвалидира контрола, в който визуализираме.
		/// </summary>
		void DrawRectangleSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomRectangle();
			
			statusBar.Items[0].Text = "Последно действие: Рисуване на правоъгълник";
			
			viewPort.Invalidate();
		}

		/// <summary>
		/// Прихващане на координатите при натискането на бутон на мишката и проверка (в обратен ред) дали не е
		/// щракнато върху елемент. Ако е така то той се отбелязва като селектиран и започва процес на "влачене".
		/// Промяна на статуса и инвалидиране на контрола, в който визуализираме.
		/// Реализацията се диалогът с потребителя, при който се избира "най-горния" елемент от екрана.
		/// </summary>
		void ViewPortMouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (pickUpSpeedButton.Checked) {
				dialogProcessor.Selection = dialogProcessor.ContainsPoint(e.Location);
				if (dialogProcessor.Selection != null) {
					statusBar.Items[0].Text = "Последно действие: Селекция на примитив";
					dialogProcessor.IsDragging = true;
					dialogProcessor.LastLocation = e.Location;
					viewPort.Invalidate();
				}
			}
		}

		/// <summary>
		/// Прихващане на преместването на мишката.
		/// Ако сме в режм на "влачене", то избрания елемент се транслира.
		/// </summary>
		void ViewPortMouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (dialogProcessor.IsDragging) {
				if (dialogProcessor.Selection != null) statusBar.Items[0].Text = "Последно действие: Влачене";
				dialogProcessor.TranslateTo(e.Location);
				viewPort.Invalidate();
			}
		}

		/// <summary>
		/// Прихващане на отпускането на бутона на мишката.
		/// Излизаме от режим "влачене".
		/// </summary>
		void ViewPortMouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			dialogProcessor.IsDragging = false;
		}

        private void drawEllipseSpeedButton_Click_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomEllipse();

            statusBar.Items[0].Text = "Последно действие: Рисуване на елипса";

            viewPort.Invalidate();
        }

        private void colorPickerSpeedButton_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                if (dialogProcessor.Selection != null)
                {
                    dialogProcessor.Selection.FillColor = colorDialog1.Color;
                }

                viewPort.Invalidate();
            }
        }

        private void drawTriangleSpeedButton_Click_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomTriangle();

            statusBar.Items[0].Text = "Последно действие: Рисуване на триъгълник";

            viewPort.Invalidate();
        }

        private void drawSegmentSpeedButton_Click_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomSegment();

            statusBar.Items[0].Text = "Последно действие: Рисуване на отсечка";

            viewPort.Invalidate();
        }

        private void RotatePrimitivSpeedButton_Click(object sender, EventArgs e)
        {
			if (dialogProcessor.Selection != null)
			{
				dialogProcessor.Selection.TransformationMatrix.RotateAt(
					30, new PointF(
						dialogProcessor.Selection.Location.X + dialogProcessor.Selection.Width / 2,
						dialogProcessor.Selection.Location.Y + dialogProcessor.Selection.Height / 2)
					);
			}
			viewPort.Invalidate();
        }

        private void opacityTextBox1_TextChanged(object sender, EventArgs e)
        {
			if (dialogProcessor.Selection != null)
			{
                int opacityNum;
                if (int.TryParse(opacityTextBox1.Text, out opacityNum)) 
				{
					// ако числото не е между 0 - 255 да не крашва
					opacityNum = Math.Max(0, Math.Min(255, opacityNum));
                    dialogProcessor.Selection.FillOpacity = opacityNum;
                }
				else 
				{
					dialogProcessor.Selection.FillOpacity = 255;
				}
            }
            viewPort.Invalidate();
        }

        private void opacityTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyNumbers(sender, e);
        }

        private void strokeWidthTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection != null)
            {
                if (int.TryParse(strokeWidthTextBox2.Text, out int strokeWidth) && strokeWidth > 0)
                {
                    dialogProcessor.Selection.StrokeWidth = strokeWidth;
                }
                else
                {
                    dialogProcessor.Selection.StrokeWidth = 10; //ако е невалидно число да бъде 10
                }
            }
            viewPort.Invalidate();
        }

        private void strokeWidthTextBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
			OnlyNumbers(sender, e);
        }

		// Само числа да се записват
		private void OnlyNumbers(object sender, KeyPressEventArgs e) 
		{
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void scaleUpToolStripButton_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection != null)
            {
                dialogProcessor.Scale(1.1f, 1.1f);
            }
            viewPort.Invalidate();
        }

        private void scaleDownToolStripButton1_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection != null)
            {
                dialogProcessor.Scale(0.9f, 0.9f);
            }
            viewPort.Invalidate();
        }

        private void DeleteToolStripButton1_Click(object sender, EventArgs e)
        {
			if (dialogProcessor.Selection != null)
			{
				dialogProcessor.DeleteSelectedShape();

				dialogProcessor.Selection = null;
			}
			viewPort.Invalidate();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (saveFileDialog1.ShowDialog() == DialogResult.OK)
			{
                dialogProcessor.SaveShapesFile(dialogProcessor.ShapeList, saveFileDialog1.FileName);
            }

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
			if (openFileDialog1.ShowDialog() == DialogResult.OK)
			{
				dialogProcessor.ShapeList = dialogProcessor.OpenShapesFile(openFileDialog1.FileName);
                viewPort.Invalidate();
            }
        }

        private void drawCircleSpeedButton_Click_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomCircle();

            statusBar.Items[0].Text = "Последно действие: Рисуване на кръг";

            viewPort.Invalidate();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomFigure7();

            statusBar.Items[0].Text = "Последно действие: Рисуване на кръг";

            viewPort.Invalidate();
        }
    }
}
