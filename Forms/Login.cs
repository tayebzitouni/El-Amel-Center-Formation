using Application.Dtos;
using Application.Interface;
using Application.Services;
using Application.Validators;
using AutoMapper;
using FluentValidation;
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Forms
{
    public partial class Login : Form
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<StudentCreateDto> _studentValidator;
        private readonly IValidator<SeanceCreateDto> _seanceValidator;
        private readonly IValidator<EventCreateDto> _eventValidator;
        private readonly IValidator<UserAttendanceCreateDto> _userAttendanceValidator;

        private readonly IValidator<TeacherCreateDto> _teacherValidator;
        private readonly IValidator<FormationInscriptionCreateDto> _formationInscriptionValidator;
        private readonly IValidator<FormationCreateDto> _formationValidator;
        private readonly IValidator<StudentPaymentCreateDto> _studentPaymentValidator;
        private readonly IValidator<StudentPaymentUpdateDto> _studentPaymentUpdateValidator;
        private readonly IValidator<TeacherPaymentCreateDto> _teacherPaymentValidator;
        private readonly IValidator<TeacherAttendanceCreateDto> _attendaceUnifiend;
        private readonly IValidator<TeacherPaymentUpdateDto> _teacherPaymentUpdateValidator;
        private readonly IValidator<PaymentCreateDto> _paymentValidator;
        private readonly IValidator<PaymentUpdateDto> _paymentUpdateValidator;
        private readonly IValidator<UserCreateDto> _uservalidator;
        private readonly IValidator<SchoolInfoCreateDto> _schoolinfoValidator;
        private readonly IValidator<CourCreateDto> _courValidator;
        private readonly IValidator<PaymentEventDto> _paymentEventValidator;
        private readonly EventPaymentService _eventPaymentService;
        private readonly AttendanceService _AttnedanceService;
        private readonly IValidator<AttendanceCreateDto> _AttendanceValdiator;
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
        private readonly SchoolInfoService _schoolInfoService;
        private readonly CourService _courService;
        private readonly PaymentInfoService _paymentInfoService;
        

        private readonly UnifiedAttendanceService _attendaceUnifiendService;
        public Login(IUnitOfWork uow,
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
            
            IValidator<UserCreateDto> uservalidator, IValidator<SchoolInfoCreateDto> schoolinfovalidator, 
            IValidator<CourCreateDto> courcretadto, IValidator<AttendanceCreateDto> attendaceValidator,
            IValidator<TeacherAttendanceCreateDto> attendacenudifined, IValidator<UserAttendanceCreateDto> userAttendanceValidator, IValidator<PaymentEventDto> paymentEventValidator)
        {
            InitializeComponent();
            _uow = uow;
            _mapper = mapper;
            _schoolinfoValidator = schoolinfovalidator;
            _studentValidator = studentValidator;
            _teacherValidator = teacherValidator;
            _seanceValidator = seanceCreateValidator;
            _formationValidator = formationValidator;
            _formationInscriptionValidator = formationInscriptionValidator;
            _eventValidator = eventValidator;
            _studentPaymentValidator = studentPaymentValidator;
            _studentPaymentUpdateValidator = studentPaymentUpdateValidator;
            _paymentValidator = paymentCreateValidator;
            _paymentUpdateValidator = paymentUpdateValidator;
            _teacherPaymentValidator = teacherPaymentValidator;
            _teacherPaymentUpdateValidator = teacherPaymentUpdateValidator;
            _uservalidator = uservalidator;
            _attendaceUnifiend = attendacenudifined;
            _courValidator = courcretadto;
            _userAttendanceValidator = userAttendanceValidator;
            _paymentEventValidator = paymentEventValidator;
            _AttendanceValdiator = attendaceValidator;
            _studentService = new StudentService(_uow, _mapper, _studentValidator);
            _teacherService = new TeacherService(_uow, _mapper, _teacherValidator);
            _formationService = new FormationService(_uow, _mapper, _formationValidator);
            _seanceService = new SeanceService(_uow, _mapper, _seanceValidator);
            _formationInscriptionService = new FormationInscriptionService(_uow, _mapper, _formationInscriptionValidator);
            _studentPaymentService = new StudentPaymentService(_uow, _mapper, _studentPaymentValidator, studentPaymentUpdateValidator);
            _paymentService = new PaymentService(_uow, _mapper, _paymentValidator, _paymentUpdateValidator);
            _teacherPaymentService = new TeacherPaymentService(_uow, _mapper, _teacherPaymentValidator, _teacherPaymentUpdateValidator);
            _eventService = new EventService(_uow, mapper, eventValidator);
            _eventPaymentService = new EventPaymentService(_uow, mapper, _paymentEventValidator);
            _userService = new UserService(_uow, _mapper, _uservalidator);
            _schoolInfoService = new SchoolInfoService(_uow, mapper, schoolinfovalidator);
            _courService = new CourService(_uow, mapper, courcretadto);
            _AttnedanceService = new AttendanceService(_uow, _mapper, _AttendanceValdiator);
            _attendaceUnifiendService = new UnifiedAttendanceService(
        uow,
        mapper,
        _AttendanceValdiator,
        _attendaceUnifiend,
        _userAttendanceValidator
    );

            _paymentInfoService = new PaymentInfoService(uow, mapper);
        }




        public Login()
        {
            InitializeComponent();
          
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }



        private void guna2HtmlLabel8_MouseHover(object sender, EventArgs e)
        {

        }



        private void guna2Button2_Click(object sender, EventArgs e)
        {
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public void LoadFormInForm(Form childForm, Form parentForm)
        {
            if (childForm == null || parentForm == null)
                return;

            // Make it a control
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;


            parentForm.Controls.Add(childForm);
            parentForm.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            string email = guna2TextBox1.Text.Trim();
            string password = guna2TextBox2.Text.Trim();

            // Validate input
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez saisir l'email et le mot de passe !");
                return;
            }

            try
            {
                var user = await _userService.LoginAsync(new UserLoginDto { email = email, Password = password });

                if (user != null)
                {
                    // Check if dependencies are not null
                    if (_uow == null || _mapper == null || _userService == null)
                    {
                        MessageBox.Show("Erreur d'initialisation de l'application !");
                        return;
                    }

                    this.Hide();

                    var dashboard = new Dashboard(
     _uow,
     _mapper,
     _studentValidator,
     _teacherValidator,
     _seanceValidator,
     _formationValidator,
     _formationInscriptionValidator,
     _eventValidator,
     _studentPaymentValidator,
     _studentPaymentUpdateValidator,
     _paymentValidator,
     _paymentUpdateValidator,
     _teacherPaymentValidator,
     _teacherPaymentUpdateValidator,
     _uservalidator,
     _schoolinfoValidator,
     _courValidator,
     _AttendanceValdiator,
     _attendaceUnifiend,
     _userAttendanceValidator, _paymentEventValidator
 );


                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show("Email ou mot de passe incorrect !");
                }
            }
            catch (NullReferenceException nullEx)
            {
                MessageBox.Show("Email ou mot de passe incorrect !");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la connexion: {ex.Message}");
            }
        }
    }
}
