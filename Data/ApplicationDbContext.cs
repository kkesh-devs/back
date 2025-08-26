using KKESH_ROP.Enums;
using KKESH_ROP.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace KKESH_ROP.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Consultant> Consultants { get; set; }
    public DbSet<MedicalCenter> MedicalCenters { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Physician> Physicians { get; set; }
    public DbSet<ProductManager> ProductManagers { get; set; }
    public DbSet<Screener> Screeners { get; set; }
    public DbSet<Screening> Screenings { get; set; }
    public DbSet<Examination> Examinations { get; set; }
    
    public DbSet<Treatment> Treatments { get; set; }

    public DbSet<DiagnoseRequest> DiagnoseRequests { get; set; }

    public DbSet<JoinPhysicianRequests> PhysicianJoinRequests { get; set; }
    
    public DbSet<JoinMedicalCenterRequests> JoinMedicalCenterRequests { get; set; }
    
    public DbSet<Subscription> Subscriptions { get; set; }
    
    public DbSet<OtpCode> OtpCodes { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        //Users
        builder.Entity<User>().ToCollection("users");
        builder.Entity<Consultant>().ToCollection("consultants");
        builder.Entity<MedicalCenter>().ToCollection("medicalCenters");
        builder.Entity<Patient>().ToCollection("patients");
        builder.Entity<Physician>().ToCollection("Physicians");
        builder.Entity<ProductManager>().ToCollection("productManagers");
        builder.Entity<Screener>().ToCollection("screeners");
        
        
        builder.Entity<Examination>().ToCollection("examinations");
        builder.Entity<Treatment>().ToCollection("treatments");
        builder.Entity<Screening>().ToCollection("screenings");
        builder.Entity<DiagnoseRequest>().ToCollection("diagnoseRequests");
        builder.Entity<JoinPhysicianRequests>().ToCollection("JoinPhysicianRequests");
        builder.Entity<JoinMedicalCenterRequests>().ToCollection("JoinMedicalCenterRequests");
        
        builder.Entity<Subscription>().ToCollection("subscriptions");
        builder.Entity<OtpCode>().ToCollection("otpCodes");
        
    }
}