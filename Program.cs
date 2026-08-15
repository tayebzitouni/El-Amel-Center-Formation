using Application.Dtos;
using Application.Interface;
using Application.Mapping;
using Application.Services;
using Application.Validators;
using AutoMapper;
using Core.Models;
using El_Amel_Center_Formation.Forms;
using El_Amel_Center_Formation.Helpers;
using FluentValidation;
using Infrastructure.data;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Windows.Forms;

namespace El_Amel_Center_Formation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            EnsureDatabaseAvailable();
            var host = CreateHostBuilder().Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var uow = services.GetRequiredService<IUnitOfWork>();
                var mapper = services.GetRequiredService<IMapper>();

                var studentValidator = services.GetRequiredService<IValidator<StudentCreateDto>>();
                var teacherValidator = services.GetRequiredService<IValidator<TeacherCreateDto>>();
                var formationValidator = services.GetRequiredService<IValidator<FormationCreateDto>>();
                var seanceValidator = services.GetRequiredService<IValidator<SeanceCreateDto>>();
                var eventValidator = services.GetRequiredService<IValidator<EventCreateDto>>();
                var AttendaceValidator = services.GetRequiredService<IValidator<AttendanceCreateDto>>();
                var inscriptionValidator = services.GetRequiredService<IValidator<FormationInscriptionCreateDto>>();

                var paymentEventValidator = services.GetRequiredService<IValidator<PaymentEventDto>>();

                var atendaceUndifiend = services.GetRequiredService<IValidator<TeacherAttendanceCreateDto>>();

                var studentPaymentCreateValidator = services.GetRequiredService<IValidator<StudentPaymentCreateDto>>();
                var studentPaymentUpdateValidator = services.GetRequiredService<IValidator<StudentPaymentUpdateDto>>();

                var UserAttendanceCreateValidator = services.GetRequiredService<IValidator<UserAttendanceCreateDto>>();

                var teacherPaymentCreateValidator = services.GetRequiredService<IValidator<TeacherPaymentCreateDto>>();
                var teacherPaymentUpdateValidator = services.GetRequiredService<IValidator<TeacherPaymentUpdateDto>>();

                var paymentCreateValidator = services.GetRequiredService<IValidator<PaymentCreateDto>>();
                var paymentUpdateValidator = services.GetRequiredService<IValidator<PaymentUpdateDto>>();
                var SchoolInfoValidator = services.GetRequiredService<IValidator<SchoolInfoCreateDto>>();
                var userAttendanceValidator =
    services.GetRequiredService<IValidator<UserAttendanceCreateDto>>();
                var courValidator = services.GetRequiredService<IValidator<CourCreateDto>>();

                var userValidator = services.GetRequiredService<IValidator<UserCreateDto>>();
                try
                {
                    var context = services.GetRequiredService<AppDbContext>();
                    SeedData.Initialize(context,new UserService(uow,mapper,userValidator));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du seeding : {ex.Message}");
                }



                ApplicationConfiguration.Initialize();
                ResponsiveFormHelper.EnableForApplication();
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar");

                System.Windows.Forms.Application.Run(new Login(
        uow,
        mapper,
        studentValidator,
        teacherValidator,
        seanceValidator,
        formationValidator,
        inscriptionValidator,
        eventValidator,
        studentPaymentCreateValidator,
        studentPaymentUpdateValidator,
        paymentCreateValidator,
        paymentUpdateValidator,
        teacherPaymentCreateValidator,
        teacherPaymentUpdateValidator,
        userValidator,
        SchoolInfoValidator,
        courValidator,
        AttendaceValidator,
        atendaceUndifiend,
        userAttendanceValidator, paymentEventValidator
    ));





            }
            ;           
        }


        static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Database
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlite($"Data Source={GetDatabasePath()}"));

                    // AutoMapper
                    services.AddAutoMapper(typeof(MappingProfile));

                    // Unit of Work
                    services.AddScoped<IUnitOfWork, UnitOfWork>();

                    // Validators
                    services.AddScoped<IValidator<StudentCreateDto>, StudentValidator>();
                    services.AddScoped<IValidator<TeacherCreateDto>, TeacherValidator>();
                    services.AddScoped<IValidator<FormationCreateDto>, FormationValidator>();
                    services.AddScoped<IValidator<UserCreateDto>, UserCreateValidator>();
                    services.AddScoped<IValidator<SeanceCreateDto>, SeanceCreateDtoValidator>();
                    services.AddScoped<IValidator<FormationInscriptionCreateDto>, FormationInscriptionValidator>();
                    services.AddScoped<IValidator<EventCreateDto>, EventCreateDtoValidator>();
                    services.AddScoped<IValidator<SchoolInfoCreateDto>, SchoolInfoValidator>();
                    services.AddScoped<IValidator<AttendanceCreateDto>, AttendanceCreateValidator>();
                    // Payment-related


                    services.AddScoped<IValidator<PaymentEventDto>, PaymentEventValidator>();
                    services.AddScoped<IValidator<UserAttendanceCreateDto>, UserAttendanceCreateValidator>();



                    services.AddScoped<IValidator<PaymentCreateDto>, PaymentCreateValidator>();
                    services.AddScoped<IValidator<PaymentUpdateDto>, PaymentUpdateValidator>();
                    services.AddScoped<IValidator<TeacherPaymentCreateDto>, TeacherPaymentValidator>();
                    services.AddScoped<IValidator<TeacherPaymentUpdateDto>, TeacherPaymentUpdateValidator>();
                    services.AddScoped<IValidator<StudentPaymentCreateDto>, StudentPaymentValidator>();
                    services.AddScoped<IValidator<StudentPaymentUpdateDto>, StudentPaymentUpdateValidator>();
                    services.AddScoped<IValidator<CourCreateDto>, CourCreateValidator>();
                    services.AddScoped<IValidator<TeacherAttendanceCreateDto>, TeacherAttendanceCreateDtoValidator>();


                    services.AddSingleton<FormationBridge>(sp =>
    new FormationBridge(
        sp.GetRequiredService<IFormationService>(),
        sp.GetRequiredService<IStudentService>(),
        sp.GetRequiredService<ISeanceService>()
    ));

                    services.AddSingleton<SeanceBridge>(sp =>
                        new SeanceBridge(sp.GetRequiredService<ISeanceService>()));

                    services.AddSingleton<AttendanceBridge>(sp =>
                        new AttendanceBridge(sp.GetRequiredService<AttendanceService>(), (sp.GetRequiredService<SeanceService>())));


                    services.AddScoped<IStudentService, StudentService>();
                    services.AddScoped<IFormationInscriptionService, FormationInscriptionService>();
                    services.AddScoped<ISeanceService, SeanceService>();
                    services.AddScoped<ITeacherService, TeacherService>();
                    services.AddScoped<ISchoolInfoService, SchoolInfoService>();
                    services.AddScoped<IFormationService, FormationService>();
                    services.AddScoped<IPaymentInfoService, PaymentInfoService>();
                    services.AddScoped<ITeacherPaymentService, TeacherPaymentService>();
                    services.AddScoped<IStudentPaymentService, StudentPaymentService>();
                    services.AddScoped<IPaymentService, PaymentService>();
                    services.AddScoped<IUserService, UserService>();
                    services.AddScoped<IEventPaymentService, EventPaymentService>();
                    services.AddScoped<IReportService, ReportService>();
                    services.AddScoped<ICourService, CourService>();
                    services.AddScoped<IAttendanceService, AttendanceService>();
                    services.AddScoped<ITeacherAttendanceService, TeacherAttendanceService>();
                    services.AddScoped<IUnifiedAttendanceService, UnifiedAttendanceService>();
                    
                });
        }

        private static string GetDatabasePath()
        {
            var appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "El Amel Center Formation");

            Directory.CreateDirectory(appDataFolder);
            return Path.Combine(appDataFolder, "ElAmelSchool.db");
        }

        private static void EnsureDatabaseAvailable()
        {
            var databasePath = GetDatabasePath();
            if (File.Exists(databasePath))
                return;

            var bundledDatabasePath = Path.Combine(AppContext.BaseDirectory, "ElAmelSchool.db");
            if (File.Exists(bundledDatabasePath))
                File.Copy(bundledDatabasePath, databasePath);
        }
    }
}
