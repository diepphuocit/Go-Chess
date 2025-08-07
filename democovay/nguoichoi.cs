using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace democovay
{
    
    public class nguoichoi
    {
        private int ben ;
        private Image doi;

        public Image Doi { get => doi; set => doi = value; }

        public void setben(int ban)
        {
            ben = ban;
        }
        public int getben()
        {
            return ben;
        }
        public Image getdoi()
        {
            return Doi;
        }
        public void setdoi(Image doi1)
        {
            Doi = doi1;
        }
       public  nguoichoi(int ben,Image doi) 
        {
            this.ben = ben;
            this.Doi = doi;
        }

        
        ~nguoichoi() { }
        public int datnguoichoi(int a)
        {
           
            setben(a);
            return ben;
        }
      
    }
}
