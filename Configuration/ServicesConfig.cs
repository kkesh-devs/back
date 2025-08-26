using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Interfaces.IServices;
using KKESH_ROP.Repositories;
using KKESH_ROP.Services;

namespace KKESH_ROP.Configuration;

public static class ServicesConfig
{
    public static void AddServices(this IServiceCollection services)
    {

        //Repositories
        //Users
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IConsultantRepository, ConsultantRepository>();
        services.AddScoped<IScreenerRepository, ScreenerRepository>();
        services.AddScoped<IProductManagerRepository, ProductManagerRepository>();
        services.AddScoped<IMedicalCenterRepository, MedicalCenterRepository>();
        services.AddScoped<IPhysicianRepository, PhysicianRepository>();
        
        
        //Payments
        services.AddScoped<ITapPaymentRepository, TapPaymentRepository>();
        services.AddScoped<ITapPaymentService, TapPaymentService>();


        services.AddScoped<ITreatmentRepository, TreatmentRepository>();
        services.AddScoped<IExaminationRepository, ExaminationRepository>();
        services.AddScoped<IScreeningRepository, ScreeningRepository>();
        services.AddScoped<IDiagnoseRequestRepository, DiagnoseRequestRepository>();
        services.AddScoped<IJoinMedicalCenterRepository, JoinMedicalCenterRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        
        
        //Helpers
        services.AddScoped<TokenHelper>();
    }
}