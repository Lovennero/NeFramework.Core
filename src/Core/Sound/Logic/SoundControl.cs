using System;
using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    internal sealed class SoundControl : ISoundControl
    {
        private const string Tag = "Sound ControlLogic";

        // === 缓存参数 ===
        private SoundModel Model { get; }

        // === 构造函数 ===
        public SoundControl(SoundModel model)
        {
            Model = model;
        }

        // === 流程控制 ===
        public void Play(int id ,float fadeTime)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            soundRecord.SoundObject.Sound.SoundPlay(fadeTime);
        }
        
        public void Stop(int id ,float fadeTime)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            
            soundRecord.SoundObject.Sound.SoundStop(fadeTime);
        }
        
        public void Resume(int id ,float fadeTime)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            soundRecord.SoundObject.Sound.SoundResume(fadeTime);
        }
        
        public void Pause(int id ,float fadeTime)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            soundRecord.SoundObject.Sound.SoundPause(fadeTime);
        }

        // === 属性控制 ===
        public void SetVolume(int id, float volume)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord) || !soundRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound {id} does not exist.");
            }
            
            // 音效组存在检测
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(soundRecord.ID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {soundRecord.GroupKey} does not exist.");
            }
            
            // 组合计算参数
            var finalVolume = groupRecord.Volume * soundRecord.Volume;
            
            // 赋值音效参数
            soundRecord.Volume = volume;
            soundRecord.SoundObject.Sound.Volume = finalVolume;
        }
        
        public void SetMute(int id, bool mute)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            
            // 音效组存在检测
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(soundRecord.ID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {soundRecord.GroupKey} does not exist.");
            }
            
            // 组合计算参数
            var finalMute = mute || groupRecord.Mute;
            
            // 赋值音效参数
            soundRecord.Mute = mute;
            soundRecord.SoundObject.Sound.Mute = finalMute;
        }
        
        public void SetPitch(int id, float pitch)
        {
            // 查询音效对象
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var soundRecord))
            {
                throw new InvalidOperationException($"[{Tag}] Sound (ID:{id}) does not exist.");
            }
            
            // 音效组存在检测
            var groupRecords = Model.GroupRecords;
            if (!groupRecords.TryGetValue(soundRecord.ID, out var groupRecord) || !groupRecord.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]:Group {soundRecord.GroupKey} does not exist.");
            }
            
            // 组合计算参数
            var finalPitch = groupRecord.Pitch * soundRecord.Pitch;
            
            soundRecord.Pitch = pitch;
            soundRecord.SoundObject.Sound.Pitch = finalPitch;
        }

        // === 异步等待 ===
        public IEnumerator WaitForLifeCoro(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound record {id} does not exist.");
            }

            yield return record.SoundObject.Sound.WaitForLifeCoro();
        }
        
        public async ValueTask WaitForLifeAsync(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound record {id} does not exist.");
            }
            await record.SoundObject.Sound.WaitForLifeAsync();
        }
        
        public IEnumerator WaitForFadeCoro(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound record {id} does not exist.");
            }
            yield return  record.SoundObject.Sound.WaitForFadeCoro();
        }
        
        public async ValueTask WaitForFadeAsync(int id)
        {
            var records = Model.SoundRecords;
            if (!records.TryGetValue(id, out var record) || !record.Valid)
            {
                throw new InvalidOperationException($"[{Tag}]: The sound record {id} does not exist.");
            }
            await record.SoundObject.Sound.WaitForFadeAsync();
        }
    }
}