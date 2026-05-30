using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoligonGUI3102026B
{
    public partial class Form1 : Form
    {
        private readonly List<Tacka> _points = new List<Tacka>();
        public Form1()
        {
            InitializeComponent();

            // Subscribe to the panel Paint event so drawings persist across repaints
            panel1.Paint += Panel1_Paint;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Example: add a point when button clicked (optional)
            AddPoint(new Tacka(100, 100));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Add initial point and request repaint
            Tacka prva = new Tacka(1, 1);
            AddPoint(prva);
        }

        // Adds a point to the list and invalidates the panel to trigger repaint
        public void AddPoint(Tacka t)
        {
            _points.Add(t);
            panel1.Invalidate();
        }

        // Paint event draws all stored points
        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var t in _points)
            {
                Crtaj(e.Graphics, t);
            }
        }

        // Draw a single point on the provided Graphics. Coordinates are translated
        // so (0,0) is bottom-left of the panel (y inverted).
        public void Crtaj(Graphics dr, Tacka t)
        {
            int panelHeight = panel1.ClientSize.Height;
            int x = (int)(t.x - 2);
            int y = panelHeight - (int)t.y - 2;

            using (var cetka = new SolidBrush(Color.Red))
            {
                dr.FillEllipse(cetka, x, y, 8, 8);
            }
        }
    }
}
