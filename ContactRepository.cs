using BTH2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2
{
    internal class ContactRepository
    {
        Contact[] _contactArr; //danh sách contact
        int _count; //đếm số contact hiện có trong repository
        int _nextId; //id tiếp theo sẽ đc tạo
        int _maxTagsPerContact; //số tag tối đa của 1 contact
        public ContactRepository(int numberofContact, int maxTagsPerContact)
        {
            _contactArr = new Contact[numberofContact];
            _count = 0;
            _nextId = 1;
            _maxTagsPerContact = maxTagsPerContact;
        }
        public int GetCount() // trả về số contact hiện có trong repository
        {
            return _count;
        }
        public Contact CreateNewContact()
        {
            Contact contact = new Contact(_nextId, _maxTagsPerContact);
            _nextId++; //tăng id tiếp theo lên 1
            return contact;
        }
        public void Add(Contact contact) // thêm 1 contact mới
        {
            if (_count >= _contactArr.Length)
                throw new Exception("Danh ba đa đay");
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i]._GetPhone() ==contact._GetPhone())
                    throw new Exception("Số điện thoại đã tồn tại");
            }
            _contactArr[_count] = contact;
            _count++; // tăng lên 1
        }
        public void PrintAllContacts()
        {
            if (_count == 0)
                Console.WriteLine("Danh ba rong");
            for (int i = 0; i < _count; i++)
            {
                _contactArr[i].DisplayString();
            }
        }

    }
}
