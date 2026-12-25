using System.Collections;
using System.Threading.Tasks;

namespace Framework.Core.Sound
{
    public interface ISoundControl
    {
        // === 流程控制函数 ===
        void Play(int id, float fadeTime);
        void Stop(int id, float fadeTime);
        void Resume(int id, float fadeTime);
        void Pause(int id, float fadeTime);
        
        // === 属性控制函数 ===
        void SetVolume(int id, float volume);
        void SetMute(int id, bool mute);
        void SetPitch(int id, float pitch);
        
        // === 异步等待函数 ===
        IEnumerator WaitForLifeCoro(int id);
        ValueTask WaitForLifeAsync(int id);

        IEnumerator WaitForFadeCoro(int id);
        ValueTask WaitForFadeAsync(int id);
    }
}