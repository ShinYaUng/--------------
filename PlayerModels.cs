using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProfile {
    public string uid;
    public string displayName;
    public string email;
    public long createdAtUnix;
    public long lastLoginAtUnix;
    public string saveVersion = "1.0.0";
}

[Serializable]
public class CardEntry { public string cardId; public int level; }

[Serializable]
public class PlayerProgress {
    public string playerId;           // = uid
    public string characterClass;     // balanced / energy / defense
    public int level, exp, hp, armor, energy, coins;
    public int lastStage;             // 1..15
    public int highScore;             // โหมดแข่งขัน
    public List<string> deck14 = new();
    public List<CardEntry> ownedCards = new();
    public List<String> ownedItems = new();
    public string saveVersion = "1.0.0";
    public long savedAtUnix;
}
