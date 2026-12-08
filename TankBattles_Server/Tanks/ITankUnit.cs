public interface ITankUnit
{
    bool IsAlive { get; }
    TankAppearance Appearance { get; }
    void Heal(int amount);
    void AddShield(int amount);
    void UpgradeWeapon();
    void EquipWeapon(Weapon weapon);
    void Mask(TankAppearance disguise);
}