using UnityEngine;
using UnityEngine.UI;

namespace Metro.Core
{
    /// <summary>
    /// Manages loading and caching of images for the Metro2D game
    /// Handles station icons, UI elements, and background images
    /// </summary>
    public static class ImageManager
    {
        // Cache for loaded sprites to avoid repeated loading
        private static System.Collections.Generic.Dictionary<string, Sprite> spriteCache = 
            new System.Collections.Generic.Dictionary<string, Sprite>();
        
        private static System.Collections.Generic.Dictionary<string, Texture2D> textureCache = 
            new System.Collections.Generic.Dictionary<string, Texture2D>();

        /// <summary>
        /// Load a sprite from Resources/Images folder with caching
        /// </summary>
        public static Sprite LoadSprite(string imagePath)
        {
            if (spriteCache.ContainsKey(imagePath))
            {
                return spriteCache[imagePath];
            }

            var sprite = Resources.Load<Sprite>($"Images/{imagePath}");
            if (sprite != null)
            {
                spriteCache[imagePath] = sprite;
                Debug.Log($"✅ Loaded sprite: {imagePath}");
            }
            else
            {
                Debug.LogWarning($"⚠️ Could not load sprite: Images/{imagePath}");
            }

            return sprite;
        }

        /// <summary>
        /// Load a texture from Resources/Images folder with caching
        /// </summary>
        public static Texture2D LoadTexture(string imagePath)
        {
            if (textureCache.ContainsKey(imagePath))
            {
                return textureCache[imagePath];
            }

            var texture = Resources.Load<Texture2D>($"Images/{imagePath}");
            if (texture != null)
            {
                textureCache[imagePath] = texture;
                Debug.Log($"✅ Loaded texture: {imagePath}");
            }
            else
            {
                Debug.LogWarning($"⚠️ Could not load texture: Images/{imagePath}");
            }

            return texture;
        }

        /// <summary>
        /// Get station icon sprite based on faction
        /// </summary>
        public static Sprite GetStationIcon(string factionId)
        {
            // Try to load faction-specific icon first
            var sprite = LoadSprite($"Stations/station_{factionId.ToLower()}");
            
            // Fallback to generic station icon
            if (sprite == null)
            {
                sprite = LoadSprite("Stations/station_default");
            }

            return sprite;
        }

        /// <summary>
        /// Get UI icon sprite for buttons
        /// </summary>
        public static Sprite GetUIIcon(string iconName)
        {
            return LoadSprite($"UI/{iconName}");
        }

        /// <summary>
        /// Get background texture
        /// </summary>
        public static Texture2D GetBackground(string backgroundName)
        {
            return LoadTexture($"Backgrounds/{backgroundName}");
        }

        /// <summary>
        /// Apply sprite to UI Image component
        /// </summary>
        public static void SetImageSprite(Image image, string imagePath)
        {
            if (image == null) return;

            var sprite = LoadSprite(imagePath);
            if (sprite != null)
            {
                image.sprite = sprite;
            }
        }

        /// <summary>
        /// Apply sprite to SpriteRenderer component
        /// </summary>
        public static void SetSpriteRenderer(SpriteRenderer renderer, string imagePath)
        {
            if (renderer == null) return;

            var sprite = LoadSprite(imagePath);
            if (sprite != null)
            {
                renderer.sprite = sprite;
            }
        }

        /// <summary>
        /// Apply texture to RawImage component
        /// </summary>
        public static void SetRawImage(RawImage rawImage, string imagePath)
        {
            if (rawImage == null) return;

            var texture = LoadTexture(imagePath);
            if (texture != null)
            {
                rawImage.texture = texture;
            }
        }

        /// <summary>
        /// Clear all cached images (useful for memory management)
        /// </summary>
        public static void ClearCache()
        {
            spriteCache.Clear();
            textureCache.Clear();
            Debug.Log("🗑️ Cleared image cache");
        }
    }
}
