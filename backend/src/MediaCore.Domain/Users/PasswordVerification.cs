namespace MediaCore.Domain.Users;

public enum PasswordVerification
{
    Failed,
    Success,
    SuccessRehashNeeded,
}
