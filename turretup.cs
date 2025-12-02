using BepInEx;
using RoR2;
using UnityEngine;

namespace FlyingTurrets
{
    [BepInPlugin("com.yourname.flyingturrets", "Flying Turret Upgrades", "1.0.0")]
    public class FlyingTurretsPlugin : BaseUnityPlugin
    {
        private static CharacterMaster Turret1;
        private static CharacterMaster Drone;

        public void Awake()
        {
            Logger.LogInfo("[FlyingTurrets] Loaded.");

            // Cache master prefabs once catalog is initialized
            On.RoR2.MasterCatalog.Init += MasterCatalog_Init;

            // === IMPORTANT ===
            // Replace DroneCombinerController and TryCombine with the actual types you find.
            On.YourDLCNamespace.DroneCombinerController.TryCombine += DroneCombinerController_TryCombine;
        }

        private void MasterCatalog_Init(On.RoR2.MasterCatalog.orig_Init orig)
        {
            orig();

            // Confirm these strings at runtime by printing all master names or by dnSpy
            Turret1 = MasterCatalog.FindMasterPrefab("GunnerTurretMaster");
            Drone = MasterCatalog.FindMasterPrefab("GunnerDroneMaster"); // or your custom flying turret

            if (!Turret1)
                Logger.LogWarning("[FlyingTurrets] Could not find GunnerTurretMaster prefab!");

            if (!Drone)
                Logger.LogWarning("[FlyingTurrets] Could not find FlyingTurretMaster prefab!");
        }

        // Signature must match the real TryCombine method you hook.
        // Example shape – adjust args to actual method signature.
        private bool DroneCombinerController_TryCombine(
            On.YourDLCNamespace.DroneCombinerController.orig_TryCombine orig,
            YourDLCNamespace.DroneCombinerController self)
        {
            // Pseudo: whatever list/array the combiner uses for drones being merged
            var inputMasters = self.currentDrones; // replace with real field/property

            if (IsBothGunnerTurrets(inputMasters))
            {
                Logger.LogInfo("[FlyingTurrets] Converting Gunner Turrets into flying turret!");

                // Destroy vanilla drones being combined
                foreach (var master in inputMasters)
                {
                    if (master && master.bodyInstanceObject)
                    {
                        // Make sure we destroy them properly
                        master.TrueKill(); // or master.DestroyBody(); depending on what’s appropriate
                    }
                }

                // Spawn the flying turret at the combiner's position
                if (Drone)
                {
                    Vector3 spawnPos = self.transform.position;
                    Quaternion spawnRot = Quaternion.identity;

                    var newMaster = Object.Instantiate(Drone);
                    newMaster.gameObject.SetActive(true);
                    newMaster.SpawnBody(spawnPos, spawnRot);
                }
                else
                {
                    Logger.LogWarning("[FlyingTurrets] Drone not set, cannot spawn flying turret.");
                }

                // Return true to indicate the combine succeeded (so the station consumes the inputs)
                return true;
            }

            // Default behavior for non-Gunner Turret combines
            return orig(self);
        }

        private bool IsBothGunnerTurrets(CharacterMaster[] masters)
        {
            if (masters == null || masters.Length < 2) return false;
            if (!Turret1) return false;

            var prefab = Turret1.gameObject;

            // Adjust equality check if needed (compare masterIndex or bodyPrefab instead)
            return masters[0] && masters[1] &&
                   masters[0].gameObject.name == prefab.name &&
                   masters[1].gameObject.name == prefab.name;
        }
    }
}
