using System;
using System.Collections.Generic;

namespace Framework.Core.Assets
{
    internal sealed class AssetQueryLogic : IAssetQueryLogic
    {
        private const string Tag = "Asset Query Logic";

        // === 基础参数 ===
        private AssetModel Model { get; }

        // === 构造函数 ===
        public AssetQueryLogic(AssetModel model)
        {
            Model = model;
        }
        
        // === 序号查询 ===
        public bool AssetHas(string channelName, int serialID)
        {
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }
            return channelRecord.Members.Contains(serialID);
        }

        public AssetRecord AssetGet(string channelName, int serialID)
        {
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }

            if (!channelRecord.Members.Contains(serialID))
            {
                throw new InvalidOperationException($"[{Tag}]: The asset handle { serialID } does not exist.");
            }

            var records = Model.Records;
            return records[serialID];
        }

        public bool AssetTryGet(string channelName, int serialID, out AssetRecord asset)
        {
            // 预先赋值
            asset = null;
            
            // 管道检测
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }

            // 核心逻辑
            if (!channelRecord.Members.Contains(serialID)) return false;
            var records = Model.Records;
            asset = records[serialID];
            return true;
        }
        
        // === 地址查询 ===
        public bool AssetsHas(string channelName, string location)
        {
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }
            
            var records = Model.Records;
            var members = channelRecord.Members;
            foreach (var member in members)
            {
                var record = records[member];
                if(record.Location != location) continue;
                return true;
            }
            return false;
        }
        
        public void AssetsGetNoAlloc(string channelName, string location, IList<AssetRecord> assets)
        {
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }
            
            var records = Model.Records;
            var members = channelRecord.Members;
            
            assets.Clear();
            foreach (var member in members)
            {
                var record = records[member];
                if(record.Location != location) continue;
                assets.Add(record);
            }
        }
    }
}