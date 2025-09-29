using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VIP
{
    internal class Helper
    {
        private static VIPEntities2 _context;

        public static VIPEntities2 GetContext()
        {
            if (_context == null)
            {
                _context = new VIPEntities2();
            }
            return _context;
        }
    }
}
