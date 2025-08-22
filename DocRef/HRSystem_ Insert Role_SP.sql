-- Stored Procedure: GetAllRoles

    CREATE OR REPLACE FUNCTION GetAllRoles()
    RETURNS TABLE (
        Id TEXT,
        Name TEXT,
        NormalizedName TEXT,
        ConcurrencyStamp TEXT
    )
    LANGUAGE sql
    AS $$
    SELECT "Id", "Name", "NormalizedName", "ConcurrencyStamp" FROM "AspNetRoles";
    $$;
    

-- Stored Procedure: GetRoleById

    CREATE OR REPLACE FUNCTION GetRoleById(p_id TEXT)
    RETURNS TABLE (
        Id TEXT,
        Name TEXT,
        NormalizedName TEXT,
        ConcurrencyStamp TEXT
    )
    LANGUAGE sql
    AS $$
    SELECT "Id", "Name", "NormalizedName", "ConcurrencyStamp"
    FROM "AspNetRoles"
    WHERE "Id" = p_id;
    $$;
    

-- Stored Procedure: CreateRole

    CREATE OR REPLACE PROCEDURE CreateRole(
        IN p_id TEXT,
        IN p_name TEXT,
        IN p_normalized_name TEXT,
        IN p_concurrency_stamp TEXT
    )
    LANGUAGE plpgsql
    AS $$
    BEGIN
        INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
        VALUES (p_id, p_name, p_normalized_name, p_concurrency_stamp);
    END;
    $$;
    

-- Stored Procedure: UpdateRole

    CREATE OR REPLACE PROCEDURE UpdateRole(
        IN p_id TEXT,
        IN p_name TEXT,
        IN p_normalized_name TEXT,
        IN p_concurrency_stamp TEXT
    )
    LANGUAGE plpgsql
    AS $$
    BEGIN
        UPDATE "AspNetRoles"
        SET "Name" = p_name,
            "NormalizedName" = p_normalized_name,
            "ConcurrencyStamp" = p_concurrency_stamp
        WHERE "Id" = p_id;
    END;
    $$;
    

-- Stored Procedure: DeleteRole

    CREATE OR REPLACE PROCEDURE DeleteRole(
        IN p_id TEXT
    )
    LANGUAGE plpgsql
    AS $$
    BEGIN
        DELETE FROM "AspNetRoles"
        WHERE "Id" = p_id;
    END;
    $$;
    
=============================================================================================================================================
Instead of below : 
CREATE TABLE Roles (
    RoleId SERIAL PRIMARY KEY,
    RoleName VARCHAR(50) UNIQUE NOT NULL
);

-- Sample Roles
INSERT INTO Roles (RoleName) VALUES
('Admin'),
('HR'),
('Employee');

use this existing one:
AspNetRoles
- Id (PK)
- Name


==================================
 Menus Table (unchanged) :
CREATE TABLE Menus (
    MenuId SERIAL PRIMARY KEY,
    Label VARCHAR(100) NOT NULL,
    ControllerName VARCHAR(100) NOT NULL,
    ActionName VARCHAR(100),
    Icon VARCHAR(100)
);

-- Sample AdminLTE-style Menus
INSERT INTO Menus (Label, ControllerName, ActionName, Icon) VALUES
('Emp Mgmt.', 'Employees', 'Index', 'fas fa-users'),
('Dept. Mgmt.', 'Departments', 'Index', 'fas fa-building'),
('Emp. Grd. Assign.', 'EmployeeGrades', 'Index', 'fas fa-layer-group'),
('Emp. Dept. Assign.', 'EmployeeAssignments', 'Index', 'fas fa-user-tag'),
('Grd. Mgmt.', 'Grades', 'Index', 'fas fa-star'),
('Sal. Comp. Mgmt.', 'SalaryComponents', 'Index', 'fas fa-money-bill'),
('Emp. Payslip', 'Payslips', 'Index', 'fas fa-file-invoice-dollar'),
('My Payslips', 'Payslips', 'Index', 'fas fa-file-invoice');


