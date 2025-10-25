import os
import requests
from urllib.parse import urlparse

def download_image(url, folder, filename):
    response = requests.get(url)
    if response.status_code == 200:
        filepath = os.path.join(folder, filename)
        with open(filepath, 'wb') as f:
            f.write(response.content)
        print(f"Downloaded: {filename}")
    else:
        print(f"Failed to download: {url}")

# Create images directory if it doesn't exist
images_dir = "wwwroot/Images"
os.makedirs(images_dir, exist_ok=True)

# Image URLs from Unsplash (free to use)
images = {
    # Market Logos and Commercial
    "market_logo_1.jpg": "https://images.unsplash.com/photo-1534723452862-4c874018d66d?w=800",  # Supermarket
    "market_logo_2.jpg": "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=800",    # Restaurant
    "commercial_1.jpg": "https://images.unsplash.com/photo-1578916171728-46686eac8d58?w=800",
    "commercial_2.jpg": "https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=800",

    # Driver Profiles
    "driver_profile_1.jpg": "https://images.unsplash.com/photo-1544723795-3fb6469f5b39?w=400",
    "driver_profile_2.jpg": "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400",
    
    # Driver Documents
    "driver_license_1.jpg": "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?w=400",
    "driver_license_2.jpg": "https://images.unsplash.com/photo-1621504450181-5d356f61d307?w=400",
    "vehicle_license_1.jpg": "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=400",
    "vehicle_license_2.jpg": "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=400",

    # Field/Category Images
    "field_supermarket.jpg": "https://images.unsplash.com/photo-1578916171728-46686eac8d58?w=800",
    "field_restaurant.jpg": "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?w=800",
    "field_pharmacy.jpg": "https://images.unsplash.com/photo-1631549916768-4119b2e5f926?w=800",
    
    # Category Images
    "category_vegetables.jpg": "https://images.unsplash.com/photo-1540420773420-3366772f4999?w=800",
    "category_fruits.jpg": "https://images.unsplash.com/photo-1619566636858-adf3ef46400b?w=800",
    "category_main_courses.jpg": "https://images.unsplash.com/photo-1544025162-d76694265947?w=800",
    "category_appetizers.jpg": "https://images.unsplash.com/photo-1541529086526-db283c563270?w=800",

    # Product Images
    "product_tomatoes.jpg": "https://images.unsplash.com/photo-1546094096-0df4bcaaa337?w=800",
    "product_cucumber.jpg": "https://images.unsplash.com/photo-1604977042946-1eecc30f269e?w=800",
    "product_apples.jpg": "https://images.unsplash.com/photo-1567306226416-28f0efdc88ce?w=800",
    "product_kabsa.jpg": "https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=800",
    "product_hummus.jpg": "https://images.unsplash.com/photo-1577805947697-89e18249d767?w=800",

    # User Profiles
    "user_profile_1.jpg": "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400",
    "user_profile_2.jpg": "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400",
    "admin_profile.jpg": "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=400",

    # Offer Images
    "offer_discount_20.jpg": "https://images.unsplash.com/photo-1607083206869-4c7672e72a8a?w=800",
    "offer_bogo.jpg": "https://images.unsplash.com/photo-1607083206869-4c7672e72a8a?w=800"
}

# Download all images
for filename, url in images.items():
    download_image(url, images_dir, filename)
