using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    using Unity;
using Unity.Lifetime;

namespace DiDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //you inject to the client
            //IMath obj = new Servicecls();
            //client c = new client(obj);
            //c.show();


            //property
            //client C = new client();
            //C.MyProperty = obj;
            //    C.show();
            IUnityContainer c = new UnityContainer();

            //whenever i use i math anywhere in application create instance of service class
            //c.RegisterType<IMath, Servicecls>();  //transient
            c.RegisterType<client>();//client object will be created

            //scoped
            //c.RegisterType<IMath,Servicecls>(new HierarchicalLifetimeManager());

            //singleton
            c.RegisterSingleton<IMath,Servicecls>();
            c.RegisterType<client>();

            var obj =c.Resolve<client>();
            obj.SHOW();

            //var obj = c.Resolve<IMath>();//getting instance imath
            //obj.Add(10, 10);


            Console.Read();
        }
    }
}
