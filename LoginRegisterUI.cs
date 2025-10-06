using System;
using System.Threading.Tasks;
using TMPro;               // ถ้าใช้ TextMeshPro
using UnityEngine;
using UnityEngine.UI;

public class LoginRegisterUI : MonoBehaviour {
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject loadingPanel;

    [Header("Login Fields")]
    public TMP_InputField loginEmail;
    public TMP_InputField loginPassword;
    public TextMeshProUGUI loginError;

    [Header("Register Fields")]
    public TMP_InputField registerDisplayName;
    public TMP_InputField registerEmail;
    public TMP_InputField registerPassword;
    public TMP_InputField registerPasswordConfirm;
    public TextMeshProUGUI registerError;

    [Header("Status")]
    public TextMeshProUGUI statusText;

    async void Start() {
        // รอ Firebase พร้อม
        while (!FirebaseInit.Ready) await Task.Yield();
        ShowLogin();
    }

    // UI Switchers
    public void ShowLogin()    { loginPanel.SetActive(true); registerPanel.SetActive(false); SetLoading(false); ClearErrors(); }
    public void ShowRegister() { loginPanel.SetActive(false); registerPanel.SetActive(true); SetLoading(false); ClearErrors(); }

    void SetLoading(bool on) { if (loadingPanel) loadingPanel.SetActive(on); }
    void ClearErrors() { if (loginError) loginError.text = ""; if (registerError) registerError.text = ""; if (statusText) statusText.text = ""; }

    // BUTTON: Register
    public async void OnRegisterPressed() {
        ClearErrors();
        var name = registerDisplayName.text.Trim();
        var email = registerEmail.text.Trim();
        var pass = registerPassword.text;
        var pass2= registerPasswordConfirm.text;

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass)) {
            registerError.text = "กรุณากรอกข้อมูลให้ครบ";
            return;
        }
        if (pass.Length < 6) { registerError.text = "รหัสผ่านอย่างน้อย 6 ตัวอักษร"; return; }
        if (pass != pass2) { registerError.text = "ยืนยันรหัสผ่านไม่ตรงกัน"; return; }

        try {
            SetLoading(true);
            var user = await AuthService.RegisterEmail(email, pass, name);

            // สร้างโปรไฟล์พื้นฐาน & Progress เริ่มต้น
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var profile = new PlayerProfile {
                uid = user.UserId, displayName = name, email = email,
                createdAtUnix = now, lastLoginAtUnix = now
            };
            await FirestoreService.CreateOrMergeProfile(profile);

            var initProgress = new PlayerProgress {
                playerId = user.UserId, characterClass = "balanced",
                level = 1, hp = 20, armor = 10, energy = 3,
                coins = 0, lastStage = 1, highScore = 0
            };
            await FirestoreService.SaveProgress(user.UserId, initProgress);

            statusText.text = "สมัครสำเร็จ ✓";
            // TODO: โหลดซีนเกม หรือซ่อนหน้าจอ login
        } catch (Exception ex) {
            registerError.text = ex.Message;
        } finally {
            SetLoading(false);
        }
    }

    // BUTTON: Login
    public async void OnLoginPressed() {
        ClearErrors();
        var email = loginEmail.text.Trim();
        var pass  = loginPassword.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass)) {
            loginError.text = "กรุณากรอกอีเมลและรหัสผ่าน";
            return;
        }

        try {
            SetLoading(true);
            var user = await AuthService.LoginEmail(email, pass);

            // อัปเดต lastLogin
            var p = await FirestoreService.GetProfile(user.UserId) ?? new PlayerProfile { uid = user.UserId, email = email };
            p.lastLoginAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (string.IsNullOrEmpty(p.displayName)) p.displayName = user.DisplayName ?? "Player";
            await FirestoreService.CreateOrMergeProfile(p);

            // โหลด Progress
            var prog = await FirestoreService.LoadProgress(user.UserId) ?? new PlayerProgress { playerId = user.UserId, level=1, hp=20, armor=10, energy=3, lastStage=1 };
            statusText.text = $"ยินดีต้อนรับ {p.displayName} ✓";

            // TODO: ส่ง prog เข้าสู่ GameManager แล้วโหลดซีนหลัก
        } catch (Exception ex) {
            loginError.text = ex.Message;
        } finally {
            SetLoading(false);
        }
    }

    // BUTTON: Forgot password
    public async void OnForgotPassword() {
        ClearErrors();
        var email = loginEmail.text.Trim();
        if (string.IsNullOrEmpty(email)) { loginError.text = "พิมพ์อีเมลเพื่อรับลิงก์รีเซ็ต"; return; }
        try {
            SetLoading(true);
            await AuthService.SendPasswordReset(email);
            statusText.text = "ส่งลิงก์รีเซ็ตรหัสผ่านไปที่อีเมลแล้ว";
        } catch (Exception ex) {
            loginError.text = ex.Message;
        } finally {
            SetLoading(false);
        }
    }
}
