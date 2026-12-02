# Labb 1 - Wind chill kalkylator
**Kodad av: TwyrineTea**
## Steg 1: Skapa startpunkten
Började med att skapa startpunkten av programmet. Har använt ekvationen som gavs i uppgiftsbeskrivningen. Använde `Math.Pow` istället för ^ (potens symbolen). Har vidare jobbat med konverteringen. Skrev formeln åt båda hållen för att testa lite saker, samt först med int (fel) med sedan med double. Tog bort km->ms och behöll bara åt andra hållet, som uppgiften beskriver. Har även förkortat utskriften av resultatet till en decimal, som kraven specifierar.

## Steg 2: Debugger
Har testat debuggern. Den buggade ut ironiskt nog för mig. Var tvungen att starta om VS Code för att ge ny åtkomst för debuggaren så att den kan koppla till programmet.

## Steg 3: Meny & Loops
Skapade en meny så att användaren kan göra ett urval i programmet. Programmet fortsätter köra så länge användaren inte väljer att stänga ner. Koden var utformat efter ett if statement, men då kriterierna kräver switch, så skrevs koden om. Om användaren väljer ett okänt alternativ, printa ut felmeddelande att försöka igen.

## Steg 4: WCT Klassifikation
