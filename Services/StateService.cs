using LedgerSync.Data.Models;

namespace LedgerSync.Services
{
    public class StateService
    {
        public User? CurrentUser { get; private set; }
        public Customer? CurrentCustomer { get; private set; }
        public bool IsAuthenticated => CurrentUser != null || CurrentCustomer != null;
        public bool IsStaff => CurrentUser != null;
        public bool IsCustomer => CurrentCustomer != null;
        public bool IsCustomerAuthenticated => CurrentCustomer != null;

        /// <summary>True when the current cashier has an open shift in the database.</summary>
        public bool HasOpenShift { get; private set; }

        public void SetUser(User user)
        {
            CurrentUser = user;
            CurrentCustomer = null;
            HasOpenShift = false; // reset on login; Shifts page sets it after loading
        }

        public void SetCustomer(Customer customer)
        {
            CurrentCustomer = customer;
            CurrentUser = null;
        }

        public void SetCustomerSession(Customer customer)
        {
            CurrentCustomer = customer;
            CurrentUser = null;
        }

        public void SetShiftStatus(bool isOpen)
        {
            HasOpenShift = isOpen;
        }

        public void Logout()
        {
            CurrentUser = null;
            CurrentCustomer = null;
            HasOpenShift = false;
        }

        public void CustomerLogout()
        {
            CurrentCustomer = null;
            CurrentUser = null;
        }
    }
}
