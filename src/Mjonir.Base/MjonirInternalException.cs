using System;

namespace Mjonir
{
    /// <summary>
    /// Exception signifying an internal logic error in Mjonir.
    /// </summary>
    public class MjonirInternalException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MjonirInternalException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public MjonirInternalException(string message)
            : base(message)
        {
        }
    }
}
