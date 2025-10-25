-- Sample Categories
INSERT INTO Categories (Name, ParentCategoryId, Image, CreatedAt) VALUES
('Electronics', NULL, 'https://images.unsplash.com/photo-1498049794561-7780e7231661?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Fashion', NULL, 'https://images.unsplash.com/photo-1445205170230-053b83016050?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Home & Living', NULL, 'https://images.unsplash.com/photo-1513694203232-719a280e022f?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Sports', NULL, 'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Phones', 1, 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Laptops', 1, 'https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Men''s Wear', 2, 'https://images.unsplash.com/photo-1490578474895-699cd4e2cf59?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Women''s Wear', 2, 'https://images.unsplash.com/photo-1483985988355-763728e1935b?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Kitchen', 3, 'https://images.unsplash.com/photo-1556911220-bff31c812dba?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Fitness', 4, 'https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800&auto=format&fit=crop', '2025-03-06 20:05:54');

-- Sample Brands
INSERT INTO Brands (Name, Lgo, CreatedAt) VALUES
('Apple', 'https://images.unsplash.com/photo-1494698853255-d0fa521abc6c?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Samsung', 'https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Nike', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Adidas', 'https://images.unsplash.com/photo-1518002171953-a080ee817e1f?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Sony', 'https://images.unsplash.com/photo-1607853202273-797f1c22a38e?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('LG', 'https://images.unsplash.com/photo-1656164723061-6f0f62e31a89?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('HP', 'https://images.unsplash.com/photo-1638815401319-702a7d5ce2ac?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Dell', 'https://images.unsplash.com/photo-1593642532744-d377ab507dc8?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Asus', 'https://images.unsplash.com/photo-1625842268584-8f3296236761?w=800&auto=format&fit=crop', '2025-03-06 20:05:54'),
('Lenovo', 'https://images.unsplash.com/photo-1661347998423-b11d8c59b2ca?w=800&auto=format&fit=crop', '2025-03-06 20:05:54');

-- Sample Banners
INSERT INTO Banners (Image, Link, CreatedAt) VALUES
('https://images.unsplash.com/photo-1472851294608-062f824d29cc?w=1200&h=400&fit=crop', 'https://waw.com/summer-sale', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1483985988355-763728e1935b?w=1200&h=400&fit=crop', 'https://waw.com/new-arrivals', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1498049794561-7780e7231661?w=1200&h=400&fit=crop', 'https://waw.com/electronics', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1445205170230-053b83016050?w=1200&h=400&fit=crop', 'https://waw.com/fashion', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607082349566-187342175e2f?w=1200&h=400&fit=crop', 'https://waw.com/special-offers', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607082350899-7e105aa886ae?w=1200&h=400&fit=crop', 'https://waw.com/clearance', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607083206869-4c7672e72a8a?w=1200&h=400&fit=crop', 'https://waw.com/holiday-deals', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607083206325-f0163d0e6753?w=1200&h=400&fit=crop', 'https://waw.com/flash-sale', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607083206957-7b140960f0b0?w=1200&h=400&fit=crop', 'https://waw.com/brands', '2025-03-06 20:05:54'),
('https://images.unsplash.com/photo-1607083207685-904597a1b4b0?w=1200&h=400&fit=crop', 'https://waw.com/seasonal', '2025-03-06 20:05:54');

-- Sample Addresses
INSERT INTO Addresses (Name, UserId, Latitude, Longitude, DefaultAddress, CreatedAt) VALUES
('Home', 'user1', 24.7136, 46.6753, true, '2025-03-06 20:05:54'),
('Office', 'user1', 24.7748, 46.7388, false, '2025-03-06 20:05:54'),
('Apartment', 'user2', 21.5433, 39.1728, true, '2025-03-06 20:05:54'),
('Villa', 'user2', 21.4858, 39.1925, false, '2025-03-06 20:05:54'),
('Home', 'user3', 26.2172, 50.1971, true, '2025-03-06 20:05:54'),
('Work', 'user3', 26.2285, 50.5860, false, '2025-03-06 20:05:54'),
('Beach House', 'user4', 25.2048, 55.2708, true, '2025-03-06 20:05:54'),
('Downtown Apt', 'user4', 25.2532, 55.3657, false, '2025-03-06 20:05:54'),
('Country Home', 'user5', 23.5880, 58.3829, true, '2025-03-06 20:05:54'),
('City Residence', 'user5', 23.6100, 58.5912, false, '2025-03-06 20:05:54');

-- Sample Products
INSERT INTO Products (SellerId, CategoryId, BrandId, Name, Images, Description, Price, StockQuantity, DiscountedPrice, Rating, OrderCount, Views, CreatedAt) VALUES
(1, 5, 1, 'iPhone 14 Pro', 'https://images.unsplash.com/photo-1678652197831-2d180705cd2c?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1678652195484-f6b0d0a62f36?w=800&auto=format&fit=crop', 'Latest iPhone with amazing camera and performance', 999.99, 50, 949.99, 4.8, 120, 1500, '2025-03-06 20:05:54'),
(1, 5, 2, 'Samsung Galaxy S23', 'https://images.unsplash.com/photo-1678652195460-d8b6626a0c86?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1678652195636-4bc9e5c0bf16?w=800&auto=format&fit=crop', 'Flagship Android phone with great features', 899.99, 45, 849.99, 4.7, 95, 1200, '2025-03-06 20:05:54'),
(2, 6, 7, 'HP Spectre x360', 'https://images.unsplash.com/photo-1678652195457-c00fc9bf1f0c?w=800&auto=format&fit=crop', 'Premium convertible laptop with 4K display', 1299.99, 30, 1199.99, 4.6, 75, 900, '2025-03-06 20:05:54'),
(2, 7, 3, 'Nike Air Max', 'https://images.unsplash.com/photo-1678652195454-6e5d85c5e9b7?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1678652195450-6e5d85c5e9b6?w=800&auto=format&fit=crop', 'Comfortable and stylish running shoes', 129.99, 100, 109.99, 4.5, 250, 3000, '2025-03-06 20:05:54'),
(3, 8, 4, 'Adidas Summer Dress', 'https://images.unsplash.com/photo-1678652195448-6e5d85c5e9b5?w=800&auto=format&fit=crop', 'Light and breezy summer dress', 79.99, 80, 69.99, 4.4, 180, 2200, '2025-03-06 20:05:54'),
(3, 9, 5, 'Sony Smart TV', 'https://images.unsplash.com/photo-1678652195446-6e5d85c5e9b4?w=800&auto=format&fit=crop', '65-inch 4K OLED Smart TV', 1999.99, 20, 1899.99, 4.9, 45, 800, '2025-03-06 20:05:54'),
(4, 9, 6, 'LG Refrigerator', 'https://images.unsplash.com/photo-1678652195444-6e5d85c5e9b3?w=800&auto=format&fit=crop', 'Smart fridge with door-in-door', 2499.99, 15, 2299.99, 4.7, 30, 600, '2025-03-06 20:05:54'),
(4, 10, 3, 'Nike Yoga Mat', 'https://images.unsplash.com/photo-1678652195442-6e5d85c5e9b2?w=800&auto=format&fit=crop', 'Premium yoga mat with carrying strap', 49.99, 150, 44.99, 4.3, 320, 4500, '2025-03-06 20:05:54'),
(5, 10, 4, 'Adidas Dumbbells', 'https://images.unsplash.com/photo-1678652195440-6e5d85c5e9b1?w=800&auto=format&fit=crop', 'Set of adjustable dumbbells', 299.99, 40, 279.99, 4.6, 85, 1100, '2025-03-06 20:05:54'),
(5, 7, 4, 'Adidas Running Shoes', 'https://images.unsplash.com/photo-1678652195438-6e5d85c5e9b0?w=800&auto=format&fit=crop', 'Professional running shoes', 159.99, 90, 149.99, 4.5, 210, 2800, '2025-03-06 20:05:54');

-- Sample CartItems
INSERT INTO CartItems (ProductId, Price, OrderId, Quantity, CreatedAt) VALUES
(1, 949.99, 1, 1, '2025-03-06 20:05:54'),
(4, 109.99, 1, 2, '2025-03-06 20:05:54'),
(2, 849.99, 2, 1, '2025-03-06 20:05:54'),
(5, 69.99, 3, 3, '2025-03-06 20:05:54'),
(8, 44.99, 4, 1, '2025-03-06 20:05:54'),
(3, 1199.99, 5, 1, '2025-03-06 20:05:54'),
(6, 1899.99, NULL, 1, '2025-03-06 20:05:54'),
(7, 2299.99, NULL, 1, '2025-03-06 20:05:54'),
(9, 279.99, NULL, 2, '2025-03-06 20:05:54'),
(10, 149.99, NULL, 1, '2025-03-06 20:05:54');

-- Sample Orders
INSERT INTO Orders (UserId, DriverId, ProductId, Quantity, Status, TotalAmount, DeliveryCost, Tax, CreatedAt) VALUES
('user1', 'driver1', '1,4', 3, 'delivered', 1169.97, 15.00, 58.50, '2025-03-06 20:05:54'),
('user2', 'driver2', '2', 1, 'in-transit', 849.99, 12.00, 42.50, '2025-03-06 20:05:54'),
('user3', 'driver3', '5', 3, 'pending', 209.97, 10.00, 10.50, '2025-03-06 20:05:54'),
('user4', 'driver3', '8', 1, 'delivered', 44.99, 8.00, 2.25, '2025-03-06 20:05:54'),
('user5', 'driver1', '3', 1, 'delivered', 1199.99, 20.00, 60.00, '2025-03-06 20:05:54');

-- Sample Reviews
INSERT INTO Reviews (ProductId, UserId, Rating, Comment, CreatedAt) VALUES
(1, 1, 5, 'Amazing phone! The camera quality is outstanding.', '2025-03-06 20:05:54'),
(2, 2, 4, 'Great Android experience, battery life could be better.', '2025-03-06 20:05:54'),
(3, 5, 5, 'Perfect laptop for both work and entertainment.', '2025-03-06 20:05:54'),
(4, 1, 4, 'Very comfortable for running, good air cushioning.', '2025-03-06 20:05:54'),
(5, 3, 4, 'Beautiful dress, fits perfectly.', '2025-03-06 20:05:54'),
(6, 2, 5, 'Incredible picture quality, smart features work great.', '2025-03-06 20:05:54'),
(7, 4, 5, 'Energy efficient and lots of storage space.', '2025-03-06 20:05:54'),
(8, 3, 4, 'Good quality mat, nice thickness for comfort.', '2025-03-06 20:05:54'),
(9, 5, 5, 'Perfect weight set for home workouts.', '2025-03-06 20:05:54'),
(10, 4, 4, 'Great shoes for daily running sessions.', '2025-03-06 20:05:54');
