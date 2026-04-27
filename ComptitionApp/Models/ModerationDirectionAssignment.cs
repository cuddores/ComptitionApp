namespace ComptitionApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModerationDirectionAssignment")]
    public partial class ModerationDirectionAssignment
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int DirectionId { get; set; }

        public virtual Direction Direction { get; set; }

        public virtual User User { get; set; }
    }
}
