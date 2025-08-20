# Metro2D Image Assets Guide

This folder contains all image assets for the Metro2D game. The ImageManager automatically loads these images with fallbacks to colored elements if images are missing.

## Folder Structure

```
Assets/Resources/Images/
├── Stations/          # Station icon images
├── UI/               # Button and interface icons  
├── Backgrounds/      # Map and background images
└── README.md         # This guide
```

## Image Requirements

### Station Icons (`Stations/`)
**Recommended size:** 64x64 pixels
**Format:** PNG with transparency

Place station images named by faction:
- `station_red.png` - Red faction stations
- `station_blue.png` - Blue faction stations  
- `station_green.png` - Green faction stations
- `station_yellow.png` - Yellow faction stations
- `station_default.png` - Fallback for any faction

### UI Button Icons (`UI/`)
**Recommended size:** 32x32 pixels
**Format:** PNG with transparency

Place button icons:
- `trade_icon.png` - Trading button icon
- `scout_icon.png` - Scouting button icon
- `fortify_icon.png` - Fortify button icon
- `close_icon.png` - Close button icon

### Background Images (`Backgrounds/`)
**Recommended size:** 1920x1080 pixels (or your target resolution)
**Format:** PNG or JPG

Place background images:
- `metro_map.png` - Main map background

## How It Works

1. **Automatic Loading:** ImageManager loads images from Resources/Images/
2. **Smart Fallbacks:** If images are missing, uses colored squares/backgrounds
3. **Caching:** Images are cached for performance
4. **Faction Support:** Station icons automatically match faction colors

## Adding Your Images

1. **Create your images** in your preferred graphics software
2. **Save as PNG** (for transparency) or JPG (for backgrounds)
3. **Place in correct folder** with exact filename
4. **Run the game** - images will load automatically!

## Example Workflow

1. Create a 64x64 red metro station icon
2. Save as `station_red.png`
3. Place in `Assets/Resources/Images/Stations/`
4. All red faction stations will now use this image!

## Troubleshooting

- **Images not loading?** Check filename spelling and folder location
- **Images too small/large?** Resize to recommended dimensions
- **Transparency issues?** Save as PNG format
- **Check Console** for loading messages: "✅ Loaded sprite" or "⚠️ Could not load"

The game will work perfectly with or without images - they're purely visual enhancements!
