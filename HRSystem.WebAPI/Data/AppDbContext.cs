using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using HRSystem.WebAPI.Models;


namespace HRSystem.WebAPI.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
        {
            public UtcDateTimeConverter() : base(
                v => v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
            { }
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Identity tables are inherited from IdentityDbContext
        public DbSet<ErrorLog> ErrorLogs { get; set; }
        // HR System tables
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<DeductionComponent> DeductionComponents { get; set; }
        public DbSet<EmployeeDepartment> EmployeeDepartments { get; set; }
        public DbSet<EmployeeGrade> EmployeeGrades { get; set; }
        public DbSet<SalaryComponent> SalaryComponents { get; set; }
        public DbSet<EmployeeSalary> EmployeeSalaries { get; set; }
        public DbSet<Payslip> Payslips { get; set; }
        public DbSet<PayslipComponent> PayslipComponents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Important for Identity

            // Apply UTC conversion to all DateTime properties
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(DateTime)))
                {
                    property.SetValueConverter(new UtcDateTimeConverter());
                }
            }

            modelBuilder.Entity<ErrorLog>().ToTable("errorlogs", "public");

            // Table mappings
            modelBuilder.Entity<Employee>().ToTable("employees", "public");
            modelBuilder.Entity<DeductionComponent>().ToTable("deductioncomponents", "public");
            modelBuilder.Entity<EmployeeDepartment>().ToTable("employeedepartments", "public");
            modelBuilder.Entity<Department>().ToTable("departments", "public");
            modelBuilder.Entity<Grade>().ToTable("grades", "public");
            modelBuilder.Entity<Promotion>().ToTable("promotions", "public");
            modelBuilder.Entity<EmployeeGrade>().ToTable("employeegrades", "public");
            modelBuilder.Entity<SalaryComponent>().ToTable("salarycomponents", "public");
            modelBuilder.Entity<EmployeeSalary>().ToTable("employeesalaries", "public");
            modelBuilder.Entity<Payslip>().ToTable("payslips", "public");
            modelBuilder.Entity<PayslipComponent>().ToTable("payslipcomponents", "public");

            modelBuilder.Entity<PayslipComponentDTO>().HasNoKey().ToView(null);

            // Composite key configuration (Each payslip can have multiple components, and each component can appear in multiple payslips.)
            //This means:"Each combination of PayslipID and ComponentID must be unique."
            modelBuilder.Entity<PayslipComponent>()
                .HasKey(pc => new { pc.PayslipID, pc.ComponentID });

            // Relationships, Then you define how PayslipComponent is related to other tables:
            //This means:"Each PayslipComponent belongs to one Payslip, and each Payslip can have many PayslipComponents."
            modelBuilder.Entity<PayslipComponent>()
                .HasOne(pc => pc.Payslip)
                .WithMany(p => p.PayslipComponents)
                .HasForeignKey(pc => pc.PayslipID);

            // This means:"Each PayslipComponent is linked to one Component."
            //Simple Example Table:
            // PayslipID	ComponentID	Amount
            // 1	            101	   5000
            // 1	            102	   2000
            // 2	            101	   5500

        //Here, the combination of PayslipID and ComponentID is unique for each row.
            modelBuilder.Entity<PayslipComponent>()
                .HasOne(pc => pc.Component)
                .WithMany()
                .HasForeignKey(pc => pc.ComponentID);
        }
    }
}
