namespace Travel_booking_site_Shared.BaseEntities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string? Name { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }
        public DateTime? DeletedOn { get; set; }

        public string CreatedBy { get;  set; }
        public string? UpdatedBy { get;  set; }
        public string? DeletedBy { get;  set; }
    }
}
