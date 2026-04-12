using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace FrozenSpawnFix
{
    public class FrozenSpawnFixModSystem : ModSystem
    {
        private ICoreServerAPI? serverAPI;
        public override void StartServerSide(ICoreServerAPI api)
        {
            serverAPI = api;
            api.Event.PlayerJoin += PlayerJoined;
        }

        private void PlayerJoined(IServerPlayer byPlayer)
        {
            if (serverAPI == null) throw new Exception("How did this even happen? Server API is null.");
            if (byPlayer != null)
            {
                FuzzyEntityPos pos = byPlayer.GetSpawnPosition(false);
                int temporalGearUses = serverAPI.World.Config.GetAsInt("temporalGearRespawnUses");
                if (pos.UsesLeft == -1 && temporalGearUses != pos.UsesLeft)
                {
                    string message = Lang.Get("frozenspawnfix:unfrozen-pos-message");
                    message = message.Replace("{PLY_NAME}", byPlayer.PlayerName);
                    message = message.Replace("{TMPG_USES}", temporalGearUses.ToString());
                    serverAPI.SendMessage(byPlayer, GlobalConstants.GeneralChatGroup, message, EnumChatType.Notification);
                    byPlayer.ClearSpawnPosition();
                }
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            if (serverAPI == null) throw new Exception("How did this even happen? Server API is null.");
            serverAPI.Event.PlayerJoin -= PlayerJoined;
        }

    }
}
