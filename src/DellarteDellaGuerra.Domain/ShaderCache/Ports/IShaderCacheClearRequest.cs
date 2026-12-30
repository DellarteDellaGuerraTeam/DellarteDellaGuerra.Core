namespace DellarteDellaGuerra.Domain.ShaderCache.Ports
{
    public interface IShaderCacheClearRequest
    {
        /// <summary>True when the shader caches are to be cleared at this start.</summary>
        bool IsRequested();

        /// <summary>Withdraws the request, so later starts keep the caches.</summary>
        void MarkDone();
    }
}
