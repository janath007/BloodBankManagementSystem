using System;
using Com.Wipro.BloodBank.Bean;
using Com.Wipro.BloodBank.Dao;
using Com.Wipro.BloodBank.Util;

namespace Com.Wipro.BloodBank.Service
{
    public class BloodBankMain
    {
        BloodBankDAO dao = new BloodBankDAO();

        public string viewStock(string bloodGroup)
        {
            if (!dao.validateBloodGroup(bloodGroup))
            {
                return "INVALID BLOOD GROUP";
            }

            int units = dao.findAvailableUnits(bloodGroup);
            return "AVAILABLE UNITS : " + units;
        }

        public string request(BloodRequestBean bloodRequestBean)
        {
            try
            {
                if (bloodRequestBean == null)
                    return "INVALID";

                if (!dao.validateBloodGroup(bloodRequestBean.BloodGroup))
                    return "INVALID BLOOD GROUP";

                int available = dao.findAvailableUnits(bloodRequestBean.BloodGroup);

                if (available < bloodRequestBean.UnitsRequested)
                    throw new InsufficientBloodException();

                dao.updateBloodStock(
                    bloodRequestBean.BloodGroup,
                    available - bloodRequestBean.UnitsRequested
                );

                dao.requestBlood(bloodRequestBean);
                return "SUCCESS";
            }
            catch (InsufficientBloodException e)
            {
                return e.ToString();
            }
        }

        public static void Main(string[] args)
        {
            BloodBankMain bloodBankMain = new BloodBankMain();

            Console.WriteLine(bloodBankMain.viewStock("A+"));

            BloodRequestBean request1 = new BloodRequestBean();
            request1.BloodGroup = "B+";
            request1.UnitsRequested = 5;
            request1.RequestDate = DateTime.Now;
            Console.WriteLine(bloodBankMain.request(request1));

            BloodRequestBean request2 = new BloodRequestBean();
            request2.BloodGroup = "O+";
            request2.UnitsRequested = 10;
            request2.RequestDate = DateTime.Now;
            Console.WriteLine(bloodBankMain.request(request2));

            Console.WriteLine(bloodBankMain.viewStock("X+"));
            Console.WriteLine(bloodBankMain.request(null));
        }
    }
}
