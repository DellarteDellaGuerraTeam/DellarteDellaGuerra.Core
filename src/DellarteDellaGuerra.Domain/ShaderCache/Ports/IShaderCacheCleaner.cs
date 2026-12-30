namespace DellarteDellaGuerra.Domain.ShaderCache.Ports
{
    public interface IShaderCacheCleaner
    {
        /// <summary>
        /// Deletes the engine's runtime shader caches that can hold DADG shaders, so the engine builds them anew.
        /// Returns false when a cache could not be deleted.
        /// </summary>
        bool ClearModShaderCaches();
    }
}
