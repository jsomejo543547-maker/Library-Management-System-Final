namespace Library_Management_System_v0._1.Views;

public interface IStudentRegistrationView
{
    void ShowUsernameExists();
    void ShowRegistrationSuccess();
    void ShowRegistrationError(Exception exception);
    void CloseAfterRegistration();
}
