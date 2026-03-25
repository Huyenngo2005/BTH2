using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2
{
    internal class Entity
    {
        private int _id; // Biến cục bộ
        //public/protected
        protected Entity(int id) //pritected : chỉ cho pép truy cập trog kế thừa
        {
            _id = id;
        }
        public int GetId()
        {
            return _id;
        }
    }
}
