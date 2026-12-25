using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    public interface ISound
    {
        // === 适配参数 ===
        bool Mute { set; }
        float Volume { set; }
        float Pitch { set; }

        // === 周期函数 ===
        void OnAcquire(ISoundClip soundClip, bool mute, float volume, float pitch);
        void OnUpdate(float logicTime,float realTime);
        void OnRecycle();
        
        // === 流程函数 ===
        void SoundPlay(float fadeTime = 0F);
        void SoundStop(float fadeTime = 0F);
        void SoundResume(float fadeTime = 0F);
        void SoundPause(float fadeTime = 0F);
        
        // === 异步函数 ===
        IEnumerator WaitForLifeCoro();
        ValueTask WaitForLifeAsync();

        IEnumerator WaitForFadeCoro(); 
        ValueTask WaitForFadeAsync();
    }
}