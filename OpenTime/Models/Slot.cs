#region Using Directives
using System;
#endregion

namespace OpenTime.Models
{
    public class Slot
    {
        /// <summary>
        /// The start time of the slot
        /// </summary>
        public DateTime Start { get; set; }

        /// <summary>
        /// The end time of the slot
        /// </summary>
        public DateTime End { get; set; }
    }
}