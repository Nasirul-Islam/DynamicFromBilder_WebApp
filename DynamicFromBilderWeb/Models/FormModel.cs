namespace DynamicFromBilderWeb.Models
{
    public class FormModel
    {
        public int FormId { get; set; }
        public string Title { get; set; }
        public string FieldsJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class FieldModel
    {
        public string Type { get; set; }      
        public string Label { get; set; }
        public string IsRequired { get; set; }
        public string Options { get; set; }   
    }

    public class FieldVM: FieldModel 
    {
        public string Title { get; set; }
        public List<FieldModel> fields = new List<FieldModel>();
    }

}
