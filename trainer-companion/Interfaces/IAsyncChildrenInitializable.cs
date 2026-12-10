namespace trainer_companion.Interfaces
{
    /// <summary>
    /// Interface that top level level viewmodels, such as workspaces, should implement if they have children that require initial database lookups.
    /// </summary>
    /// <remarks>
    /// The <see cref="Navigator"/> calls <see cref="InitializeChildrenAsync"/> when navigating to a viewmodel that implements this interface.
    /// </remarks>
    internal interface IAsyncChildrenInitializable
    {
        public Task InitializeChildrenAsync();
    }
}
