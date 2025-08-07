using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace democovay
{
    public class toadoquanco
    {
        private int i;
        private int j;
        
        public toadoquanco()
        {
            i = 0;
            j = 0;
        }
        ~toadoquanco() { }
        public void settoadoi(int i)
        {
            this.i = i;
        }
        public int gettoadoi()
        {
            return i;
        }
        public void settoadoj(int j)
        {
            this.j = j;
        }
        public int gettoadoj()
        {
            return j;
        }
    }
}
