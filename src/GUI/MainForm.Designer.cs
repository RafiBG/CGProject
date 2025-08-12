namespace Draw
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.currentStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.speedMenu = new System.Windows.Forms.ToolStrip();
            this.pickUpSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawSegmentSpeedButton_Click = new System.Windows.Forms.ToolStripButton();
            this.drawRectangleSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawEllipseSpeedButton_Click = new System.Windows.Forms.ToolStripButton();
            this.drawTriangleSpeedButton_Click = new System.Windows.Forms.ToolStripButton();
            this.drawCircleSpeedButton_Click = new System.Windows.Forms.ToolStripButton();
            this.colorPickerSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.RotatePrimitivSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.scaleUpToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.scaleDownToolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.DeleteToolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.opacityLabel = new System.Windows.Forms.Label();
            this.strokeWidthTextBox2 = new System.Windows.Forms.TextBox();
            this.strokeLabel = new System.Windows.Forms.Label();
            this.opacityTextBox1 = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.viewPort = new Draw.DoubleBufferedPanel();
            this.mainMenu.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.speedMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.imageToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.mainMenu.Size = new System.Drawing.Size(924, 28);
            this.mainMenu.TabIndex = 1;
            this.mainMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.openToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(49, 24);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // imageToolStripMenuItem
            // 
            this.imageToolStripMenuItem.Name = "imageToolStripMenuItem";
            this.imageToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.imageToolStripMenuItem.Text = "Image";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(142, 26);
            this.aboutToolStripMenuItem.Text = "About...";
            // 
            // statusBar
            // 
            this.statusBar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentStatusLabel});
            this.statusBar.Location = new System.Drawing.Point(0, 499);
            this.statusBar.Name = "statusBar";
            this.statusBar.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusBar.Size = new System.Drawing.Size(924, 22);
            this.statusBar.TabIndex = 2;
            this.statusBar.Text = "statusStrip1";
            // 
            // currentStatusLabel
            // 
            this.currentStatusLabel.Name = "currentStatusLabel";
            this.currentStatusLabel.Size = new System.Drawing.Size(0, 16);
            // 
            // speedMenu
            // 
            this.speedMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.speedMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pickUpSpeedButton,
            this.drawSegmentSpeedButton_Click,
            this.drawRectangleSpeedButton,
            this.drawEllipseSpeedButton_Click,
            this.drawTriangleSpeedButton_Click,
            this.drawCircleSpeedButton_Click,
            this.toolStripButton1,
            this.colorPickerSpeedButton,
            this.RotatePrimitivSpeedButton,
            this.scaleUpToolStripButton,
            this.scaleDownToolStripButton1,
            this.DeleteToolStripButton1});
            this.speedMenu.Location = new System.Drawing.Point(0, 28);
            this.speedMenu.Name = "speedMenu";
            this.speedMenu.Size = new System.Drawing.Size(924, 27);
            this.speedMenu.TabIndex = 3;
            this.speedMenu.Text = "toolStrip1";
            // 
            // pickUpSpeedButton
            // 
            this.pickUpSpeedButton.CheckOnClick = true;
            this.pickUpSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pickUpSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("pickUpSpeedButton.Image")));
            this.pickUpSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pickUpSpeedButton.Name = "pickUpSpeedButton";
            this.pickUpSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.pickUpSpeedButton.Text = "toolStripButton1";
            // 
            // drawSegmentSpeedButton_Click
            // 
            this.drawSegmentSpeedButton_Click.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawSegmentSpeedButton_Click.Image = ((System.Drawing.Image)(resources.GetObject("drawSegmentSpeedButton_Click.Image")));
            this.drawSegmentSpeedButton_Click.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawSegmentSpeedButton_Click.Name = "drawSegmentSpeedButton_Click";
            this.drawSegmentSpeedButton_Click.Size = new System.Drawing.Size(29, 24);
            this.drawSegmentSpeedButton_Click.Text = "draw Segment";
            this.drawSegmentSpeedButton_Click.Click += new System.EventHandler(this.drawSegmentSpeedButton_Click_Click);
            // 
            // drawRectangleSpeedButton
            // 
            this.drawRectangleSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawRectangleSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawRectangleSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawRectangleSpeedButton.Name = "drawRectangleSpeedButton";
            this.drawRectangleSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawRectangleSpeedButton.Text = "DrawRectangleButton";
            this.drawRectangleSpeedButton.Click += new System.EventHandler(this.DrawRectangleSpeedButtonClick);
            // 
            // drawEllipseSpeedButton_Click
            // 
            this.drawEllipseSpeedButton_Click.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawEllipseSpeedButton_Click.Image = ((System.Drawing.Image)(resources.GetObject("drawEllipseSpeedButton_Click.Image")));
            this.drawEllipseSpeedButton_Click.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawEllipseSpeedButton_Click.Name = "drawEllipseSpeedButton_Click";
            this.drawEllipseSpeedButton_Click.Size = new System.Drawing.Size(29, 24);
            this.drawEllipseSpeedButton_Click.Text = "draw Ellipse";
            this.drawEllipseSpeedButton_Click.Click += new System.EventHandler(this.drawEllipseSpeedButton_Click_Click);
            // 
            // drawTriangleSpeedButton_Click
            // 
            this.drawTriangleSpeedButton_Click.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawTriangleSpeedButton_Click.Image = ((System.Drawing.Image)(resources.GetObject("drawTriangleSpeedButton_Click.Image")));
            this.drawTriangleSpeedButton_Click.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawTriangleSpeedButton_Click.Name = "drawTriangleSpeedButton_Click";
            this.drawTriangleSpeedButton_Click.Size = new System.Drawing.Size(29, 24);
            this.drawTriangleSpeedButton_Click.Text = "Triangle";
            this.drawTriangleSpeedButton_Click.Click += new System.EventHandler(this.drawTriangleSpeedButton_Click_Click);
            // 
            // drawCircleSpeedButton_Click
            // 
            this.drawCircleSpeedButton_Click.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawCircleSpeedButton_Click.Image = ((System.Drawing.Image)(resources.GetObject("drawCircleSpeedButton_Click.Image")));
            this.drawCircleSpeedButton_Click.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawCircleSpeedButton_Click.Name = "drawCircleSpeedButton_Click";
            this.drawCircleSpeedButton_Click.Size = new System.Drawing.Size(29, 24);
            this.drawCircleSpeedButton_Click.Text = "Circle";
            this.drawCircleSpeedButton_Click.Click += new System.EventHandler(this.drawCircleSpeedButton_Click_Click);
            // 
            // colorPickerSpeedButton
            // 
            this.colorPickerSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.colorPickerSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("colorPickerSpeedButton.Image")));
            this.colorPickerSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.colorPickerSpeedButton.Name = "colorPickerSpeedButton";
            this.colorPickerSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.colorPickerSpeedButton.Text = "color Picker";
            this.colorPickerSpeedButton.Click += new System.EventHandler(this.colorPickerSpeedButton_Click);
            // 
            // RotatePrimitivSpeedButton
            // 
            this.RotatePrimitivSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.RotatePrimitivSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("RotatePrimitivSpeedButton.Image")));
            this.RotatePrimitivSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.RotatePrimitivSpeedButton.Name = "RotatePrimitivSpeedButton";
            this.RotatePrimitivSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.RotatePrimitivSpeedButton.Text = "toolStripButton1";
            this.RotatePrimitivSpeedButton.Click += new System.EventHandler(this.RotatePrimitivSpeedButton_Click);
            // 
            // scaleUpToolStripButton
            // 
            this.scaleUpToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleUpToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("scaleUpToolStripButton.Image")));
            this.scaleUpToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleUpToolStripButton.Name = "scaleUpToolStripButton";
            this.scaleUpToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.scaleUpToolStripButton.Text = "Scale Up";
            this.scaleUpToolStripButton.Click += new System.EventHandler(this.scaleUpToolStripButton_Click);
            // 
            // scaleDownToolStripButton1
            // 
            this.scaleDownToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.scaleDownToolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("scaleDownToolStripButton1.Image")));
            this.scaleDownToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.scaleDownToolStripButton1.Name = "scaleDownToolStripButton1";
            this.scaleDownToolStripButton1.Size = new System.Drawing.Size(29, 24);
            this.scaleDownToolStripButton1.Text = "Scale Down";
            this.scaleDownToolStripButton1.Click += new System.EventHandler(this.scaleDownToolStripButton1_Click);
            // 
            // DeleteToolStripButton1
            // 
            this.DeleteToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DeleteToolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("DeleteToolStripButton1.Image")));
            this.DeleteToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DeleteToolStripButton1.Name = "DeleteToolStripButton1";
            this.DeleteToolStripButton1.Size = new System.Drawing.Size(29, 24);
            this.DeleteToolStripButton1.Text = "Delete shape";
            this.DeleteToolStripButton1.Click += new System.EventHandler(this.DeleteToolStripButton1_Click);
            // 
            // opacityLabel
            // 
            this.opacityLabel.AutoSize = true;
            this.opacityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.opacityLabel.Location = new System.Drawing.Point(614, 55);
            this.opacityLabel.Name = "opacityLabel";
            this.opacityLabel.Size = new System.Drawing.Size(120, 20);
            this.opacityLabel.TabIndex = 6;
            this.opacityLabel.Text = "Прозрачност";
            // 
            // strokeWidthTextBox2
            // 
            this.strokeWidthTextBox2.Location = new System.Drawing.Point(744, 78);
            this.strokeWidthTextBox2.Name = "strokeWidthTextBox2";
            this.strokeWidthTextBox2.Size = new System.Drawing.Size(168, 22);
            this.strokeWidthTextBox2.TabIndex = 7;
            this.strokeWidthTextBox2.TextChanged += new System.EventHandler(this.strokeWidthTextBox2_TextChanged);
            this.strokeWidthTextBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.strokeWidthTextBox2_KeyPress);
            // 
            // strokeLabel
            // 
            this.strokeLabel.AutoSize = true;
            this.strokeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.strokeLabel.Location = new System.Drawing.Point(740, 55);
            this.strokeLabel.Name = "strokeLabel";
            this.strokeLabel.Size = new System.Drawing.Size(172, 20);
            this.strokeLabel.TabIndex = 8;
            this.strokeLabel.Text = "Дебелина на линия";
            // 
            // opacityTextBox1
            // 
            this.opacityTextBox1.Location = new System.Drawing.Point(618, 78);
            this.opacityTextBox1.Name = "opacityTextBox1";
            this.opacityTextBox1.Size = new System.Drawing.Size(116, 22);
            this.opacityTextBox1.TabIndex = 5;
            this.opacityTextBox1.TextChanged += new System.EventHandler(this.opacityTextBox1_TextChanged);
            this.opacityTextBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.opacityTextBox1_KeyPress);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(29, 24);
            this.toolStripButton1.Text = "Figure7";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // viewPort
            // 
            this.viewPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewPort.Location = new System.Drawing.Point(0, 55);
            this.viewPort.Margin = new System.Windows.Forms.Padding(5);
            this.viewPort.Name = "viewPort";
            this.viewPort.Size = new System.Drawing.Size(924, 444);
            this.viewPort.TabIndex = 4;
            this.viewPort.Paint += new System.Windows.Forms.PaintEventHandler(this.ViewPortPaint);
            this.viewPort.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseDown);
            this.viewPort.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseMove);
            this.viewPort.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseUp);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 521);
            this.Controls.Add(this.strokeLabel);
            this.Controls.Add(this.strokeWidthTextBox2);
            this.Controls.Add(this.opacityLabel);
            this.Controls.Add(this.opacityTextBox1);
            this.Controls.Add(this.viewPort);
            this.Controls.Add(this.speedMenu);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.mainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mainMenu;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Draw";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.speedMenu.ResumeLayout(false);
            this.speedMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		
		private System.Windows.Forms.ToolStripStatusLabel currentStatusLabel;
		private Draw.DoubleBufferedPanel viewPort;
		private System.Windows.Forms.ToolStripButton pickUpSpeedButton;
		private System.Windows.Forms.ToolStripButton drawRectangleSpeedButton;
		private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem imageToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
		private System.Windows.Forms.ToolStrip speedMenu;
		private System.Windows.Forms.StatusStrip statusBar;
		private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripButton drawEllipseSpeedButton_Click;
        private System.Windows.Forms.ToolStripButton colorPickerSpeedButton;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ToolStripButton drawTriangleSpeedButton_Click;
        private System.Windows.Forms.ToolStripButton drawSegmentSpeedButton_Click;
        private System.Windows.Forms.ToolStripButton RotatePrimitivSpeedButton;
        private System.Windows.Forms.Label opacityLabel;
        private System.Windows.Forms.TextBox strokeWidthTextBox2;
        private System.Windows.Forms.Label strokeLabel;
        private System.Windows.Forms.ToolStripButton scaleUpToolStripButton;
        private System.Windows.Forms.ToolStripButton scaleDownToolStripButton1;
        private System.Windows.Forms.TextBox opacityTextBox1;
        private System.Windows.Forms.ToolStripButton DeleteToolStripButton1;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripButton drawCircleSpeedButton_Click;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
    }
}
