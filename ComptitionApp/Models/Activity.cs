namespace ComptitionApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Activity")]
    public partial class Activity
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Activity()
        {
            UserActivityAssignment = new HashSet<UserActivityAssignment>();
        }

        public int Id { get; set; }

        public int EventId { get; set; }

        [Required]
        [StringLength(100)]
        public string ActivityName { get; set; }

        public int Day { get; set; }

        public TimeSpan StartTime { get; set; }

        public virtual Event Event { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserActivityAssignment> UserActivityAssignment { get; set; }
    }
}
