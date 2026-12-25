namespace Framework.Core.Sound
{
    public interface IGroupQuery
    {
        // === 查询函数 ===
        bool GroupHas(string groupKey);
        SoundGroupRecord GroupGet(string groupKey);
        bool GroupTryGet(string groupKey, out SoundGroupRecord groupRecord);

        float GroupVolumeGet(string groupKey);
        bool GroupMuteGet(string groupKey);
        float GroupPitchGet(string groupKey);
    }
}