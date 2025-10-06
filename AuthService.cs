using System;
using System.Threading.Tasks;
using Firebase.Auth;
using UnityEngine;

public static class AuthService {

    static FirebaseAuth Auth => FirebaseInit.Auth;

    public static async Task<FirebaseUser> RegisterEmail(string email, string password, string displayName) {
        var cred = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
        await cred.User.UpdateUserProfileAsync(new UserProfile { DisplayName = displayName });
        FirebaseInit.User = cred.User;
        return cred.User;
    }

    public static async Task<FirebaseUser> LoginEmail(string email, string password) {
        var cred = await Auth.SignInWithEmailAndPasswordAsync(email, password);
        FirebaseInit.User = cred.User;
        return cred.User;
    }

    public static void Logout() {
        Auth.SignOut();
        FirebaseInit.User = null;
    }

    public static async Task SendPasswordReset(string email) {
        await Auth.SendPasswordResetEmailAsync(email);
    }

    // ใช้กรณีผู้เล่นเคยเล่นแบบ Anonymous มาก่อน แล้วอยากผูกอีเมลภายหลัง
    public static async Task LinkAnonymousToEmail(string email, string password) {
        var user = FirebaseInit.User;
        if (user == null) throw new Exception("No signed-in user.");
        var credential = EmailAuthProvider.GetCredential(email, password);
        await user.LinkWithCredentialAsync(credential);
        FirebaseInit.User = Auth.CurrentUser; // refresh
    }
}
