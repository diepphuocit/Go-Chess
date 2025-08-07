using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace democovay
{
    public partial class Form1 : Form
    {
        public Image anhgoc;
        public Button[,] o=new Button[19,19];
        public toadoquanco td= new toadoquanco();
        public toadoquanco tdi;
        public toadoquanco tdj;
        public TextBox te = new TextBox();
        public quyluat luat = new quyluat();
        public TextBox ok = new TextBox();
        public Diem diemsotrang = new Diem();
        public Diem diemsoden = new Diem();

        public int[] mangdq = new int[361];
        public string chuoi;


        public int g=0;
        public int f=0;
        public int[,] chot = new int[19, 19];
        public int[,] doichieu = new int[19, 19];
        public void khoitao()
        {
            for(int i = 0; i < 19; i++)
            {
                for(int j = 0; j < 19; j++)
                {
                    chot[i, j] = 1;
                }
            }
        }
        public void vebanco()
        {
            
           
          //cacoco();
        }

        public void dien()

        {
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    if (o[i, j].Text == "1")
                    {
                        doichieu[i, j] = 1;
                    }
                    else if (o[i, j].Text == "3")
                    {
                        doichieu[i, j] = 2;
                    }
                }
            }
        }

        public void gandq()
        {
            dien();
            int a = 0;
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    mangdq[a] = doichieu[i, j];
                    a++;
                }
            }

        }

        public void doinguoc()
        {
            int a = 0;
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    doichieu[i, j] = mangdq[a];
                    a++;
                }
            }
        }

        public int min = -1000;
        public int max = 1000;
        public int minimax(int[] mang, int chieusau, bool dunghaykhong, int so, int lon, int nho)
        {
            if (chieusau == 3)

                return mang[so];

            if (dunghaykhong == true)
            {
                int totnhat = min;
                for (int i = 0; i < 2; i++)
                {
                    int giatri = minimax(mang, chieusau + 1, dunghaykhong, so * 2 + i, lon, nho);
                    totnhat = Math.Max(totnhat, giatri);
                    lon = Math.Max(lon, totnhat);
                    if (nho <= lon)
                    {
                        break;
                    }
                }
                return totnhat;
            }
            else
            {
                int totnhat = max;
                for (int i = 0; i < 2; i++)
                {
                    int giatri = minimax(mang, chieusau + 1, dunghaykhong, so * 2 + i, lon, nho);
                    totnhat = Math.Min(totnhat, giatri);
                    nho = Math.Min(nho, giatri);
                    if (nho <= lon)
                    {
                        break;
                    }
                }
                return totnhat;
            }

        }

        public void maydanh()
        {
            khoitao();
            gandq();
            Random n = new Random();
            Random m = new Random();
            int a = n.Next(0, 18);
            int b = n.Next(0, 18);
            if (a < 18 && a > 0 && b > 0 && b < 18)
            {
                o[dattoado().gettoadoi() + a, dattoado().gettoadoj() + b].BackgroundImage = quantrang();
                luat.datkhiquantrang(o[dattoado().gettoadoi() + a, dattoado().gettoadoj() + b]);
                luat.hienkhi(dattoado().gettoadoi() + a, dattoado().gettoadoj() + b, o);
                luat.mayanden(dattoado().gettoadoi(), dattoado().gettoadoj(), o);
            }

            else if (a == 0 && b > 0 && b < 18)
            {
                o[a, dattoado().gettoadoj() + b].BackgroundImage = quantrang();
                luat.datkhiquantrang(o[a, dattoado().gettoadoj() + b]);
                luat.hienkhi(a, dattoado().gettoadoj() + b, o);

            }
            else if (a == 18 && b > 0 && b < 18)
            {
                o[a, dattoado().gettoadoj() + b].BackgroundImage = quantrang();
                luat.datkhiquantrang(o[a, dattoado().gettoadoj() + b]);
                luat.hienkhi(a, dattoado().gettoadoj() + b, o);
            }
            else if (b == 0 && a < 18 && a > 0)
            {
                o[dattoado().gettoadoi() + a, b].BackgroundImage = quantrang();
                luat.datkhiquantrang(o[dattoado().gettoadoi() + a, b]);
                luat.hienkhi(dattoado().gettoadoi() + a, b, o);
            }
            else if (b == 18 && a < 18 && a > 0)
            {
                o[dattoado().gettoadoi() + a, b].BackgroundImage = quantrang();
                luat.datkhiquantrang(o[dattoado().gettoadoi() + a, b]);
                luat.hienkhi(dattoado().gettoadoi() + a, b, o);
            }
            //else if (a == 0 && b == 0)
            //{
            //    o[a, b].BackgroundImage = quantrang();
            //    luat.datkhiquantrang(o[a, b]);
            //    luat.hienkhi(a, b, o);
            //}
            //else if (a == 18 && b == 0)
            //{
            //    o[a, b].BackgroundImage = quantrang();
            //    luat.datkhiquantrang(o[a, b]);
            //    luat.hienkhi(a, b, o);
            //}
            //else if (a == 0 && b == 18)
            //{
            //    o[a, b].BackgroundImage = quantrang();
            //    luat.datkhiquantrang(o[a, b]);
            //    luat.hienkhi(a, b, o);
            //}
            //else if (a == 18 && b == 18)
            //{
            //    o[a, b].BackgroundImage = quantrang();
            //    luat.datkhiquantrang(o[a, b]);
            //    luat.hienkhi(a, b, o);
            //}
            //o[0, 0].BackgroundImage = quantrang();
        }

        public toadoquanco dattoado()
        {
            doinguoc();
            int totnhat = int.MinValue;
            toadoquanco a = new toadoquanco();
            int b = 0;
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    if (mangdq[b] == 0)
                    {
                        mangdq[b] = 2;
                        int diem = minimax(mangdq, 0, false, 0, max, min);
                        mangdq[b] = 0;
                        if (diem > totnhat)
                        {
                            totnhat = diem;
                            a.settoadoi(i);
                            a.settoadoj(j);
                        }
                    }
                    b++;
                }
            }
            return a;
        }
        public void cacoco()
        {
          
            for(int i = 0; i < 19; i++)
            {
                for(int j = 0; j < 19; j++)
                {

                    
                    Button oco = new Button();
                    oco.Name =   i.ToString() +" "+ j.ToString();
                    o[i, j] = oco;
                    luat.xoatrang(td.gettoadoi(), td.gettoadoj(), o);
                    oco.Size = new Size(30, 30);
                    oco.FlatStyle = FlatStyle.Flat;
                    oco.BackColor = Color.Transparent;
                    oco.Location = new Point((j) * 30, (i) * 30);
                    oco.FlatAppearance.BorderSize = 0;
                    oco.Click += new System.EventHandler(this.bamquanco);
                    this.Controls.Add(oco);
                }
            }
        }

        public void cacoco1()
        {
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {


                    Button oco = new Button();
                    oco.Name = i.ToString() + " " + j.ToString();
                    o[i, j] = oco;
                    luat.xoatrang(td.gettoadoi(), td.gettoadoj(), o);
                    oco.Size = new Size(30, 30);
                    oco.FlatStyle = FlatStyle.Flat;
                    oco.BackColor = Color.Transparent;
                    oco.Location = new Point((j) * 30, (i) * 30);
                    oco.FlatAppearance.BorderSize = 0;
                    oco.Click += new System.EventHandler(this.motnguoi);
                    this.Controls.Add(oco);
                }
            }
        }

        private void motnguoi(object sender, EventArgs e)
        {

            datnguoichoi();
            Button btn = (Button)sender;
            Button doi = new Button();
            doi.Location = new Point(700, 700);
            doi.Size = new Size(30, 30);
            this.Controls.Add(doi);
            te.Text = layi(btn) + " " + layj(btn);
            chuoi = layi(btn) + " " + layj(btn);
            int i = int.Parse(layi(btn));
            int j = int.Parse(layj(btn));
            td.settoadoi(i);
            td.settoadoj(j);
            te.Location = new Point(580, 580);
            this.Controls.Add(te);
            if (btn.BackgroundImage != null)
            {
                return;
            }
            btn.BackgroundImage = quanden();
            luat.datkhiquanden(btn);
            luat.hienkhiden(i, j, o);
            doichieu[i, j] = 1;
            maydanh();

        }





        public string ai(Button btn)
        {
            string i;
            i = btn.Name.Length.ToString();
            return i;
        }
        public Image quanden()
        {
            anhgoc = Image.FromFile(Application.StartupPath + "\\Resources\\quanden7.png");
            return anhgoc;
        }
        public Image quantrang()
        {
            anhgoc = Image.FromFile(Application.StartupPath + "\\Resources\\quantrang7.png");
            return anhgoc;
        }
        
        public nguoichoi[]a= new nguoichoi[2];
        public int chiso=0;

        
        public void datnguoichoi()
        {
            a[0] = new nguoichoi(1, quanden());
            a[1] = new nguoichoi(2, quantrang());

        }

        
        public string layi(Button btn)
        {
            int a;
            a=int.Parse(ai(btn));
            string h="";
            string c;
            c = btn.Name;
            if (a==3)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                h = d;
            }
            else if (a == 4)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                string g;
                g = c.Substring(3, 1);
                if(e==" ")
                {
                    h = d;
                }
                else if(f==" ")
                {
                    h = d + e;
                }
            }
            else if (a == 5)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                string g;
                g = c.Substring(3, 1);
                string m;
                m = c.Substring(4, 1);
                h = d + e;
            }
            return h;
        }
        public string layj(Button btn)
        {
            int a;
            a = int.Parse(ai(btn));
            string h = "";
            string c;
            c = btn.Name;
            if (a == 3)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                h = f;
            }
            else if (a == 4)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                string g;
                g = c.Substring(3, 1);
                if (e == " ")
                {
                    h = f+g;
                }
                else if (f == " ")
                {
                    h = g;
                }
            }
            else if (a == 5)
            {
                string d;
                d = c.Substring(0, 1);
                string e;
                e = c.Substring(1, 1);
                string f;
                f = c.Substring(2, 1);
                string g;
                g = c.Substring(3, 1);
                string m;
                m = c.Substring(4, 1);
                h = g + m;
            }
            return h;
        }
        private void bamquanco(object sender, EventArgs e)
        {
            khoitao();
            datnguoichoi();

           



            Button btn = (Button)sender;


            te.Text = layi(btn)+" "+layj(btn);
            int i = int.Parse(layi(btn));
            int j = int.Parse(layj(btn));
            td.settoadoi(i);
            td.settoadoj(j);
            te.Location = new Point(580, 580);
            this.Controls.Add(te);
            if (btn.BackgroundImage != null)
            {
                return;
            }
            btn.BackgroundImage = a[chiso].getdoi();
            //g den
            //f la trang
            if (chiso == 0)
            {
                chiso = 1;
                luat.datkhiquanden(btn);
                luat.hienkhiden(i, j, o);
                luat.trangbian(i, j, o);
                doichieu[i, j] = 1;
            }
            else if (chiso == 1)
            {
                chiso = 0;
                luat.datkhiquantrang(btn);
                luat.hienkhi(i, j, o);
                 luat.denbian(i, j, o);
                doichieu[i, j] = 1;
            }



            

        }

       

        public Form1()
        {
            InitializeComponent();
            vebanco();
            thangvathua();
        }

        private void btnan_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int i = td.gettoadoi();
            int j = td.gettoadoj();
            luat.xoatrang(i, j, o);
            diemtrang.Text = luat.hiendiemtrang().ToString();
            f = int.Parse(luat.hiendiemtrang().ToString());
            diemsoden.setso(f);
        }
        public void thangvathua()
        {
            for(int i=0;i<19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    
                        if (g > f)
                        {
                            MessageBox.Show("trắng đã thắng");
                        }
                        else if (g < f)
                        {
                            MessageBox.Show("đen đã thắng");
                        }
                        else if (g == f&&g!=0&&f!=0)
                        {
                            MessageBox.Show("Hòa");
                        }
                    
                }
            }
        }
        private void btnanden_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int i = td.gettoadoi();
            int j = td.gettoadoj();
            luat.xoaden(i, j, o);
            diemden.Text = luat.hiendiemden().ToString();
            g = int.Parse(luat.hiendiemden().ToString());
            diemsotrang.setso(g);

        }

        private void diemtrang_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void diemden_TextChanged(object sender, EventArgs e)

        {
            
            
        }

        private void btnDauHang_Click(object sender, EventArgs e)
        {
            int m, n;

            m = luat.DemSoQuanDenTrenBanCo(o);
            n = luat.DemSoQuanTrangTrenBanCo(o);
            if(m < n)
            {
                MessageBox.Show("Bên TRẮNG Thắng !");
            }
            else if (n < m)
            {
                MessageBox.Show("Bên ĐEN Thắng !");
            }
        }

        private void btn1nguoi_Click(object sender, EventArgs e)
        {
            cacoco1();
        }

        private void btn2nguoi_Click(object sender, EventArgs e)
        {
            cacoco();
        }
    }
}
