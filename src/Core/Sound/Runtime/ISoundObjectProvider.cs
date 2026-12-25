using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    public interface ISoundObjectProvider
    {
        ValueTask<ISoundObject> SoundAcquire(string soundName, ISoundObjectSource objectSource);
        void Recycle(ISoundObject soundObject);
    }
}