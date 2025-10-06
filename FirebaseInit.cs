using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

public class FirebaseInit : MonoBehaviour {
    public static FirebaseAuth Auth;
    public static FirebaseUser User;
    public static FirebaseFirestore DB;

    public static bool Ready { get; private set; }

    async void Awake() {
        DontDestroyOnLoad(gameObject);
        await InitFirebase();
    }

    public static async Task InitFirebase() {
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (status != DependencyStatus.Available) {
            Debug.LogError("Firebase dependency error: " + status);
            return;
        }
        Auth = FirebaseAuth.DefaultInstance;
        DB   = FirebaseFirestore.DefaultInstance;
        DB.Settings = new FirebaseFirestoreSettings { PersistenceEnabled = true };
        User = Auth.CurrentUser;
        Ready = true;
    }
}
