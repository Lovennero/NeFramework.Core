
namespace Framework.Core.Sound
{
    public interface IGroupControl
    {
        // === 控制函数 ===
        void GroupVolumeSet(string groupKey, float volume);
        void GroupMuteSet(string groupKey, bool mute);
        void GroupPitchSet(string groupKey, float pitch);
    }
}