using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15_d
{

    
    public partial class Form1 : Form
    {
        Bitmap off_image;
        public class AdvImg
        {
            public Rectangle Dest = new Rectangle();
            public Rectangle Src = new Rectangle();
            public Bitmap img;

            public void drawmyimg(Graphics g)
            {
                g.DrawImage(img, Dest, Src, GraphicsUnit.Pixel);
            }
        }
        class imgActor
        {
            public Bitmap img;
            public int x, y;//, w, h;
        };
        public class cimage
        {
            public int x;
            public int y;
            public int ind_img;
            //public Bitmap img;
        }
        imgActor back = new imgActor();
        cimage hero = new cimage();
        imgActor block = new imgActor();
        List<imgActor> blocks = new List<imgActor>();
        List<imgActor> Back = new List<imgActor>();
        List<cimage> heros = new List<cimage>();

        Timer T = new Timer();
        List<Bitmap> himgs = new List<Bitmap>();
        public Form1()
        {
            InitializeComponent();
            for (int i = 0; i < 6; i++)
            {
                Bitmap img = new Bitmap("hero" + i.ToString() + ".png");
                himgs.Add(img);
            }
            this.Load += Form1_Load;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            T.Tick += T_Tick;
            T.Start();
        }
        bool isJumping = false;
        int jumpVelocity = 0;
        private void T_Tick(object sender, EventArgs e)
        {
            if (isJumping)
            {
                hero.y += jumpVelocity;
                jumpVelocity += 1; // gravity


                int groundY = blocks[0].y - hero.img.Height + 20;
                hero.img = new Bitmap("herojump.png");

                if (hero.y >= groundY)
                {
                    hero.y = groundY;
                    isJumping = false;
                    hero.img = new Bitmap("hero.png");
                }
            }
            // 
            // if (t == 1)
            // {
            //     for (int i = 0; i < blocks.Count; i++)
            //     {
            //         if (hero.y + hero.img.Height + 1 >= //blocks[i].y - 150)//- hero.img.Height + 20)
            //         {
            //             hero.y--;
            //             hero.img = new Bitmap//("herojump.png");
            //
            //             // t = 0;
            //
            //         }
            //         // else
            //         
            //
            //     }
            //     if (t == 2)
            //     {
            //
            //
            //     }
            // }
            // if (hero.y  >= 300 && t == 1)//- //hero.img.Height + 20)
            // {
            //     hero.y += 2;
            // }
            DrawDBuffer(this.CreateGraphics());

        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                hero.y -=5;
                hero.img = new Bitmap("hero.png");

            }
        }
        int t = 0;
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int zs = this.ClientSize.Width, ze = 0;
           // if (hero.x)
            {
                if (e.KeyCode == Keys.Right)
                {
                   // hero.x += 5;
                    for (int i = 0; i < Back.Count; i++)
                    {
                        Back[i].x -= 5;
                    }
                    for (int k = 0; k < blocks.Count; k++)
                    {
                        blocks[k].x -= 5;
                    }
                        //zs -= 5;
                    t = 0;
                }
                if (e.KeyCode == Keys.Left)
                {
                    hero.x -= 5;
                    for (int i = 0; i < Back.Count; i++)
                    {
                        Back[i].x += 5;
                    }
                    for (int k = 0; k < blocks.Count; k++)
                    {
                        blocks[k].x += 5;
                    }
                    //ze -= 5;
                    t = 0;
                }
            }

            //if (e.KeyCode == Keys.Up)
            //{
            //    hero.img = new Bitmap("herojump.png");
            //   // hero.y -= 7;
            //    t = 1;
            //}
            if (e.KeyCode == Keys.Up && !isJumping)
            {
                isJumping = true;
                jumpVelocity = -15; // jump force
                hero.img = new Bitmap("herojump.png");
            }



            this.Paint += Form1_Paint;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            off_image = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);

            for (int i = 0; i < 3; i++)
            {
                imgActor back = new imgActor();
                back.img = new Bitmap("0.png");
                back.x = i*this.ClientSize.Width;
                back.y = 0;
                Back.Add(back);
            }
            cimage hero = new cimage();

            hero.ind_img = himgs[0];
            hero.x = 20;

            for (int i=0;i<10;i++)
            {
                imgActor block = new imgActor();

                block.img = new Bitmap("block.png");
                block.x = i*block.img.Width;
                block.y = this.ClientSize.Height - block.img.Height;
                blocks.Add(block);
                hero.y = blocks[0].y - hero.ind_img.Height + 20;

            }
            heros.Add(hero);
            this.Paint += Form1_Paint;
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDBuffer(this.CreateGraphics());
        }

        void DrawDBuffer(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off_image);
            Drawscene(g2);
            g.DrawImage(off_image, 0, 0);
        }
        void Drawscene(Graphics g)
        {
            g.Clear(Color.Black);
            for (int i = 0; i < Back.Count; i++)
            {
                g.DrawImage(Back[i].img, Back[i].x, Back[i].y);
            }
            for (int i = 0; i < heros.Count; i++)
            {
                cimage ptrav = heros[i];
                g.DrawImage(himgs[ptrav.ind_img], ptrav.x, ptrav.y);
            }
            for (int i = 0; i < blocks.Count; i++)
            {
                g.DrawImage(blocks[i].img, blocks[i].x, blocks[i].y);
            }
        }
    }
}
