using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Common.Domain.Utility
{
    public class IdGenerator
    {
        /// <summary>
        /// The id.
        /// </summary>
        private int id = 1;

        /// <summary>
        /// The get next id.
        /// </summary>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int GetNextId()
        {
            // Increments a specified variable and stores the result, as an atomic operation.
            // Returns the incremented value.
            return Interlocked.Increment(ref id);
        }

        /// <summary>
        /// The set id.
        /// </summary>
        /// <param name="newId">
        /// The new Id.
        /// </param>
        public void SetId(int newId)
        {
            // Sets a 32-bit signed integer to a specified value and returns the original value, as an atomic operation.
            Interlocked.Exchange(ref id, newId);
        }
    }
}
