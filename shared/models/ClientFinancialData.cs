namespace Figlo.Shared.Models
{
    public class ClientDetails
    {
        public string FirstName { get; set; } // Uit Figlo BL
        public string SurName { get; set; } // Uit Figlo BL
        public string Initials { get; set; } // Uit Figlo BL
        public string Address { get; set; } // Uit Figlo BL
        public string PostalCode { get; set; } // Uit Figlo BL
        public string City { get; set; } // Uit Figlo BL
        public string Phone { get; set; } // Uit Figlo BL
        public string Email { get; set; } // Uit Figlo BL
        public DateTime DateOfBirth { get; set; } // Uit Figlo BL
        public DateTime BirthDate { get; set; } // Alternative name for DateOfBirth
        public int Age { get; set; } // Berekend
        public string Gender { get; set; } // Uit Figlo BL
        public string MaritalStatus { get; set; } // Uit Figlo BL
    }

    public class CompanyDetails
    {
        public string Name { get; set; } // Company name
        public string LogoUrl { get; set; } // Company logo URL
    }

    public class ClientFinancialData
    {
        public Guid ClientId { get; set; }
        public ClientDetails Client { get; set; } // Direct client information
        public CompanyDetails Company { get; set; } // Company information

        // Income Properties
        public decimal TotalWorkIncome { get; set; } // Uit Figlo BL
        public decimal TotalPensions { get; set; } // Uit Figlo BL
        public decimal TotalOtherIncome { get; set; } // Uit Figlo BL

        // Asset Properties
        public decimal TotalAssets { get; set; } // Uit Figlo BL
        public decimal RealEstatesValue { get; set; } // Uit Figlo BL

        // Expense Properties
        public decimal TotalExpenses { get; set; } // Uit Figlo BL
        public decimal TotalInsurance { get; set; } // Uit Figlo BL
        public decimal MortgageCosts { get; set; } // Uit Figlo BL

        // Liability Properties
        public decimal TotalLiabilities { get; set; } // Uit Figlo BL
        public decimal LiabilitiesValue { get; set; } // Uit Figlo BL

        // Loan and Mortgage Properties
        public List<LoanDetail> Loans { get; set; } // Uit Figlo BL
        public decimal MortgageCapacity { get; set; } // Uit Figlo BL
        public AffordabilityDetails Affordability { get; set; } // Uit Figlo BL

        // Yearly Overview
        public List<YearlyOverview> YearlyOverviews { get; set; } // Uit Figlo BL

        // Budget Calculations (computed properties)
        public decimal TotalIncome => TotalWorkIncome + TotalPensions + TotalOtherIncome;
        public decimal NetWorth => TotalAssets - TotalLiabilities;
        public decimal AnnualSavings => TotalIncome - TotalExpenses;
        public decimal MonthlySavings => AnnualSavings / 12;
    }

    public class LoanDetail
    {
        public decimal Amount { get; set; } // Uit Figlo BL
        public decimal InterestRate { get; set; } // Uit Figlo BL
        public string LoanType { get; set; } // Uit Figlo BL
    }

    public class AffordabilityDetails
    {
        public double UsedInterestRate { get; set; } // Uit Figlo BL
    }

    public class YearlyOverview
    {
        public int Year { get; set; } // Uit Figlo BL (Year)
        public decimal NetWorth { get; set; } // Vermogen waarde - matches JSON property name
        public decimal Income { get; set; } // Afgeleid van Figlo BL-categorieën
        public decimal Expenses { get; set; } // Afgeleid van Figlo BL-categorieën
    }
}
