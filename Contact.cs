using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2
{
    //lớp contact kế thừa từ lớp Entity
    //lớp Contact là lớp con(lớp kế thừa)
    //lớp Entity là lớp cha(lớp đc kế thừa)

    //lớp con đươch 
    internal class Contact : Entity // kế thừa: gõ 2 chấm và điền tên 
    {
        private string _name;
        private string _phone;
        private string _email;
        private string[] _tag; //tag: gia-đình, bạn bè, cong viec...
        private int _tagCount;
        private int start;

        //for(int i=0;i< _tagCount;i++)
        //print _tags[i]

        //maxTag: số trang tối đa cuae 1 contact( fixed) luôn
        public Contact(int id, int maxTag)
            : base(id) //khởi tạo id cho Contact. base id: gọi cấu tử lớp cha
        {
            _tagCount = 0;
            _name = "";
            _phone = "";
            _email = "";
            _tag = new string[maxTag];// số tag tối đa của 1 contact
        }

        public string GetName()
        {
            return _name;
        }
        public string _GetPhone()
        {
            return _phone;
        }
        public string GetEmail()
        {
            return _email;
        }
        public int GetTagCount()
        {
            return _tagCount;
        }
        public void SetName(string name)
        {
            string n = TrimName(name);
            if (name.Length == 0) //Length: độ dài chuỗi
                throw new Exception("tên ko đc để trống");
            _name = name;
        }
        public void SetPhone(string phone)
        {
            string p = TrimName(phone);
            if (ValidatePhone(phone))
                _phone = phone;
        }
        //public void Settag(string tag)

        private string TrimName(string name)
        {
            if (name == null)
                return null;
            return name.Trim(); // tên theo đúngchuẩn(ko có dấu cách thừa)

        }
        private bool ValidatePhone(string s)
        {
            if (s== null) return false;
            if (s.Length < 10 || s.Length > 12)
                if (s[0] != '+') start = 1; // nếu kí tụ đàu à dấu +
            for (int i = 0; i<s.Length; i++)
            {
                if (s[i] < '0' || s[i] > '9')
                    return false;
            }
            return false;
        }
        public void DisplayString()
        {
            string tags = string.Empty;
            for (int i = 0; i< _tagCount; i++)
            {
                tags += _tag[i];
                if (i < _tagCount - 1)
                    tags += ", ";
            }


            Console.Write("Id = " + GetId());
            Console.Write(" | Name = " + _name);
            Console.Write(" | Phone = " + _phone);
            Console.WriteLine(" | Tags = " + tags);
        }


    }
}