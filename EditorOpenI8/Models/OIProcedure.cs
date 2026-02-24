using System;

namespace EditorOpenI8.Models
{
    public class OIProcedure
    {
        // Procedure name as stored in the OpenInsight table
        public string Name { get; set; }

        // Table name where the procedure is stored (e.g. SYSPROG)
        public string TableName { get; set; }

        // Full source code of the procedure
        public string Code { get; set; }

        // OpenInsight account that owns this procedure
        public string Account { get; set; }

        // Timestamp of the last modification
        public DateTime LastModified { get; set; }

        // Flag to track unsaved changes
        public bool IsModified { get; set; }

        /// <summary>
        /// Initializes a new procedure with default values
        /// </summary>
        public OIProcedure()
        {
            LastModified = DateTime.Now;
            IsModified = false;
        }

        /// <summary>
        /// Returns the procedure name for display in lists and controls
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}