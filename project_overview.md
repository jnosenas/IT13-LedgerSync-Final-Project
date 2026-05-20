# LedgerSync Project Overview

This document provides a comprehensive overview of the LedgerSync project structure, models, services, UI components, and current implementation status.

## 1. Project Folder Structure

- **Components/**
  - **Layout/**: Contains layout files like `MainLayout.razor`, `CustomerLayout.razor`, and sidebars.
  - **Pages/**: Contains the main application pages split into `Staff/` and `Customer/` directories, and a `NotFound.razor` page.
  - **Shared/**: Contains reusable UI components like modals and toasts.
- **Data/**: Contains `AppDbContext.cs` and `DbSeeder.cs` for data access.
  - **Models/**: Contains all Entity Framework Core entity classes.
- **Services/**: Contains business logic services (`ExportService`, `StateService`, `TransactionService`).

## 2. Entities, Models, and Relationships

Defined in `Data/Models/` and configured in `AppDbContext.cs`:

- **User**: Represents staff and admins. Belongs to a `Store` (StoreId). Has many `Transactions`, `Shifts`, `Expenses`, and `ProductMovements`.
- **Store**: The core organizational unit. Has many `Users`, `Products`, `Transactions`, `Shifts`, `Expenses`, `AccountsPayables`, and `ProductMovements`.
- **Customer**: Represents a customer. Has many `Transactions`.
- **Product**: Represents an inventory item in a `Store`. Has many `TransactionItems` and `ProductMovements`.
- **Transaction**: A sale or purchase. Belongs to a `Store`, `Cashier` (User), `Customer` (optional), and `Shift` (optional). Contains multiple `TransactionItems`.
- **TransactionItem**: A line item in a `Transaction`. Links a `Transaction` to a `Product`.
- **Shift**: A cashier's work shift. Belongs to a `Store` and `Cashier` (User). Contains `Transactions`.
- **Expense**: A store expense. Belongs to a `Store` and recorded by a `Manager` (User).
- **AccountsPayable**: Money owed by the store. Belongs to a `Store`. Has many `PayablePayments`.
- **PayablePayment**: A payment made towards an `AccountsPayable`.
- **Reward**: Represents loyalty rewards or points system settings.
- **ProductMovement**: Inventory tracking (stock in/out). Belongs to a `Product`, `Store`, and the `User` who moved it.

## 3. Services

- **StateService** (`Services/StateService.cs`): Manages application state, typically used for tracking the current logged-in user, active store, or current shift across Blazor components.
- **TransactionService** (`Services/TransactionService.cs`): Handles business logic for processing transactions, calculating totals, and managing inventory during sales.
- **ExportService** (`Services/ExportService.cs`): Provides functionality for exporting data (e.g., reports, CSVs, or PDFs).
- **DbSeeder** (`Data/DbSeeder.cs`): Handles initial database seeding with default roles, admin users, dummy data, or initial store configurations.

## 4. Blazor Pages and Routes

### Staff & Admin Pages
- `@page "/login"` - `Login.razor`
- `@page "/register-store"` - `RegisterStore.razor`
- `@page "/dashboard"` - `Dashboard.razor`
- `@page "/admin-dashboard"` - `AdminDashboard.razor`
- `@page "/pos"` - `POS.razor`
- `@page "/products"` - `Products.razor`
- `@page "/shifts"` - `Shifts.razor`
- `@page "/expenses"` - `Expenses.razor`
- `@page "/accounts-payable"` - `AccountsPayablePage.razor`
- `@page "/reports"` - `Reports.razor`
- `@page "/stores"` - `Stores.razor`
- `@page "/users"` - `UserManagement.razor`
- `@page "/subscriptions"` - `Subscriptions.razor`
- `@page "/my-subscription"` - `MySubscription.razor`
- `@page "/pending-approval"` - `PendingApproval.razor`
- `@page "/receipt"` - `Receipt.razor`

### Customer Pages
- `@page "/customer/login"` - `CustomerLogin.razor`
- `@page "/customer/register"` - `CustomerRegister.razor`
- `@page "/customer/dashboard"` - `CustomerDashboard.razor`
- `@page "/customer/profile"` - `CustomerProfile.razor`
- `@page "/customer/purchases"` - `CustomerPurchases.razor`
- `@page "/customer/rewards"` - `CustomerRewards.razor`

### Other
- `@page "/not-found"` - `NotFound.razor`

## 5. Shared Components & Layouts

### Layouts (`Components/Layout/`)
- `MainLayout.razor` & `Sidebar.razor`: Used for Staff and Admin pages.
- `CustomerLayout.razor` & `CustomerSidebar.razor`: Used for Customer pages.
- `LoginLayout.razor`: Used for authentication pages.

### Components (`Components/Shared/`)
- `EmptyState.razor`: UI for empty lists or missing data.
- `LoadingSpinner.razor`: Visual indicator for loading states.
- `ReceiptModal.razor`: Modal dialog to display transaction receipts.
- `Toast.razor`: Notification component for success/error messages.

## 6. Feature Implementation Status

- **Complete**:
  - Core Entity Framework data models and relationships.
  - Staff Authentication and Store Registration.
  - Point of Sale (POS) system with shift tracking.
  - Product and inventory management (with ProductMovements).
  - Transactions, Receipt generation, and Expenses.
  - Customer registration, authentication, dashboard, and rewards tracking.
  - Subscriptions and basic Admin Dashboard.
- **Missing / In Progress**:
  - Full multi-tenant isolation logic (if required beyond `StoreId` filtering).
  - Advanced analytics/reporting engine (basic reports exist).

## 7. Navigation and Routing Rules

- **Staff/Admin Navigation**: Handled by `Sidebar.razor`. Routes are primarily at the root level (`/pos`, `/dashboard`, etc.). Authentication and role checks dictate visibility of sidebar links.
- **Customer Navigation**: Handled by `CustomerSidebar.razor`. All customer routes are prefixed with `/customer/` to cleanly separate them from staff endpoints.

## 8. Role-Based Access Control Rules

The application uses standard authentication/authorization. While exact role definitions are typically in the seeder, the page structure implies:
- **Admin/SuperAdmin**: Has access to `/admin-dashboard`, `/stores`, `/subscriptions`.
- **Manager/Owner**: Has access to `/dashboard`, `/users`, `/reports`, `/expenses`, `/accounts-payable`.
- **Cashier/Staff**: Has access to `/pos`, `/shifts`, `/products`.
- **Customer**: Confined to `/customer/*` routes.

## 9. Database Schema Summary

The database uses Entity Framework Core with the following key behaviors:
- **Cascade Deletes**: Deleting a `Store` cascades to its `Products`, `Shifts`, `Expenses`, `AccountsPayables`, and `ProductMovements`. Deleting a `Transaction` cascades to its `TransactionItems`.
- **Restrict/SetNull**: Deleting a `User` (Cashier/Manager) or `Customer` sets foreign keys to null or restricts deletion to preserve transaction history and financial integrity (e.g., `CustomerId` on `Transaction` is set to null, `CashierId` is restricted).

## 10. Known Issues and TODOs

- *Codebase Scan*: A comprehensive search for `TODO` and `FIXME` comments yielded no explicit results, indicating no immediate inline tasks are blocking.
- *Potential Considerations*: 
  - Ensure all database queries strictly filter by the current user's `StoreId` to prevent data leakage between stores.
  - Confirm that atomic transactions (EF Core `SaveChanges` wrapped in transactions) are used where partial saves could cause financial data corruption.
