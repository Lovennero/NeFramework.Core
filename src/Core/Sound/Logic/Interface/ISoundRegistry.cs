using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    public interface ISoundRegistry
    {
        ValueTask<SoundRecord> SoundAcquire(int groupID, string soundName, ISoundClipSource clipSource, ISoundObjectSource objectSource, int priority = 0);
        void Recycle(int groupID, int soundID);
    }
}