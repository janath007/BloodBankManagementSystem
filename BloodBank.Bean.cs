using System;

namespace Com.Wipro.BloodBank.Bean
{
    public class BloodRequestBean
    {
        private int requestID;
        private string bloodGroup;
        private int unitsRequested;
        private DateTime requestDate;

        public int RequestID
        {
            get { return requestID; }
            set { requestID = value; }
        }

        public string BloodGroup
        {
            get { return bloodGroup; }
            set { bloodGroup = value; }
        }

        public int UnitsRequested
        {
            get { return unitsRequested; }
            set { unitsRequested = value; }
        }

        public DateTime RequestDate
        {
            get { return requestDate; }
            set { requestDate = value; }
        }
    }
}

