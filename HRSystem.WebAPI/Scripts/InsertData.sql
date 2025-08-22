
-- Step 1: Insert Departments
INSERT INTO Departments (DepartmentName) VALUES
('HR'), ('Finance'), ('Engineering'), ('Marketing'), ('Sales') ON CONFLICT (DepartmentName) DO NOTHING;

-- Step 2: Insert Grades
INSERT INTO Grades (GradeName, PromotionCycle) VALUES
('A', 'Annual'), ('B', 'Bi-Annual'), ('C', 'Quarterly') ON CONFLICT (GradeName) DO NOTHING;

-- Step 3: Insert Employees
INSERT INTO Employees (Name, DOB, DOJ) VALUES
('Alice Sharma', '1990-05-12', '2020-01-15'),
('Bob Mehta', '1985-08-23', '2018-03-10'),
('Charlie Patel', '1992-11-30', '2021-07-01'),
('Diana Roy', '1988-02-14', '2019-09-20'),
('Ethan Desai', '1995-06-05', '2022-04-25') ON CONFLICT (Name, DOB, DOJ) DO NOTHING;

-- Step 4: Insert EmployeeDepartments
INSERT INTO EmployeeDepartments (EmployeeID, DepartmentID, StartDate, EndDate) VALUES
(101, 1, '2020-01-15', '2025-07-21'),
(102, 2, '2018-03-10', '2025-07-21'),
(103, 3, '2021-07-01', '2025-07-21'),
(104, 4, '2019-09-20', '2025-07-21'),
(105, 5, '2022-04-25', '2025-07-21');

-- Step 5: Insert EmployeeGrades
INSERT INTO EmployeeGrades (EmployeeID, GradeID, StartDate, EndDate) VALUES
(101, 1, '2020-01-15', '2025-07-21'),
(102, 2, '2018-03-10', '2025-07-21'),
(103, 3, '2021-07-01', '2025-07-21'),
(104, 2, '2019-09-20', '2025-07-21'),
(105, 1, '2022-04-25', '2025-07-21');

-- Step 6: Insert SalaryComponents
INSERT INTO SalaryComponents (ComponentName, ComponentType, IsTaxable) VALUES
('Basic Pay', 'Earning', TRUE),
('House Rent Allowance', 'Earning', TRUE),
('Medical Reimbursement', 'Earning', FALSE),
('Provident Fund', 'Deduction', TRUE),
('Professional Tax', 'Deduction', TRUE) ON CONFLICT (ComponentName) DO NOTHING;

-- Step 7: Insert EmployeeSalaries
INSERT INTO EmployeeSalaries (EmployeeID, ComponentID, Amount) VALUES
(101, 1, 30000.00),
(101, 2, 10000.00),
(102, 1, 35000.00),
(103, 3, 5000.00),
(104, 4, 3000.00);

-- Step 8: Insert Promotions
INSERT INTO Promotions (EmployeeID, OldGradeID, NewGradeID, PromotionDate) VALUES
(101, 2, 1, '2021-01-01'),
(102, 3, 2, '2019-06-01'),
(103, 1, 3, '2021-07-01'),
(104, 3, 2, '2020-09-20'),
(105, 3, 1, '2022-04-25');

-- Step 9: Insert Payslips
INSERT INTO Payslips (EmployeeID, Month, Year, PayslipDate, TotalEarnings, TotalDeductions, NetPay) VALUES
(101, 6, 2025, '2025-06-30', 40000.00, 5000.00, 35000.00),
(102, 6, 2025, '2025-06-30', 45000.00, 7000.00, 38000.00),
(103, 6, 2025, '2025-06-30', 30000.00, 3000.00, 27000.00),
(104, 6, 2025, '2025-06-30', 32000.00, 4000.00, 28000.00),
(105, 6, 2025, '2025-06-30', 28000.00, 2000.00, 26000.00);

-- Step 10: Insert PayslipComponents
INSERT INTO PayslipComponents (PayslipID, ComponentID, Amount) VALUES
(1, 1, 30000.00),
(1, 2, 10000.00),
(2, 1, 35000.00),
(2, 2, 10000.00),
(3, 3, 5000.00);

-- Step 11: Insert DeductionComponents
INSERT INTO DeductionComponents (DeductionName, Rule) VALUES
('PF', '12% of Basic'),
('Professional Tax', 'Fixed 200'),
('Income Tax', 'As per slab'),
('ESI', '1.75% of Gross'),
('Loan EMI', 'Fixed 1000') ON CONFLICT (DeductionName) DO NOTHING;
