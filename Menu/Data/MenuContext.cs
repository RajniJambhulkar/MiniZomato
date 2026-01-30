using Microsoft.EntityFrameworkCore;
using Menu.Models;

namespace Menu.Data
{
    public class MenuContext : DbContext
    {
        public MenuContext(DbContextOptions<MenuContext> options) : base(options) { } //Constructor
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<DishIngredient> DishIngredients { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DishIngredient>()
                .HasKey(di => new
                {
                    di.DishId,
                    di.IngredientId   //these are composite keys
                });

            modelBuilder.Entity<DishIngredient>()     // Relationship: Dish → DishIngredients (One-to-Many)
                .HasOne(d => d.Dish)                  
                .WithMany(di => di.DishIngredients)   //one dish can have multiple Dish Ingredients
                .HasForeignKey(d => d.DishId);        //but each DishIngredient belongs to one Dish.

            modelBuilder.Entity<DishIngredient>()     //Relationship: Ingredient → DishIngredients
                .HasOne(i => i.Ingredient)            //One Ingredient can be used in many dishes,
                .WithMany(di => di.DishIngredients)   //but each DishIngredient refers to one Ingredient
                .HasForeignKey(i => i.IngredientId);

            //Data Seeding: Dishes
            modelBuilder.Entity<Dish>().HasData(      //HasData is used to seed initial data during migrations.
                new Dish { Id = 1, Name = "Margherita", Price = 7.50, ImageUrl = "https://ooni.com/cdn/shop/articles/20220211142347-margherita-9920_ba86be55-674e-4f35-8094-2067ab41a671.jpg?crop=center&height=800&v=1737104576&width=800" }
                );
            //Data Seeding: Ingredient
            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, Name = "Tomato Sauce" },
                new Ingredient { Id = 2, Name = "Mozzarella"}
                );
            //Data Seeding: DishIngredient
            modelBuilder.Entity<DishIngredient>().HasData(
                new DishIngredient { DishId = 1, IngredientId = 1, Quantity = "200 gms" },
                new DishIngredient { DishId = 1, IngredientId = 2, Quantity = "100 gms" }
                );

            base.OnModelCreating(modelBuilder);
        }

        
    }
}
