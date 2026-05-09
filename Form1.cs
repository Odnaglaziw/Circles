
    using System.Net.Sockets;
    using System.Timers;

    namespace Circles
    {
        public partial class Form1 : Form
        {
        private static DateTime fpsDate, lastFrame;
        private Int16 fps = 0;
        private static List<Circle> circles = new List<Circle>();
        private static List<Circle> deadCircles = new List<Circle>();
        private long Col = 0;
        private bool left = false;
        string Mode = "Full Check";
        private bool tabPressed = false;
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;
            this.MouseMove += Form1_MouseMove;
            this.MouseClick += Form1_MouseClick;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) left = false;
            };
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) left = true;
            };
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            tabPressed = false;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab && !tabPressed)
            {
                tabPressed = true;

                if (Mode == "Full Check")
                {
                    Mode = "Unique Pairs";
                }
                else if (Mode == "Unique Pairs")
                {
                    Mode = "Full Check";
                }
            }
        }

        private void Form1_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Vector2D position = new Vector2D((double)e.X, (double)e.Y);
                Circle circle = new Circle(position);
                circle.OnDead += Circle_OnDead;
                circles.Add(circle);
            }
        }

        private void Form1_MouseMove(object? sender, MouseEventArgs e)
        {
            if (left)
            {
                Vector2D position = new Vector2D((double)e.X, (double)e.Y);
                Circle circle = new Circle(position);
                circle.OnDead += Circle_OnDead;
                circles.Add(circle);
            }
        }

        private void Circle_OnDead(Circle obj)
        {
            deadCircles.Add(obj);
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            if ((DateTime.Now - fpsDate).TotalMilliseconds > 1000)
            {
                this.Text = $"fps = {fps}; Circles = {circles.Count}; Collisions = {Col}; Mode = {Mode}";
                fpsDate = DateTime.Now;
                fps = 0;
            }
            foreach (var circle in circles)
            {
                circle.Draw(e.Graphics);
            }
            lastFrame = DateTime.Now;
            fps++;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fpsDate = DateTime.Now;
            lastFrame = DateTime.Now;
            Update();
        }
        private void Update()
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer()
            {
                Interval = 1,
                Enabled = true,
            };
            timer.Tick += (s, e) =>
            {
                Col = 0;
                foreach (var circle in circles)
                {
                    circle.Move(this.ClientRectangle, (float)(DateTime.Now - lastFrame).TotalSeconds);
                }
                if (Mode == "Full Check")
                {
                    foreach (var one in circles)
                    {
                        foreach (var two in circles)
                        {
                            if (!one.Equals(two))
                            {
                                Circle.CollisionCheck(one, two);
                                Col++;
                            }
                        }
                    }
                }
                else if (Mode == "Unique Pairs")
                {
                    for (int i = 0; i < circles.Count; i++)
                    {
                        for (int j = i + 1; j < circles.Count; j++)
                        {
                            if (!circles[i].Equals(circles[j]))
                            {
                                Circle.CollisionCheck(circles[i], circles[j]);
                                Col++;
                            }
                        }
                    }
                }
                foreach(var circle in deadCircles)
                {
                    circles.Remove(circle);
                }
                deadCircles.Clear();
                Invalidate();
            };
        }
        }
    }
