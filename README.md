# ZiPrint - Dashboard & Employee Information System

## Overview
This project implements two fully functional, responsive pages based on Figma designs:
1. **ANDON Dashboard** - Production monitoring with real-time operator data
2. **Employee Information** - Employee management with search and filtering

## 🎯 Features Implemented

### Dashboard Page (`/dashboard`)
- **Shift Tracking**: Display current and next shift data with part counts and targets
- **Operator Performance**: Visual bar charts showing production counts per operator
- **Real-time Status**: Active/inactive indicators for each operator
- **Auto-refresh**: Updates every 30 seconds automatically
- **Responsive Design**: Adapts to all screen sizes (desktop, tablet, mobile)

### Employee Information Page (`/employee-information`)
- **Employee Search**: Search by Employee ID with real-time filtering
- **Plant Filter**: Filter employees by plant name using dropdown
- **Detailed View**: Display complete employee details when searching by ID
- **Employee Table**: Sortable table showing date of joining, password, status
- **Delete Functionality**: Remove employees with confirmation logging
- **Status Management**: Visual badges for active/inactive employees
- **Responsive Layout**: Sidebar collapses on mobile devices

## 📁 Project Structure

```
ziprint/
├── Models/
│   ├── DashboardModels.cs      # ShiftData, OperatorData, DashboardData
│   └── EmployeeModels.cs       # Employee, EmployeeStatus
├── Services/
│   ├── DashboardService.cs     # Dashboard data generation & logging
│   └── EmployeeService.cs      # Employee CRUD operations & logging
├── Components/Pages/
│   ├── Dashboard.razor         # ANDON Dashboard page
│   ├── Dashboard.razor.css     # Dashboard styling
│   ├── EmployeeInfo.razor      # Employee Information page
│   └── EmployeeInfo.razor.css  # Employee Info styling
└── Program.cs                  # Service registration
```

## 🎨 Design Implementation

### Dashboard Design Features
- **Gradient Background**: Linear gradient from #005C44 to #297B4B
- **Card Layout**: White cards with shadow effects and rounded corners
- **Color Scheme**: Primary green (#006A4E) with accent colors
- **Typography**: Roboto font family (300, 400, 600, 700 weights)
- **Charts**: Custom bar charts with gradient fills
- **Responsive Grid**: 2-column layout on desktop, stacked on mobile

### Employee Info Design Features
- **Sidebar Navigation**: Fixed sidebar with logo and controls
- **Clean White Background**: Professional corporate design
- **Table Design**: Striped rows with hover effects
- **Status Badges**: Color-coded (green for active, red for inactive)
- **Form Controls**: Custom-styled dropdowns and inputs
- **Action Buttons**: Delete buttons with SVG icons

## 🔧 Technical Implementation

### Models
- **DashboardModels**: ShiftData, OperatorData, DashboardData
- **EmployeeModels**: Employee entity with full details, EmployeeStatus enum

### Services
- **DashboardService** (Scoped):
  - Generates dummy dashboard data
  - Random production counts for realism
  - Comprehensive logging for all operations
  
- **EmployeeService** (Singleton):
  - In-memory employee storage
  - CRUD operations with logging
  - Plant filtering and search
  - Pre-populated with 6 dummy employees

### Pages
- **Dashboard.razor**:
  - Interactive server rendering
  - Auto-refresh with Timer
  - Dynamic bar height calculations
  - Comprehensive error handling
  
- **EmployeeInfo.razor**:
  - Interactive server rendering
  - Two-way data binding
  - Real-time search filtering
  - Delete with confirmation

## 🚀 Running the Application

1. **Build the project**:
   ```bash
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

3. **Access the pages**:
   - Dashboard: http://localhost:5126/dashboard
   - Employee Info: http://localhost:5126/employee-information

## 📊 Dummy Data

### Dashboard
- **Current Shift**: B1223450 (600-800 parts, target 747)
- **Next Shift**: B1223451 (600-800 parts, target 750)
- **Operators**: 2 operators (S-05, S-06) with production counts

### Employees
6 pre-configured employees:
- **A861** - Kare Gowda (Manager, Bangalore Plant)
- **A862** - Rahul Sharma (Supervisor, Bangalore Plant)
- **A863** - Priya Patel (Operator, Mumbai Plant)
- **A864** - Amit Kumar (Technician, Bangalore Plant - Inactive)
- **A865** - Sneha Reddy (Quality Inspector, Chennai Plant)
- **A866** - Vikram Singh (Maintenance Engineer, Mumbai Plant)

## 📱 Responsive Breakpoints

### Dashboard
- **Desktop** (>1400px): Full 2-column layout
- **Tablet** (768px-1400px): Stacked layout
- **Mobile** (<768px): Compact layout with smaller fonts

### Employee Info
- **Desktop** (>1400px): Sidebar + main content
- **Tablet** (768px-1400px): Horizontal sidebar
- **Mobile** (<768px): Stacked sidebar with compact table

## 🎯 Logging

All operations are logged using ILogger:
- Dashboard data fetching
- Employee CRUD operations
- Search and filter actions
- Error handling and exceptions
- Real-time operation tracking

## 🔄 Interactive Features

### Dashboard
- **Auto-refresh**: Updates every 30 seconds
- **Visual indicators**: Green dots for active operators
- **Dynamic charts**: Height calculated based on production count
- **Responsive bars**: Adjust to container size

### Employee Info
- **Live search**: Filters as you type
- **Plant dropdown**: Changes employee list
- **View button**: Applies filters
- **Delete action**: Removes employee with logging
- **Status badges**: Visual status indication

## 🎨 CSS Features

- **CSS Variables**: For consistent theming
- **Flexbox & Grid**: Modern layout techniques
- **Media Queries**: Responsive design
- **Transitions**: Smooth hover effects
- **Drop Shadows**: Depth and elevation
- **Gradients**: Visual appeal

## ✨ Future Enhancements

- Database integration (Entity Framework Core)
- Real-time SignalR updates
- User authentication
- Export to Excel/PDF
- Advanced filtering and sorting
- Charts with Chart.js or similar
- Print functionality
- Multi-language support

## 📝 Notes

- All data is generated in-memory (no database)
- Services use dependency injection
- Comprehensive error handling throughout
- Follows C# naming conventions
- Responsive design tested across breakpoints
- Figma design specifications followed precisely

## 🔧 Technology Stack

- **.NET 10.0** - Latest .NET framework
- **Blazor Server** - Interactive server-side rendering
- **Razor Components** - Component-based UI
- **CSS3** - Modern styling with Grid and Flexbox
- **Roboto Font** - Google Fonts typography

---

**Built with ❤️ for ZiPrint Manufacturing**
