using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace P2
{
    public partial class Form1 : Form
    {
        // Настройки рисования
        private Color penColor = Color.Black;   // текущий цвет
        private int penWidth = 3;               // текущая толщина

        // Что уже нарисовано
        private Bitmap canvas;                  // холст — хранит рисунок между движениями мыши
        private Graphics g;                     // рисовалка поверх холста

        // Для линии "от точки к точке" при движении мыши
        private Point lastPoint;
        private bool isDrawing = false;

        public Form1()
        {
            InitializeComponent();
            SetupCanvas();
            SetupUi();
        }

        // Холст: белое полотно ровно по размеру клиентской области формы
        private void SetupCanvas()
        {
            canvas = new Bitmap(ClientSize.Width, ClientSize.Height);
            g = Graphics.FromImage(canvas);
            g.Clear(Color.White);
        }

        // Три кнопки и метка толщины — без конструктора, кодом
        private void SetupUi()
        {
            Text = "Простой рисунок";
            BackColor = Color.White;
            ClientSize = new Size(640, 480);
            StartPosition = FormStartPosition.CenterScreen;

            var btnClear = new Button { Text = "Очистить", Location = new Point(12, 12), AutoSize = true };
            var btnColor = new Button { Text = "Цвет", Location = new Point(92, 12), AutoSize = true };
            var btnWidth = new Button { Text = "Толщина", Location = new Point(152, 12), AutoSize = true };
            var lblWidth = new Label { Text = "3 px", Location = new Point(222, 15), AutoSize = true };

            btnClear.Click += (s, e) => { g.Clear(Color.White); Refresh(); };
            btnColor.Click += (s, e) =>
            {
                var dlg = new ColorDialog { Color = penColor };
                if (dlg.ShowDialog() == DialogResult.OK) penColor = dlg.Color;
            };
            btnWidth.Click += (s, e) =>
            {
                // Простейший выбор толщины без второй формы: 2 / 4 / 8 по кругу
                penWidth = penWidth == 2 ? 4 : (penWidth == 4 ? 8 : 2);
                lblWidth.Text = penWidth + " px";
            };

            Controls.Add(btnClear);
            Controls.Add(btnColor);
            Controls.Add(btnWidth);
            Controls.Add(lblWidth);

            // Рисование — на самой форме (клиентская область под кнопками)
            MouseDown += OnMouseDown;
            MouseMove += OnMouseMove;
            MouseUp += OnMouseUp;
            Paint += OnPaint;
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                lastPoint = e.Location;
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            // Линия от предыдущей точки к текущей — на холст, сразу и навсегда
            g.DrawLine(new Pen(penColor, penWidth) { StartCap = LineCap.Round, EndCap = LineCap.Round },
                       lastPoint, e.Location);
            lastPoint = e.Location;
            Refresh();          // перерисовать форму → OnPaint возьмёт canvas
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) isDrawing = false;
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            // Весь рисунок живёт в canvas: форма просто показывает его
            e.Graphics.DrawImageUnscaled(canvas, 0, 0);
        }

        // При изменении размера формы — перенести рисунок на новый холст
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (canvas == null) return;
            var newCanvas = new Bitmap(ClientSize.Width, ClientSize.Height);
            using (var gr = Graphics.FromImage(newCanvas))
            {
                gr.Clear(Color.White);
                gr.DrawImageUnscaled(canvas, 0, 0);
            }
            g.Dispose();
            canvas = newCanvas;
            g = Graphics.FromImage(canvas);
            Refresh();
        }

        // Освободить холст при закрытии (иначе файл .bmp в памяти не отпустится)
        
    }
}
