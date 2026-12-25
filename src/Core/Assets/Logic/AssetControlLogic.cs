using System;
using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Assets
{
    internal sealed class AssetControlLogic : IAssetControlLogic
    {
        private const string Tag = "Asset Control Logic";
        
        // === 基础参数 ===
        private AssetModel Model { get; }

        // === 构造函数 ===
        public AssetControlLogic(AssetModel model)
        {
            Model = model;
        }
        
        // === 核心函数 ===
        public object AssetObjectGet(int serialID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(serialID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {serialID} does not exist.");
            }
            return record.Asset.Asset;
        }
        public float ProgressGet(int serialID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(serialID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {serialID} does not exist.");
            }
            return record.Asset.Progress;
        }
        public bool IsDoneGet(int serialID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(serialID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {serialID} does not exist.");
            }
            return record.Asset.IsDone;
        }

        // === 异步函数 ===
        public ValueTask WaitForLifeAsync(int assetID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(assetID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {assetID} does not exist.");
            }

            var asset = record.Asset;
            return asset.WaitForLifeAsync();
        }
        public IEnumerator WaitForLifeCoro(int assetID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(assetID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {assetID} does not exist.");
            }

            var asset = record.Asset;
            return asset.WaitForLifeCoro();
        }
        
        // === 框架后门 ===
        public IAsset RawAssetGet(int serialID)
        {
            var records = Model.Records;
            if (!records.TryGetValue(serialID, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The asset {serialID} does not exist.");
            }

            return record.Asset;
        }
    }
}