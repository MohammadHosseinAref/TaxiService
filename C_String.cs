using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taxi
{
    class C_String
    {
        public static string massege(int flag)
        {
            String ms = "";
            if (flag == 1)
            {
                ms = "تعداد کاراکتر ها مجاز نمیباشد";
            }else if (flag == 2)
            {
                ms = "عملیات انجام نشد";
            }else if(flag == 3)
            {
                ms = "در سیستم ثبت نشده";
            }else if(flag ==4)
            {
                ms = "ماشینی برای این راننده ثبت نشده است";
            }

            else if (flag == 5)
            {
                ms = "شما تمایل به پاک کردن ";
            }
            else if (flag == 6)
            {
                ms = "سطر را دارید ،آیا مطمئن هستین !!!";
            }
            else if (flag == 7)
            {
                ms = "اخطار";
            }
            else if (flag == 8)
            {
                ms = "شما هیچ سطری انتخاب نکرده اید";
            }else if(flag ==9)
            {
                ms = "کد اشتراک اشتباه است";
            }
            return ms;
        }
    }
}
