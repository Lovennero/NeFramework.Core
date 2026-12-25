using System;

namespace Framework.Core.Sound
{
    internal sealed class WorldTicker : IWorldTicker
    {
        private const string Tag = "Sound Tick Logic";

        // === 缓存参数 ===
        private SoundModel Model { get; }
        private SoundTickModel TickModel { get; }

        // === 构造函数 ===
        public WorldTicker(SoundModel model, SoundTickModel tickModel)
        {
            Model = model;
            TickModel = tickModel;
        }

        // === 遍历函数 ===
        public void Tick(float logicTime, float realTime)
        {
            Capture();
            TickSoundRegular(logicTime, realTime);
        }

        // === 内联函数 ===
        private void Capture()
        {
            var groupSort = Model.GroupSort;
            var groupCount = groupSort.Count;


            if (TickModel.Groups.Length < groupCount)
            {
                TickModel.Groups = new SoundGroupRecord[groupCount];
                TickModel.GroupSounds = new SoundRecord[groupCount][];
                TickModel.GroupSoundCounts = new int[groupCount];
            }
            
            TickModel.GroupCount = groupCount;
            groupSort.CopyTo(TickModel.Groups, 0);
            
            for (var i = 0; i < groupCount; i++)
            {
                var group = groupSort[i];
                var sounds = Model.GroupSoundSorts[group.GroupKey];
                var soundCount = sounds.Count;

                if (TickModel.GroupSounds[i] == null || TickModel.GroupSounds[i].Length < soundCount)
                    TickModel.GroupSounds[i] = new SoundRecord[Math.Max(soundCount, 4)];

                sounds.CopyTo(TickModel.GroupSounds[i], 0);
                TickModel.GroupSoundCounts[i] = soundCount;
            }
        }
        private void TickSoundRegular(float logicTime, float realTime)
        {
            var records = Model.SoundRecords;
            for (var i = 0; i < TickModel.GroupCount; i++)
            {
                var sounds = TickModel.GroupSounds[i];
                var count = TickModel.GroupSoundCounts[i];

                for (var j = 0; j < count; j++)
                {
                    var record = sounds[j];
                    
                    if (!records.ContainsKey(record.ID)) continue;
                    if (!record.Valid) continue;
                    
                    record.SoundObject.Sound.OnUpdate(logicTime, realTime);
                }
            }
        }
    }
}