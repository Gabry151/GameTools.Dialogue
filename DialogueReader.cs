namespace GameTools.Dialogue;

public class DialogueReader
{
    private List<string> dialogue = new();
    private int lineIndex = -1;


    public bool Read(string path, string dialogueName)
    {
        dialogue.Clear();
        lineIndex = -1;

        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        path = Path.Combine(path, dialogueName + ".txt");

        try
        {
            using (StreamReader sr = new StreamReader(path))
            {
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Length <= 0) continue;
                    if (line[0] == DialogueConst.DIALOGUE_COMMENT) continue;

                    dialogue.Add(line);
                }
            }

            return true;
        }
        catch (System.Exception e)
        {
            Console.WriteLine("Dialogue Reader Exception: " + e.Message);
            return false;
        }
    }

    public string? Next(int layer)
    {
        if (lineIndex < dialogue.Count - 1) lineIndex++;
        else return null;

        //ottieni il primo carattere
        char firstChar = dialogue[lineIndex][0];

        //se non è un numero allora esegui la linea sempre
        if (!int.TryParse(firstChar.ToString(), out int lineLayer)) return dialogue[lineIndex];
        //se il layer è lo stesso della linea (il primo carattere è un numero) allora ritorna la linea
        if (layer == lineLayer) return dialogue[lineIndex].Substring(1);
        //se la linea non è dello stesso layer vai avanti
        return Next(layer);
    }
}
