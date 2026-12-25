namespace StrikeZone.Economy {
public sealed class RoundWallet {
public int Balance {get;private set;}=800;
public bool Buy(int price){if(price<0||price>Balance)return false;Balance-=price;return true;}
public void Award(int amount){Balance=(int)System.Math.Min(16000L,(long)Balance+System.Math.Max(0,amount));}
public void RoundReward(bool won,bool attacker,bool planted,bool survived){if(won)Award(3250);else if(!(attacker&&!planted&&survived))Award(1400);if(attacker&&planted)Award(800);}
}
}