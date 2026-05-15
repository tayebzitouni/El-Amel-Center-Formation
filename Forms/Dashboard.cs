using Application.Dtos;
using Application.Interface;
using Application.Services;
using Application.Validators;
using AutoMapper;
using El_Amel_Center_Formation.user_controls;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Forms
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            guna2Button3_Click(guna2Button3, EventArgs.Empty);
        }
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        private readonly IValidator<StudentCreateDto> _studentValidator;
        private readonly IValidator<SeanceCreateDto> _seanceValidator;
        private readonly IValidator<EventCreateDto> _eventValidator;
        private readonly IValidator<TeacherCreateDto> _teacherValidator;
        private readonly IValidator<FormationInscriptionCreateDto> _formationInscriptionValidator;
        private readonly IValidator<FormationCreateDto> _formationValidator;
        private readonly IValidator<StudentPaymentCreateDto> _studentPaymentValidator;
        private readonly IValidator<StudentPaymentUpdateDto> _studentPaymentUpdateValidator;
        private readonly IValidator<TeacherPaymentCreateDto> _teacherPaymentValidator;
        private readonly IValidator<TeacherPaymentUpdateDto> _teacherPaymentUpdateValidator;
        private readonly IValidator<PaymentCreateDto> _paymentValidator;
        private readonly IValidator<TeacherAttendanceCreateDto> _attendaceUnifiend;
        private readonly IValidator<PaymentUpdateDto> _paymentUpdateValidator;
        private readonly IValidator<UserCreateDto> _uservalidator;
        private readonly IValidator<SchoolInfoCreateDto> _schoolinfoValidator;
        private readonly IValidator<AttendanceCreateDto> _AttendanceValdiator;
        private readonly IValidator<CourCreateDto> _CourValidator;
        private readonly IValidator<PaymentEventDto> _paymentEventValidator;
        private readonly IValidator<UserAttendanceCreateDto> _userAttendanceValidator;
       
        private readonly StudentService _studentService;
        private readonly TeacherService _teacherService;
        private readonly EventService _eventService;
        private readonly FormationService _formationService;
        private readonly SeanceService _seanceService;
        private readonly FormationInscriptionService _formationInscriptionService;
        private readonly StudentPaymentService _studentPaymentService;
        private readonly PaymentService _paymentService;
        private readonly TeacherPaymentService _teacherPaymentService;
        private readonly UserService _userService;
        private readonly SchoolInfoService _schoolService;
        private readonly CourService _courService;
        private readonly AttendanceService _AttnedanceService;
        private readonly UnifiedAttendanceService _attendaceUnifiendService;
        private readonly EventPaymentService _eventPaymentService;
        private readonly PaymentInfoService _paymentInfoService;
        public Dashboard(
            IUnitOfWork uow,
            IMapper mapper,
            IValidator<StudentCreateDto> studentValidator,
            IValidator<TeacherCreateDto> teacherValidator,
            IValidator<SeanceCreateDto> seanceCreateValidator,
            IValidator<FormationCreateDto> formationValidator,
            IValidator<FormationInscriptionCreateDto> formationInscriptionValidator,
            IValidator<EventCreateDto> eventValidator,
            IValidator<StudentPaymentCreateDto> studentPaymentValidator,
            IValidator<StudentPaymentUpdateDto> studentPaymentUpdateValidator,
            IValidator<PaymentCreateDto> paymentCreateValidator,
            IValidator<PaymentUpdateDto> paymentUpdateValidator,
            IValidator<TeacherPaymentCreateDto> teacherPaymentValidator,
            IValidator<TeacherPaymentUpdateDto> teacherPaymentUpdateValidator,
            IValidator<UserCreateDto> usercreatvalidator,
            
            IValidator<SchoolInfoCreateDto> schoolinfovalidator,
            IValidator<CourCreateDto> coursValidator,
            IValidator<AttendanceCreateDto> attendaceValidator,
             IValidator<TeacherAttendanceCreateDto> attendacenudifined,
             IValidator<UserAttendanceCreateDto> userAttendanceValidator, IValidator<PaymentEventDto> _paymentEventValidator



        )
        {
            InitializeComponent();

            _uow = uow;
            _mapper = mapper;

            _studentValidator = studentValidator;
            _teacherValidator = teacherValidator;
            _seanceValidator = seanceCreateValidator;
            _formationValidator = formationValidator;
            _formationInscriptionValidator = formationInscriptionValidator;
            _eventValidator = eventValidator;
            _studentPaymentValidator = studentPaymentValidator;
            _studentPaymentUpdateValidator = studentPaymentUpdateValidator;
            _paymentValidator = paymentCreateValidator;
            _attendaceUnifiend = attendacenudifined;
            _userAttendanceValidator = userAttendanceValidator;
            _AttendanceValdiator = attendaceValidator;
            _paymentUpdateValidator = paymentUpdateValidator;
            _teacherPaymentValidator = teacherPaymentValidator;
            _schoolinfoValidator = schoolinfovalidator;
            _eventValidator = eventValidator;
            _CourValidator = coursValidator;
            _teacherPaymentUpdateValidator = teacherPaymentUpdateValidator;
            _uservalidator = usercreatvalidator;
            _studentService = new StudentService(_uow, _mapper, _studentValidator);
            _teacherService = new TeacherService(_uow, _mapper, _teacherValidator);
            _formationService = new FormationService(_uow, _mapper, _formationValidator);
            _seanceService = new SeanceService(_uow, _mapper, _seanceValidator);
            _formationInscriptionService = new FormationInscriptionService(_uow, _mapper, _formationInscriptionValidator);
            _studentPaymentService = new StudentPaymentService(_uow, _mapper, _studentPaymentValidator, studentPaymentUpdateValidator);
            _paymentService = new PaymentService(_uow, _mapper, _paymentValidator, _paymentUpdateValidator);
            _teacherPaymentService = new TeacherPaymentService(_uow, _mapper, _teacherPaymentValidator, _teacherPaymentUpdateValidator);
            _eventService = new EventService(uow, mapper, eventValidator);
            _userService = new UserService(_uow, _mapper, _uservalidator);
            _schoolService = new SchoolInfoService(_uow, mapper, _schoolinfoValidator);
            _courService = new CourService(_uow, _mapper, _CourValidator);
            _AttnedanceService = new AttendanceService(_uow, _mapper, _AttendanceValdiator);
            _eventPaymentService = new EventPaymentService(_uow, _mapper, _paymentEventValidator);
            _attendaceUnifiendService = new UnifiedAttendanceService(
     _uow,
     _mapper,
     _AttendanceValdiator,
     _attendaceUnifiend,
     _userAttendanceValidator
 );

            
            _paymentInfoService = new PaymentInfoService(uow, mapper);
            guna2Button7_Click(guna2Button3, EventArgs.Empty);
        }


        private void guna2Button2_Click(object sender, EventArgs e)
        {

            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new SutdentForm(_studentService, new ReportService(), _studentPaymentService));
            label2.Text = "Enfants";
        }

        private void guna2Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new DashboardForm(_studentService, _teacherService, _formationService, _studentPaymentService, _paymentService));
            label2.Text = "Tableu de Board";
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new FormationForm(_formationService, _teacherService, _studentService, _seanceService, _formationInscriptionService, _eventService, _courService, _AttnedanceService));
            label2.Text = "Classes";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new TeacherForm(_teacherService, _teacherPaymentService));
            label2.Text = "Enseignants";
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new Forms.Paiements(_studentPaymentService, _paymentService, _teacherPaymentService,
                _studentService, _formationService, _teacherService, _paymentInfoService, _eventPaymentService));
            label2.Text = "Finance";
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new Forms.documents(new ReportService(), _studentService, _teacherService, _formationService, _paymentService, _teacherPaymentService, _studentPaymentService));
            label2.Text = "Documents";

        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new Parameters(_userService, _schoolService,_paymentInfoService));
            label2.Text = "Paramètres";
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadFormInPanel(guna2Panel4, new Forms.Status(_attendaceUnifiendService,_studentService, _teacherService,_userService));
            label2.Text = "Situation";
        }
    }
}
