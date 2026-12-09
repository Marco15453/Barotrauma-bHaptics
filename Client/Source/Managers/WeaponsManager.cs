using Barotrauma;

namespace BarotraumabHaptics.Source.Managers
{
    public static class WeaponsManager
    {

        public enum WeaponType
        {
            Unknown = 0,
            None = 1,

            Pistol,
            Rifle,
            Shotgun,
            Heavy,
            Special,
            Disabled
        }

        public static string? GetWeaponHand(bool leftHand, bool rightHand)
        {
            switch(leftHand, rightHand)
            {
                case (true, true):
                    return "both_right";
                case (true, false):
                    return "left";
                case (false, true):
                    return "right";
                default:
                    return null;
            }
        }

        public static WeaponType GetWeaponType(Item weapon)
        {
            switch(weapon.Prefab.Identifier.Value)
            {
                // Pistols
                case "revolver":
                case "machinepistol":
                case "handcannon":
                case "alienpistol":
                    return WeaponType.Pistol;

                // Rifles
                case "smg":
                case "rifle":
                case "assaultrifle":
                case "hmg":
                case "smgunique":
                    return WeaponType.Rifle;
                
                // Shotguns
                case "shotgun":
                case "autoshotgun":
                case "shotgununique":
                    return WeaponType.Shotgun;

                // Heavy Weapons
                case "nucleargun":
                case "harpoongun":
                case "harpooncoilrifle":
                case "grenadelauncher":
                case "scrapcannon":
                    return WeaponType.Heavy;

                // Low Recoil
                case "stungun":
                case "syringegun":
                case "advancedsyringegun":
                    return WeaponType.Disabled;

                // Special
                case "arcemitter":
                    return WeaponType.Special;

                // Excluded
                case "huskcaller":
                case "bikehorn":
                case "harmonica":
                case "guitar":
                case "accordion":
                case "cymbals":
                case "clownexosuit":
                case "guardianempcannon":
                case "guardianhookcannon":
                    return WeaponType.None;

                default:
                    return WeaponType.Unknown;
            }
        }
    }
}
