# Torin's Final Cheat Sheet

## Contains: IsNullOrWhiteSpace Method ; Trim Method ; foreach Method ; TryParse Method

## Code Snipets obtained from: "StarlightCinema_Practice_Starter.zip". These code snipets are not intended to run indepedently.

# Topic: IsNullOrWhiteSpace() Method

## Why would I use this?
To check if a string is empty or only has white space

## Snipet Example (C#)
```csharp
	if (string.IsNullOrWhiteSpace(name))
        {
           BadgeName = "Projectionist";
        }
```
            
# Topic: Trim() Method

## When would I use this?
To obtain data without any additional whitespace

## Snipet Example (C#)
```csharp
   BadgeName = name.Trim();
```

# Topic: foreach() method

## Why would I use this?
To iterate through a list/array to find a specific value

## Example (C#)
```csharp
bool found = false;
foreach (BoothPart part in parts)
{
    if (part.Type == type)
    { 
        found = true;
    }
}
```

# Topic: TryParse() method

## Why would I use this?
To try and change a value to a different type

## Snipet Example (C#)
```csharp
if (int.TryParse(text, out units) && units >= 1 && units <= 4)
{
    return true;
}
```


