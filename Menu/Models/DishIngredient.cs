namespace Menu.Models
{
    public class DishIngredient      //Junction Table
    {
        public int DishId { get; set; }
        public Dish Dish {  get; set; }
        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; }
        public string Quantity { get; set; }

    }
}
