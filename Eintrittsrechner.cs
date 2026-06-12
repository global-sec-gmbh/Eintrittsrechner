
Console.WriteLine("=== Eintrittsrechner ===");

while (true) 
//Endlosschleife, Programm läuft immer weiter
{

Console.WriteLine("Wie alt bist du?"); 
//Gibt die Frage in der Konsole aus

int alter; 
//Erstellt eine Variable für das Alter

bool gültig = int.TryParse(Console.ReadLine(), out alter);
/*Console.ReadLine() liest die Eingabe als Text
 int.TryParse(...) versucht den Text in eine Zahl umzuwandeln
 gültig = true → Eingabe war eine Zahl
 gültig = false → Eingabe war keine Zahl (kein Absturz) */

if(!gültig)
{

Console.WriteLine("Bitte gib eine gültige Zahl ein!"); 
//Meldung bei falscher Eingabe

continue; 
//springt zum Anfang der Schleife
}

Console.WriteLine("Hast du einen Schwerbehindertenausweis? (ja/nein)");
//Frage nach Schwerbehindertenausweis

string schwerbehindert = Console.ReadLine().Trim().ToLower();
//Eingabe lesen, Leerzeichen entfernen (Trim) und alles klein machen (ToLower)

int preis = 0; 
//Startwert für den Preis

if (schwerbehindert == "ja")
{
    preis = 0; 
    //wenn Schwerbehindertenausweis vorhanden ist dann ist der Eintritt kostenlos
}
else
{
    if (alter < 12) 
    {
        preis = 5; 
        //Kinder unter 12 zahlen 5€
   
    }
    else if (alter <= 17)
    {
        preis = 6; 
        //Kinder von 12 bis 17 zahlen 6€
    }
    else
    {
        preis = 7; 
        //Erwachsene ab 18 zahlen 7€
    }
}

Console.WriteLine("Preis: " + preis + " €"); 
//Preis wird ausgegeben
}
