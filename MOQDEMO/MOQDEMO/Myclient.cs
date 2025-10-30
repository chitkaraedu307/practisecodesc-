using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOQDEMO
{
    internal class Myclient
    {


        Imath ob;
    public Myclient(Imath m)
    {
        ob = m;
    }
    public string Display(int x,int y)
    {
        return ob.add(x, y);
    }
        public string DisplayMultiply(int x,int y)
        {
            return ob.Multiply(x,y);
        }
    }
}
