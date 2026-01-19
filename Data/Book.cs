using System.ComponentModel.DataAnnotations.Schema;

namespace DBcontextpractice.Data
{
    public class Book
    {
        public int Id { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int NoOfPages { get; set; }
        public int LanguageId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }
    }
}
