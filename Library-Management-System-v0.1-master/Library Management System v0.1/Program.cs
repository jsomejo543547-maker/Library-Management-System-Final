namespace Library_Management_System_v0._1
{
    internal static class Program
    {
        /// <summary>Application composition root and entry point.</summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, args) => MessageBox.Show(
                ApplicationDiagnostics.FailureMessage(args.Exception, "Unexpected UI operation"),
                "Unable to complete operation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
                ApplicationDiagnostics.Record("Unhandled application exception", args.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                ApplicationDiagnostics.Record("Unobserved background operation", args.Exception);
                args.SetObserved();
            };

            IAccountRepository accountRepository = new SqlAccountRepository();
            var session = new Security.UserSession();
            IAuthorizationService authorization = new AuthorizationService(session, accountRepository);
            IAuthenticationService authenticationService = new AuthenticationService(accountRepository, session);
            IStudentCatalogRepository catalogRepository = new SqlStudentCatalogRepository();
            IStudentCatalogService catalogService = new StudentCatalogService(catalogRepository, authorization);
            IStudentRegistrationRepository registrationRepository = new SqlStudentRegistrationRepository();
            IStudentRegistrationService registrationService = new StudentRegistrationService(registrationRepository);
            IArchiveRepository archiveRepository = new SqlArchiveRepository();
            IArchiveService archiveService = new ArchiveService(archiveRepository, authorization);
            IStudentManagementRepository studentManagementRepository = new SqlStudentManagementRepository();
            IStudentManagementService studentManagementService = new StudentManagementService(studentManagementRepository, archiveService, authorization);
            IMyBorrowedBooksRepository borrowedBooksRepository = new SqlMyBorrowedBooksRepository();
            IMyBorrowedBooksService borrowedBooksService = new MyBorrowedBooksService(borrowedBooksRepository, authorization);
            IStudentHomeDashboardService studentHomeService = new StudentHomeDashboardService(borrowedBooksService, new SqlStudentHomeLikesRepository(), authorization);
            ILeaderboardRepository leaderboardRepository = new SqlLeaderboardRepository();
            ILeaderboardService leaderboardService = new LeaderboardService(leaderboardRepository, authorization);
            IBorrowingRepository borrowingRepository = new SqlBorrowingRepository();
            IBorrowingService borrowingService = new BorrowingService(borrowingRepository, authorization);
            IReturnBooksRepository returnBooksRepository = new SqlReturnBooksRepository();
            IReturnBooksService returnBooksService = new ReturnBooksService(returnBooksRepository, authorization);
            IBookManagementRepository bookManagementRepository = new SqlBookManagementRepository();
            IBookManagementService bookManagementService = new BookManagementService(bookManagementRepository, archiveService, authorization);
            ILibrarianDashboardRepository librarianDashboardRepository = new SqlLibrarianDashboardRepository();
            ILibrarianDashboardService librarianDashboardService = new LibrarianDashboardService(librarianDashboardRepository, authorization);
            IReceiptRepository receiptRepository = new SqlReceiptRepository();
            IReceiptService receiptService = new ReceiptService(receiptRepository, authorization);

            var loginForm = new Form1();
            loginForm.AttachSessionEnded(session.End);
            loginForm.AttachPresenter(new LoginPresenter(loginForm, authenticationService));
            loginForm.AttachStudentDashboardFactory(account =>
            {
                var home = new StudentDashboard(account.UserID, account.FullName);
                home.AttachPresenter(new StudentHomeDashboardPresenter(home, studentHomeService));
                home.AttachBorrowedBooksFactory(() =>
                {
                    var borrowed = new MyBorrowedBooksForm(account.UserID);
                    borrowed.AttachPresenter(new MyBorrowedBooksPresenter(borrowed, borrowedBooksService));
                    return borrowed;
                });
                home.AttachLeaderboardsFactory(() =>
                {
                    var leaders = new LeaderboardsForm();
                    leaders.AttachPresenter(new LeaderboardPresenter(leaders, leaderboardService));
                    return leaders;
                });
                T ConfigureCollection<T>(T screen) where T : StudentCollectionForm
                {
                    screen.AttachPresenter(new StudentDashboardPresenter(screen, catalogService));
                    screen.AttachViewBookFactory((bookId, studentId) =>
                    {
                        var details = new ViewBookForm(bookId, studentId);
                        details.AttachPresenter(new ViewBookPresenter(details, catalogService));
                        return details;
                    });
                    return screen;
                }
                home.AttachCatalogFactory(() => ConfigureCollection(new BookCatalogForm(account.UserID, account.FullName)));
                home.AttachLikedBooksFactory(() => ConfigureCollection(new LikedBooksForm(account.UserID, account.FullName)));
                return home;
            });
            loginForm.AttachSignUpFormFactory(() =>
            {
                var signUp = new SignUpForm();
                signUp.AttachPresenter(new StudentRegistrationPresenter(signUp, registrationService));
                return signUp;
            });
            loginForm.AttachLibrarianDashboardFactory(account =>
            {
                var dashboard = new LibrarianDashboard(account.UserID, account.FullName);
                dashboard.AttachPresenter(new LibrarianDashboardPresenter(dashboard, librarianDashboardService));
                dashboard.AttachLeaderboardsFactory(() =>
                {
                    var leaders = new LeaderboardsForm();
                    leaders.AttachPresenter(new LeaderboardPresenter(leaders, leaderboardService));
                    return leaders;
                });
                dashboard.AttachStudentManagementFactory(actorId =>
                {
                    var management = new StudentManagementForm(actorId);
                    management.AttachPresenter(new StudentManagementPresenter(management, studentManagementService));
                    return management;
                });
                dashboard.AttachBorrowingFormFactory(() =>
                {
                    var borrowing = new BorrowingForm();
                    borrowing.AttachPresenter(new BorrowingPresenter(borrowing, borrowingService));
                    return borrowing;
                });
                dashboard.AttachReturnBooksFactory(() =>
                {
                    var returns = new ReturnBooks();
                    returns.AttachPresenter(new ReturnBooksPresenter(returns, returnBooksService));
                    return returns;
                });
                dashboard.AttachBookManagementFactory(actorId =>
                {
                    var management = new BookManagement(actorId);
                    management.AttachPresenter(new BookManagementPresenter(management, bookManagementService));
                    return management;
                });
                dashboard.AttachUnavailableBooksFactory(actorId =>
                {
                    var unavailable = new UnavailableBooksForm(actorId);
                    unavailable.AttachPresenter(new UnavailableBooksPresenter(unavailable, bookManagementService));
                    return unavailable;
                });
                dashboard.AttachReceiptFormFactory(() =>
                {
                    var receipt = new ReceiptForm();
                    receipt.AttachPresenter(new ReceiptPresenter(receipt, receiptService));
                    return receipt;
                });
                return dashboard;
            });

            Application.Run(loginForm);
        }
    }
}
