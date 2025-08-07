using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace democovay
{
    public class quyluat
    {
        public Button btn;
        public TextBox tex = new TextBox();
        public Image anhgoc;
        public int sodiemtrang=0;
        public int sodiemcuaden = 0;

        public quyluat()
        {

        }
        ~quyluat()
        {

        }
        public Button datkhiquantrang(Button nut)
        {

            int c = 3;
            nut.Text = c.ToString();
            nut.ForeColor = Color.White;
            return nut;
        }
        public Button datkhiquanden(Button nut)
        {
            int c = 1;
            nut.Text = c.ToString();
            nut.ForeColor = Color.Black;
            return nut;
        }
        public void giunguyentrang(Button btn)
        {
            anhgoc = new Bitmap(Application.StartupPath + "\\Resources//quantrang7.png");
            btn.BackgroundImage = anhgoc;
            btn.Text = "3";
        }
        public void giunguyenden(Button btn)
        {
            anhgoc = new Bitmap(Application.StartupPath + "\\Resources//quanden7.png");
            btn.BackgroundImage = anhgoc;
            btn.Text = "1";
        }
        public int dienkhi1(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a > 0 && a < 18 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhiden1(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18&&a<18&&a>0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a + 1, b].Text == "1")
                    {
                        oco[a + 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "3")
                    {
                        oco[a + 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a + 1, b].Text == "")
                    {
                        oco[a + 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhi2(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhiden2(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a > 0 && b > 0 && a < 18 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a == 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a - 1, b].Text == "1")
                    {
                        oco[a - 1, b].Text = "1";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "3")
                    {
                        oco[a - 1, b].Text = "3";
                        d = 0;
                    }
                    else if (oco[a - 1, b].Text == "")
                    {
                        oco[a - 1, b].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhi3(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a > 0 && b > 0 && b < 18 && a < 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a > 0 && a < 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }

            }
            else if (a == 0 && b == 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhiden3(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a > 0 && b > 0 && a < 18 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 18 && a > 0 && a < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a , b-1].Text == "1")
                    {
                        oco[a, b-1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b-1].Text == "3")
                    {
                        oco[a, b-1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a , b-1].Text == "")
                    {
                        oco[a , b-1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b - 1].Text == "1")
                    {
                        oco[a, b - 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "3")
                    {
                        oco[a, b - 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b - 1].Text == "")
                    {
                        oco[a, b - 1].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhi4(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a > 0 && b > 0 && b < 18 && a < 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b < 18 && b > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b == 0)
            {
                if (oco[a, b].Text == "3")
                {
                    if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public int dienkhiden4(int a, int b, Button[,] oco)
        {
            int d = 0;
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 18 && b > 0 && b < 18)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }

            }
            else if (a == 18 && b == 0)
            {
                if (oco[a, b].Text == "1")
                {
                    if (oco[a, b + 1].Text == "1")
                    {
                        oco[a, b + 1].Text = "1";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "3")
                    {
                        oco[a, b + 1].Text = "3";
                        d = 0;
                    }
                    else if (oco[a, b + 1].Text == "")
                    {
                        oco[a, b + 1].Text = ".";
                        d = 1;
                    }
                }
            }
            return d;
        }
        public void doidungmao(Button btn)
        {
            btn.Text = "";
            btn.BackgroundImage = null;
        }
        public void hienkhi(int a, int b, Button[,] oco)
        {
            if (a > 0 && b > 0 && b < 18 && a < 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi2(i, j, oco);
                            dienkhi3(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 0 && b < 18 && b > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi3(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi2(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 18 && b > 0 && b < 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi2(i, j, oco);
                            dienkhi3(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (b == 18 && a < 18 && a > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi2(i, j, oco);
                            dienkhi3(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 0 && b == 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi1(i, j, oco);
                            dienkhi3(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 18 && b == 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi2(i, j, oco);
                            dienkhi4(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 18 && b == 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3")
                        {
                            dienkhi2(i, j, oco);
                            dienkhi3(i, j, oco);
                        }
                    }
                }

            }
        }
        public void hienkhiden(int a, int b, Button[,] oco)
        {
            if (a > 0 && b > 0 && b < 18 && a < 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "1")
                        {
                            dienkhiden1(i, j, oco);
                            dienkhiden2(i, j, oco);
                            dienkhiden3(i, j, oco);
                            dienkhiden4(i, j, oco);
                        }
                    }
                }
            }
            else if (a == 0 && b > 0 && b < 18)
            {
                for(int i = 0; i < 19; i++)
                {
                    for(int j = 0; j < 19; j++)
                    {
                        dienkhiden1(i, j, oco);
                        dienkhiden3(i, j, oco);
                        dienkhiden4(i, j, oco);
                    }
                }
            }
            else if (a == 18 && b < 18 && b > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden2(i, j, oco);
                        dienkhiden3(i, j, oco);
                        dienkhiden4(i, j, oco);
                    }
                }
            }
            else if (b == 0 && a > 0 && a < 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden1(i, j, oco);
                        dienkhiden2(i, j, oco);
                        dienkhiden4(i, j, oco);
                    }
                }
            }
            else if (b == 18 && a > 0 && a < 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden1(i, j, oco);
                        dienkhiden2(i, j, oco);
                        dienkhiden3(i, j, oco);
                    }
                }
            }
            else if (a == 0 && b == 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden1(i, j, oco);
                        dienkhiden4(i, j, oco);
                    }
                }
            }
            else if (a == 0 && b == 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden1(i, j, oco);
                        dienkhiden3(i, j, oco);
                    }
                }
            }
            else if (a == 18 && b == 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden2(i, j, oco);
                        dienkhiden4(i, j, oco);
                    }
                }
            }
            else if (a == 18 && b == 18)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        dienkhiden2(i, j, oco);
                        dienkhiden3(i, j, oco);
                    }
                }
            }

        }
        public int tongkhi(int a, int b, Button[,] oco)
        {
            int d;
            d = dienkhi1(a, b, oco) + dienkhi2(a, b, oco) + dienkhi3(a, b, oco) + dienkhi4(a, b, oco);
            return d;
        }
        public int tongkhi1(int a,int b, Button[,] oco)
        {
            int d;
            d = dienkhiden1(a, b, oco) + dienkhiden2(a, b, oco) + dienkhiden3(a, b, oco) + dienkhiden4(a, b, oco);
            return d;
        }
        public int demkhi(int a, int b, Button[,] oco)
        {
            int d = 0;
            // a+1
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                //a+1 a-1 b+1 b-1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 4;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                //
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b > 0 && b < 18)
            {
                //i+1 j+1 j-1
                //1 1 1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b < 18 && b > 0)
            {
                //i-1 j+1 j-1
                //1 1 1
                if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (b == 0 && a > 0 && a < 18)
            {
                //i+1 i-1 j+1
                //1 1 1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (b == 18 && a > 0 && a < 18)
            {
                //i+1 i-1 j-1
                //1 1 1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b == 0)
            {
                //i+1 j+1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != ".")
                 {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b == 18)
            {
                //i+1 j-1
                if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a + 1, b].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b == 0)
            {
                //i-1 j+1
                if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b == 18)
            {
                //i-1 j-1
                if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "3" && oco[a - 1, b].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            return d;
        }
        public void trangbian(int a, int b, Button[,] oco)
        {
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3" && demkhi(i, j, oco) == 0)
                        {
                            if (demkhi(i + 1, j, oco) == 0 && demkhi(i - 1, j, oco) == 0 && demkhi(i, j + 1, oco) == 0 && demkhi(i, j - 1, oco) == 0 /*&& demkhi(i + 1, j + 1, oco) == 0 && demkhi(i + 1, j - 1, oco) == 0 && demkhi(i - 1, j + 1, oco)== 0 && demkhi(i - 1, j - 1, oco) == 0*/)
                            {
                                giunguyentrang(oco[i, j]);
                            }
                            
                        }
                    }
                }
               // xoatrang(a,b,oco);
            }

        }
        public void xoatrang(int a,int b,Button[,] oco)
        {
            if (a < 18 && b < 18 && b > 0 && a > 0)
            {
                for(int i=0; i < 19; i++)
                {
                    for(int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "3" && demkhi(i, j, oco) == 0)
                        {
                            if (demkhi(i + 1, j, oco) == 0 && demkhi(i - 1, j, oco) == 0 && demkhi(i, j + 1, oco) == 0 && demkhi(i, j - 1, oco) == 0)
                            {
                                doidungmao(oco[i, j]);
                                sodiemtrang++;
                            }
                        }
                    }
                }
            }
            diemcuatrang(sodiemtrang);
        }
        public void denbian(int a, int b, Button[,] oco)
        {
           
            if (a < 18 && b < 18 && a > 0 && b > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (demkhi1(i, j, oco) == 0 && oco[i, j].Text == "1")
                        {
                            if (demkhi1(i + 1, j, oco) == 0 && demkhi1(i - 1, j, oco) == 0 && demkhi1(i, j + 1, oco) == 0 && demkhi1(i, j - 1, oco) == 0 /*&& demkhi1(i + 1, j + 1, oco) == 0 && demkhi1(i + 1, j - 1, oco) == 0 && demkhi1(i - 1, j + 1, oco) == 0 && demkhi1(i - 1, j - 1, oco) == 0*/)
                            {
                                giunguyenden(oco[i, j]);
                                
                            }
                        }
                    }
                }
            }
            
        }

        public void mayanden(int a, int b, Button[,] oco)
        {
            if (a < 18 && a > 0 && b < 18 && b > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (demkhi1(i, j, oco) == 0 && oco[i, j].Text == "1")
                        {

                            if (demkhi1(i + 1, j, oco) == 0 && demkhi1(i - 1, j, oco) == 0 && demkhi1(i, j + 1, oco) == 0 && demkhi1(i, j - 1, oco) == 0 && (oco[i + 1, j].Text == "3" && oco[i - 1, j].Text == "3" && oco[i, j + 1].Text == "3" && oco[i, j - 1].Text == "3"))
                            {
                                doidungmao(oco[i, j]);
                            }
                        }
                    }
                }
            }
        }

        public void xoaden(int a, int b, Button[,] oco)
        {
            int d=0;
            if (a < 18 && b < 18 && b > 0 && a > 0)
            {
                for (int i = 0; i < 19; i++)
                {
                    for (int j = 0; j < 19; j++)
                    {
                        if (oco[i, j].Text == "1" && demkhi1(i, j, oco) == 0)
                        {
                            if (demkhi1(i + 1, j, oco) == 0 && demkhi1(i - 1, j, oco) == 0 && demkhi1(i, j + 1, oco) == 0 && demkhi1(i, j - 1, oco) == 0)
                            {
                                doidungmao(oco[i, j]);
                                sodiemcuaden++;
                            }
                        }
                    }
                }
            }
            diemcuaden(sodiemcuaden);
        }
        public int demkhi1(int a, int b, Button[,] oco)
        {
            int d = 0;
            // a+1
            if (a < 18 && b < 18 && b > 0 && a > 0)
            {
                //a+1 a-1 b+1 b-1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 4;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 3;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 1;
                }
                //
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b > 0 && b < 18)
            {
                //i+1 j+1 j-1
                //1 1 1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b < 18 && b > 0)
            {
                //i-1 j+1 j-1
                //1 1 1
                if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a, b + 1].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a, b + 1].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (b == 0 && a > 0 && a < 18)
            {
                //i+1 i-1 j+1
                //1 1 1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b + 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b].Text != "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text != "." && oco[a, b +1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b + 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b].Text != "." && oco[a, b + 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (b == 18 && a > 0 && a < 18)
            {
                //i+1 i-1 j-1
                //1 1 1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 3;
                }
                //1 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b - 1].Text != ".")
                {
                    d = 2;
                }
                //1 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 1 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b ].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 2;
                }
                //0 0 1
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 1 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text != "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //1 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a-1, b].Text == "." && oco[a, b - 1].Text == ".")
                {
                    d = 1;
                }
                //0 0 0
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a-1, b].Text != "." && oco[a, b - 1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b == 0)
            {
                //i+1 j+1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a , b+1].Text == ".")
                {
                    d = 2;
                }
                else if(oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a , b+1].Text == ".")
                {
                    d = 1;
                }
                else if(oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a , b+1].Text != ".")
                {
                    d = 1;
                }
                else if(oco[a, b].Text == "1" && oco[a +1,b ].Text != "." && oco[a , b+1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 0 && b == 18)
            {
                //i+1 j-1
                if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a, b-1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a , b-1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text == "." && oco[a , b-1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a + 1, b].Text != "." && oco[a , b-1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b == 0)
            {
                //i-1 j+1
                if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a , b+1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a , b+1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a , b+1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a , b+1].Text != ".")
                {
                    d = 0;
                }
            }
            else if (a == 18 && b == 18)
            {
                //i-1 j-1
                if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a , b-1].Text == ".")
                {
                    d = 2;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a , b-1].Text == ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text == "." && oco[a , b-1].Text != ".")
                {
                    d = 1;
                }
                else if (oco[a, b].Text == "1" && oco[a - 1, b].Text != "." && oco[a, b-1].Text != ".")
                {
                    d = 0;
                }
            }

            return d;
        }
        public int diemcuatrang(int d) 
        {
            return d;
        }
        public int diemcuaden(int d)
        {
            return d;
        }
        public int hiendiemtrang()
        {
            int d;
            d = diemcuatrang(sodiemtrang);
            return d;
        }
        public int hiendiemden()
        {
            int d;
            d = diemcuaden(sodiemcuaden);
            return d;
        }

        public int DemSoQuanDenTrenBanCo(Button [,]oco)
        {
            int d = 0;
            for(int i = 0; i < 19; i++)
            {
                for(int j = 0; j < 19; j++)
                {
                    if (oco[i,j].Text == "1")
                    {
                        d++;
                    }
                }
            }
            return d;

        }

        public int DemSoQuanTrangTrenBanCo(Button[,] oco)
        {
            int d = 0;
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    if (oco[i, j].Text == "3")
                    {
                        d++;
                    }
                }
            }
            return d;

        }
    }
}
