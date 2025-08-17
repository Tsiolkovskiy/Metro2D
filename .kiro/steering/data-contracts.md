# Data Contracts

## Factions JSON Structure
```json
{
  "factions": [
    {
      "id": "red",
      "name": "Red Line",
      "color": "#B03A48",
      "relations": {
        "reich": -70,
        "hansa": -20,
        "polis": -10
      }
    },
    {
      "id": "reich",
      "name": "Fourth Reich",
      "color": "#2E2E2E",
      "relations": {
        "red": -70,
        "hansa": -30,
        "polis": -40
      }
    },
    {
      "id": "hansa",
      "name": "Hansa",
      "color": "#C0A36E",
      "relations": {
        "red": -20,
        "reich": -30,
        "polis": 20
      }
    },
    {
      "id": "polis",
      "name": "Polis",
      "color": "#3A6EA5",
      "relations": {
        "red": -10,
        "reich": -40,
        "hansa": 20
      }
    }
  ]
}
```

## Stations JSON Structure
```json
{
  "stations": [
    {
      "id": "kiev",
      "name": "Kievskaya",
      "factionId": "hansa",
      "x": 0.42,
      "y": 0.58,
      "defense": 40,
      "produces": {
        "food": 2
      }
    },
    {
      "id": "arb",
      "name": "Arbatskaya",
      "factionId": "polis",
      "x": 0.46,
      "y": 0.60,
      "defense": 35,
      "produces": {
        "meds": 1
      }
    }
  ]
}
```

## Coordinate System
- x,y: normalized within MapArea rect (0..1)
- defense: 0..100
- produces keys optional