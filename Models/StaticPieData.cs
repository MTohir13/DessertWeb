namespace DessertWeb.Models
{
    public static class StaticPieData
    {
        private static readonly List<Pie> _pies = new()
        {
            new Pie
            {
                PieId = 1,
                Name = "Apple Pie",
                Price = 12.95M,
                ShortDescription = "Classic homemade apple pie",
                LongDescription = "A delicious apple pie made with fresh apples and a crispy pastry crust.",
                ImageUrl = "https://images.unsplash.com/photo-1621743478914-cc8a86d7e7b5",
                ImageThumbnailUrl = "https://images.unsplash.com/photo-1621743478914-cc8a86d7e7b5",
                InStock = true,
                IsPieOfTheWeek = true,
                AllergyInformation = "Contains wheat and dairy"
            },

            new Pie
            {
                PieId = 2,
                Name = "Chocolate Pie",
                Price = 15.95M,
                ShortDescription = "Rich chocolate cream pie",
                LongDescription = "A smooth and creamy chocolate pie for chocolate lovers.",
                ImageUrl = "https://shop.wyseguide.com/cdn/shop/files/2025_Holiday_Magazine_004.jpg?v=1759538642&width=1946",
                ImageThumbnailUrl = "https://shop.wyseguide.com/cdn/shop/files/2025_Holiday_Magazine_004.jpg?v=1759538642&width=1946",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains dairy"
            },

            new Pie
            {
                PieId = 3,
                Name = "Strawberry Pie",
                Price = 14.95M,
                ShortDescription = "Fresh strawberry pie",
                LongDescription = "A sweet strawberry pie made with fresh strawberries.",
                ImageUrl = "https://static.wixstatic.com/media/1f6bb6_35f448ff19de49a79656a1fb5a44dc48~mv2.jpg/v1/fill/w_640%2Ch_432%2Cal_c%2Cq_80%2Cusm_2.00_1.00_0.00%2Cenc_avif%2Cquality_auto/1f6bb6_35f448ff19de49a79656a1fb5a44dc48~mv2.jpg",
                ImageThumbnailUrl = "https://static.wixstatic.com/media/1f6bb6_35f448ff19de49a79656a1fb5a44dc48~mv2.jpg/v1/fill/w_640%2Ch_432%2Cal_c%2Cq_80%2Cusm_2.00_1.00_0.00%2Cenc_avif%2Cquality_auto/1f6bb6_35f448ff19de49a79656a1fb5a44dc48~mv2.jpg",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "None"
            },

            new Pie
            {
                PieId = 4,
                Name = "Blueberry Pie",
                Price = 13.95M,
                ShortDescription = "Sweet blueberry pie",
                LongDescription = "A homemade pie filled with fresh blueberries.",
                ImageUrl = "https://bakerbynature.com/wp-content/uploads/2022/06/blueberry-pie-45.jpg",
                ImageThumbnailUrl = "https://bakerbynature.com/wp-content/uploads/2022/06/blueberry-pie-45.jpg",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains wheat"
            },

            new Pie
            {
                PieId = 5,
                Name = "Lemon Pie",
                Price = 11.95M,
                ShortDescription = "Fresh and creamy lemon pie",
                LongDescription = "A refreshing lemon pie with a sweet and creamy filling.",
                ImageUrl = "https://tzgmgztvdcwfbqivozai.supabase.co/storage/v1/object/public/blog-images/3e0065b2-2129-4cc5-a798-1073281ffef4/e8813e5d-a82e-49c5-aad2-aa309389cd8a.jpg",
                ImageThumbnailUrl = "https://tzgmgztvdcwfbqivozai.supabase.co/storage/v1/object/public/blog-images/3e0065b2-2129-4cc5-a798-1073281ffef4/e8813e5d-a82e-49c5-aad2-aa309389cd8a.jpg",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains eggs and dairy"
            },

            new Pie
            {
                PieId = 6,
                Name = "Banana Cream Pie",
                Price = 16.95M,
                ShortDescription = "Creamy banana pie",
                LongDescription = "A delicious banana pie topped with smooth cream.",
                ImageUrl = "https://commons.wikimedia.org/wiki/Special:Redirect/file/Banana_cream_pie.jpg",
                ImageThumbnailUrl = "https://commons.wikimedia.org/wiki/Special:Redirect/file/Banana_cream_pie.jpg",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains dairy"
            },

            new Pie
            {
                PieId = 7,
                Name = "Pumpkin Pie",
                Price = 13.50M,
                ShortDescription = "Classic pumpkin pie",
                LongDescription = "A traditional pumpkin pie with a warm and delicious flavour.",
                ImageUrl = "https://plus.unsplash.com/premium_photo-1663840344827-ee2d5d5cafb6?q=80&w=774&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
                ImageThumbnailUrl = "https://plus.unsplash.com/premium_photo-1663840344827-ee2d5d5cafb6?q=80&w=774&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains wheat"
            },

            new Pie
            {
                PieId = 8,
                Name = "Cheese Pie",
                Price = 18.95M,
                ShortDescription = "Creamy cheese pie",
                LongDescription = "A rich and creamy cheese pie with a crispy base.",
                ImageUrl = "https://images.unsplash.com/photo-1591985666643-1ecc67616216?q=80&w=774&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
                ImageThumbnailUrl = "https://images.unsplash.com/photo-1591985666643-1ecc67616216?q=80&w=774&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
                InStock = true,
                IsPieOfTheWeek = true,
                AllergyInformation = "Contains dairy"
            },

            new Pie
            {
                PieId = 9,
                Name = "Coconut Pie",
                Price = 14.50M,
                ShortDescription = "Sweet coconut pie",
                LongDescription = "A soft and sweet coconut pie with a delicious creamy filling.",
                ImageUrl = "https://www.oliveandmango.com/images/uploads/2019_04_03_classic_coconut_cream_pie_10.jpg",
                ImageThumbnailUrl = "https://www.oliveandmango.com/images/uploads/2019_04_03_classic_coconut_cream_pie_10.jpg",
                InStock = true,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains dairy"
            },

            new Pie
            {
                PieId = 10,
                Name = "Peach Pie",
                Price = 15.50M,
                ShortDescription = "Fresh peach pie",
                LongDescription = "A homemade peach pie filled with sweet and juicy peaches.",
                ImageUrl = "https://pintsizedtreasures.com/wp-content/uploads/2023/09/peach-pie-lattice-crust-scaled.jpg",
                ImageThumbnailUrl = "https://pintsizedtreasures.com/wp-content/uploads/2023/09/peach-pie-lattice-crust-scaled.jpg",
                InStock = false,
                IsPieOfTheWeek = false,
                AllergyInformation = "Contains wheat"
            }
        };

        public static IEnumerable<Pie> GetAllPies()
        {
            return _pies.OrderBy(p => p.PieId);
        }

        public static Pie? GetPieById(int id)
        {
            return _pies.FirstOrDefault(p => p.PieId == id);
        }
    }
}