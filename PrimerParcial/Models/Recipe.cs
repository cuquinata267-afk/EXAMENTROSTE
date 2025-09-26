namespace PrimerParcial.Models
{
    public class Recipe
    {
        // Clave Primaria (PK)
        public int Id { get; set; }
        public string Title { get; set; } 
        public string Description { get; set; } 
        public int PreparationTimeMinutes { get; set; }
        public int Servings { get; set; }
        public string Instructions { get; set; }
        public DateTime DateCreated { get; set; }
        public int CategoryId { get; set; }
        // Propiedad de Navegación: El lado 'uno' para la Categoría
        public Category Category { get; set; }
        // Propiedad de Navegación: El lado 'muchos' para los Ingredientes en esta Receta
        public ICollection<Ingredient> Ingredients { get; set; }
    }
}
