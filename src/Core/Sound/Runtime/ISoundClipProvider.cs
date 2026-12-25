using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    public interface ISoundClipProvider
    {
        // === 控制函数 ===
        ValueTask<ISoundClip> SoundClipAcquire(ISoundClipSource source);
        public void SoundClipRecycle(ISoundClip soundClip);
    }
}