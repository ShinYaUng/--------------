using System;
using System.Threading.Tasks;
using Firebase.Firestore;
using UnityEngine;

public static class FirestoreService {
    static FirebaseFirestore DB => FirebaseInit.DB;

    // PATH
    static DocumentReference ProfileDoc(string uid) =>
        DB.Collection("players").Document(uid);

    static DocumentReference SaveDoc(string uid, string slot="slot1") =>
        DB.Collection("players").Document(uid).Collection("saves").Document(slot);

    // PROFILE
    public static async Task CreateOrMergeProfile(PlayerProfile p) {
        await ProfileDoc(p.uid).SetAsync(p, SetOptions.MergeAll);
    }

    public static async Task<PlayerProfile> GetProfile(string uid) {
        var snap = await ProfileDoc(uid).GetSnapshotAsync();
        return snap.Exists ? snap.ConvertTo<PlayerProfile>() : null;
    }

    // PROGRESS
    public static async Task SaveProgress(string uid, PlayerProgress prog, string slot="slot1") {
        prog.playerId   = uid;
        prog.savedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await SaveDoc(uid, slot).SetAsync(prog, SetOptions.MergeAll);
    }

    public static async Task<PlayerProgress> LoadProgress(string uid, string slot="slot1") {
        var snap = await SaveDoc(uid, slot).GetSnapshotAsync();
        return snap.Exists ? snap.ConvertTo<PlayerProgress>() : null;
    }
}
