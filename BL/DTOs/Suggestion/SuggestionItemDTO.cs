namespace BL.DTOs.Suggestion
{
    public class SuggestionItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

        public SuggestionItemDTO(int id, string name, string type)
        {
            Id = id;
            Name = name;
            Type = type;
        }
    }
}
