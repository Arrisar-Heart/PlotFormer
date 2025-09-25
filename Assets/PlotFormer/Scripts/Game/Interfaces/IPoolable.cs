namespace PlotFormer.Game.Interfaces
{
    public interface IPoolable
    {
        public void OnGetFromPool();
        public void OnReturnToPool();
    }
}