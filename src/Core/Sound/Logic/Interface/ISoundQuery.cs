using System.Collections.Generic;

namespace Framework.Core.Sound
{
    public interface ISoundQuery
    {
        // === 查询函数 ===
        bool SoundHas(int id); 
        SoundRecord SoundGet(int id);
        bool SoundTryGet(int id, out SoundRecord record);
        List<SoundRecord> RecordsGet(int groupID);

        float GetVolume(int id);
        bool GetMute(int id);
        float GetPitch(int id);
        
        bool Validity(int id);
        ISoundObject RawSoundGet(int id);
    }
}