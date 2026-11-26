using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

//[assembly: ModInfo("DonutsSaltysCrawlFix", "donutssaltyscrawlfix",
//                    Authors = new string[] { "BittenDonut" },
//                    Description = "Allows crawling from crouching and fixes stand up detection for non standard character sizes",
//                    Version = "1.0.0")]


namespace DonutsCrawlFix
{
    public class DonutsCrawlFixModSystem : ModSystem
    {
        //private ICoreClientAPI? capi;
        private Harmony? harmony;

        public override void StartClientSide(ICoreClientAPI api)
        {
            Mod.Logger.Notification("Hello from template mod client side: " + Lang.Get("DonutsCrawlFix:hello"));
            //capi = api;
            harmony = new Harmony(base.Mod.Info.ModID);
            harmony.PatchAll();
        }

        public override void Dispose()
        {
            harmony?.UnpatchAll(base.Mod.Info.ModID);
            base.Dispose();
        }

        [HarmonyPatch("CrawlAndDive.EnvironmentGuard", "IsBlockedByActivity")]
        static class Patch
        {
            static bool Prefix(ref bool __result, ICoreClientAPI _unused, Entity entity, out string errorKey, out string errorText)
            {
                errorKey = "";
                errorText = "";
                if (entity is EntityAgent entityAgent)
                {
                    EnumEntityActivity currentControls = entityAgent.CurrentControls;
                    if (currentControls.HasFlag(EnumEntityActivity.Fly))
                    {
                        errorKey = "cad_crawl_flying";
                        errorText = "You can't crawl while flying.";
                        __result = true;
                        return false;
                    }
                    if (currentControls.HasFlag(EnumEntityActivity.Glide))
                    {
                        errorKey = "cad_crawl_gliding";
                        errorText = "You can't crawl while gliding.";
                        __result = true;
                        return false;
                    }
                    if (currentControls.HasFlag(EnumEntityActivity.Swim))
                    {
                        errorKey = "cad_crawl_swimming";
                        errorText = "You can't crawl while swimming.";
                        __result = true;
                        return false;
                    }
                    if (entity.FeetInLiquid)
                    {
                        errorKey = "cad_crawl_liquid";
                        errorText = "You can't crawl while in water.";
                        __result = true;
                        return false;
                    }
                    if (currentControls.HasFlag(EnumEntityActivity.FloorSitting))
                    {
                        errorKey = "cad_crawl_floorsit";
                        errorText = "You can't crawl while sitting.";
                        __result = true;
                        return false;
                    }
                    if (currentControls.HasFlag(EnumEntityActivity.Mounted))
                    {
                        errorKey = "cad_crawl_mounted";
                        errorText = "You can't crawl while mounted.";
                        __result = true;
                        return false;
                    }
                    if (currentControls.HasFlag(EnumEntityActivity.SneakMode))
                    {

                        EntityPlayer? entityPlayer = entity as EntityPlayer;
                        entityPlayer?.Controls.Sneak = false;
                        __result = false;
                        return false;
                    }

                    __result = false;
                    return false;

                }
                else
                {
                    __result = false;
                    return false;
                }

            }
        }

        [HarmonyPatch("CrawlAndDive.EnvironmentGuard", "CanStandUp")]
        static class Patch2
        {
            static bool Prefix(ref bool __result, ICoreClientAPI capi, Entity entity, EntityProperties baseProps, float targetHeightBlocks = 0f)
            {
                SyncedTreeAttribute attributes = entity.Attributes;
                float baseHeight = attributes.GetFloat("crawlanddive:baseCol", entity.Properties.CollisionBoxSize.Y * 2f) * 0.8f; //player crouch height is 0.800000011920929 (double) in the vintage story api dll but that felt a bit too specific
                float width = entity.Properties.CollisionBoxSize.X;
                //capi.TriggerIngameError(null, "cad_crawl_noheadroom", "entity.Attributes baseCol: " + (attributes.GetFloat("crawlanddive:baseCol", 0)*0.8f).ToString()+ "Properties.CollisionBoxSize.Y:" + (entity.Properties.CollisionBoxSize.Y * 1.6f).ToString());
                Cuboidf collBox = new Cuboidf(-width / 2f, 0f, -width / 2f, width / 2f, baseHeight, width / 2f);
                __result = !entity.World.CollisionTester.IsColliding(entity.World.BlockAccessor, collBox, entity.Pos.XYZ, false);
                return false;
            }
        }
    }
}