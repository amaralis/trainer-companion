using System;
using System.Collections.Generic;
using System.Text;

namespace trainer_companion.Interfaces
{
    /// <summary>
    /// Defines an asynchronous initialization contract.
    /// <remarks>All view models that require asynchronous initialization should implement this interface and provide the necessary logic in the InitializeAsync method.
    /// Refer to #1 in adding-new-screens.md for more information.</remarks>
    /// </summary>
    internal interface IAsyncInitializable
    {
        public Task InitializeAsync();
    }
}
