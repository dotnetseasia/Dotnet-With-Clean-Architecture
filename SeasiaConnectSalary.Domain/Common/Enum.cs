namespace SeasiaConnectSalary.Domain.Common
{
    public class Enum
    {
        public enum SalaryUpdateStatus
        {
            All = 0,
            Pending = 1,
            SendForApproval = 2,
            Approved = 3

        }
        public enum Maritalstatus
        { 
            Single = 1,
            Married = 2,
            Divorced = 3
        }

        public enum Gender
        {
            Female = 1,
            Male  = 2
        }

        public enum Regime
        {
            OldRegime = 1,
            NewRegime = 2
        }

        public enum SlabType
        {
            IncomeTaxSlab=1,
            SurChargeSlab =2,
        }
        public enum TypeofBonus
        {
            YearlyBonus=1,
            MonthlyBonus=2
        }
        }
    }

