using System;

namespace Framework.Core.Assets
{
    internal sealed class AssetChannelControlLogic : IAssetChannelControlLogic
    {
        private const string Tag = "Assets Channel Control Logic";
        
        // === 基本参数 ===
        private AssetModel Model { get; }
        
        // === 构造函数 ===
        public AssetChannelControlLogic(AssetModel model)
        {
            Model = model;
        }
        
        // === 控制逻辑 ===
        public AssetRecord AssetLoad(string channelKey, string location, Type assetType)
        {
            // 存在检测
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelKey, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelKey} does not exist.");
            }

            // 执行加载
            var asset = channelRecord.Channel.AssetLoad(location, assetType);

            // 创建记录
            var serialID = Model.SerialID++;
            var record = new AssetRecord(serialID, location, channelKey, asset);
            
            // 添加记录
            var records = Model.Records;
            records.Add(serialID, record);
            channelRecord.Members.Add(serialID);
            
            // 启动记录
            record.Valid = true;
            
            // 返回记录
            return record;
        }
        
        public void AssetRelease(string channelName, int serialID)
        {
            // 存在检测
            var channelRecords = Model.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} does not exist.");
            }
            
            // 拿到记录
            var records = Model.Records;
            if (!records.TryGetValue(serialID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset does not exist, can not release anymore.");
            }
            
            // 失效数据
            record.Valid = false;
            
            // 移除记录
            records.Remove(serialID);
            channelRecord.Members.Remove(serialID);
            
            // 执行释放
            channelRecord.Channel.AssetRelease(record.Asset);
        }
    }
}