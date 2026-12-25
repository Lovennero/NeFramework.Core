using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    internal sealed class AssetChannelLifeLogic : IAssetChannelLifeLogic
    {
        private const string Tag = "Assets Group Life Logic";
        
        // === 实例参数 ===
        private AssetModel AssetModel { get; }
        
        // === 辅助方法 ===
        private Dictionary<string, IAssetChannelProvider> Providers { get; }
        
        // === 构造函数 ===
        public AssetChannelLifeLogic(AssetModel assetModel, IReadOnlyList<IAssetChannelProvider> providers)
        {
            // 赋值实例数据
            AssetModel = assetModel;
            
            // 赋值辅助方法
            Providers = new Dictionary<string, IAssetChannelProvider>();
            foreach (var provider in providers)
            {
                Providers.Add(provider.Type, provider);
            }
        }

        // === 周期方法 ===
        public async ValueTask<AssetChannelRecord> ChannelAdd(string channelName, IAssetChannelConfig channelConfig)
        {
            // 管道存在判断
            var channelRecords = AssetModel.ChannelRecords;
            if (channelRecords.TryGetValue(channelName, out var channelRecord))
            {
                throw new InvalidOperationException($"[{Tag}]: The channel {channelName} already exists.");
            }
            
            // 工厂存在判断
            if (!Providers.TryGetValue(channelConfig.Type, out var provider))
            {
                throw new InvalidOperationException($"[{Tag}]: Channel provider {channelConfig.Type} does not exist.");
            }
            
            // 添加资源数据
            channelRecord = new AssetChannelRecord(channelName, channelConfig.Type);
            channelRecords.Add(channelName, channelRecord);
            
            // 资源管道创建
            var channel = await provider.ChannelInitialize(channelName, channelConfig);
            
            // 资源管道启动
            channelRecord.Channel = channel;
            channelRecord.Valid = true;
            
            // 返回管道数据
            return channelRecord;
        }
        public async ValueTask ChannelRemove(string channelName)
        {
            // 管道存在判断
            var channelRecords = AssetModel.ChannelRecords;
            if (!channelRecords.TryGetValue(channelName, out var channelRecord ) || !channelRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: Group {channelName} does not exist.");
            }
            
            // 工厂存在判断
            if (!Providers.TryGetValue(channelRecord.Type, out var provider))
            {
                throw new InvalidOperationException($"[{Tag}]: Channel provider {channelRecord.Type} does not exist.");
            }
            
            // 失效资源数据
            channelRecord.Valid = false;
            
            // 释放通道句柄
            var records = AssetModel.Records;
            var members = channelRecord.Members;
            foreach (var id in members)
            {
                var record = records[id];
                record.Asset.AssetRelease();
                records.Remove(id);
            }
            members.Clear();
            
            // 执行管道释放
            await provider.ChannelRelease(channelRecord.Channel);
            
            // 移除资源数据
            channelRecords.Remove(channelName);
        }
    }
}