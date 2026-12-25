namespace Framework.Core.Sound
{
    public interface IGroupRegistry
    {
        SoundGroupRecord GroupAdd(string groupKey, int priority);
        void GroupRemove(string groupName);
    }
}