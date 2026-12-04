using System;
using System.Drawing;
using System.Windows.Forms;

namespace AcceleratedIdeas
{
    public class AIDayPanel : Panel
    {
        public DateTime Date { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Color BlendColor { get; set; } = Color.White;

        public AIDayPanel()
        {
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Height = 60;
            this.Width = 80;
        }

        public void RePaint()
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Brush b = new SolidBrush(BlendColor))
            {
                e.Graphics.FillRectangle(b, this.ClientRectangle);
            }
            using (Brush b = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString(Date.Day.ToString(), this.Font, b, 4, 4);
            }
        }
    }
}