====================================
This table get change : 

CREATE TABLE RoleMenus (
    RoleMenuId SERIAL PRIMARY KEY,
    RoleId TEXT NOT NULL,
    MenuId INT NOT NULL,
    FOREIGN KEY (RoleId) REFERENCES "AspNetRoles"("Id") ON DELETE CASCADE,
    FOREIGN KEY (MenuId) REFERENCES Menus(MenuId) ON DELETE CASCADE
);

-- Sample RoleMenu Mapping
-- Admin gets all menus
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT r.RoleId, m.MenuId
FROM Roles r, Menus m
WHERE r.RoleName = 'Admin';

-- HR gets selected menus
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT r.RoleId, m.MenuId
FROM Roles r
JOIN Menus m ON m.Label IN ('Emp Mgmt.', 'Dept. Mgmt.', 'Emp. Dept. Assign.', 'Emp. Payslip')
WHERE r.RoleName = 'HR';

-- Employee gets only "My Payslips"
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT r.RoleId, m.MenuId
FROM Roles r
JOIN Menus m ON m.Label = 'My Payslips'
WHERE r.RoleName = 'Employee';

==
To: 

CREATE TABLE RoleMenus (
    RoleMenuId SERIAL PRIMARY KEY,
    RoleId UUID NOT NULL,
    MenuId INT NOT NULL,
    FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id),
    FOREIGN KEY (MenuId) REFERENCES Menus(MenuId)
);

✅ Note: RoleId is now UUID to match AspNetRoles.Id.

✅ Sample Data Insert (using your existing role IDs)

-- Insert Menus
INSERT INTO Menus (Label, ControllerName, ActionName, Icon) VALUES
('Emp Mgmt.', 'Employees', 'Index', 'fas fa-users'),
('Dept. Mgmt.', 'Departments', 'Index', 'fas fa-building'),
('Emp. Grd. Assign.', 'EmployeeGrades', 'Index', 'fas fa-layer-group'),
('Emp. Dept. Assign.', 'EmployeeAssignments', 'Index', 'fas fa-user-tag'),
('Grd. Mgmt.', 'Grades', 'Index', 'fas fa-star'),
('Sal. Comp. Mgmt.', 'SalaryComponents', 'Index', 'fas fa-money-bill'),
('Emp. Payslip', 'Payslips', 'Index', 'fas fa-file-invoice-dollar'),
('My Payslips', 'Payslips', 'Index', 'fas fa-file-invoice');

-- Insert RoleMenus (example for Admin)
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT '7e1fa21d-7352-4f42-adfc-de7038b9a5a7', MenuId FROM Menus;

-- HR role
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT '3f6c0e12-4d57-4c35-bd83-f767b7b3c6c6', MenuId
FROM Menus WHERE Label IN ('Emp Mgmt.', 'Dept. Mgmt.', 'Emp. Dept. Assign.', 'Emp. Payslip');

-- Employee role
INSERT INTO RoleMenus (RoleId, MenuId)
SELECT '49353131-e5f5-442b-b9ca-ce48597e73ec', MenuId
FROM Menus WHERE Label = 'My Payslips';


============================================================================================================================
when identity related data:


SELECT u."UserName", r."Name" AS "Role"
FROM public."AspNetUsers" u
JOIN public."AspNetUserRoles" ur ON u."Id" = ur."UserId"
JOIN public."AspNetRoles" r ON ur."RoleId" = r."Id";


INSERT INTO public."AspNetUserRoles" ("UserId", "RoleId")
VALUES 
('a17b78b8-1805-48be-ab38-f94605820600', 'fbeb3802-e6f5-442b-8eca-ea585797e3ec'),
('c6265b49-9eed-4548-9f1e-8376a8e49e30', '4f53d311-52c6-4692-abd3-8c77a673b602');





============================================================================================================================


