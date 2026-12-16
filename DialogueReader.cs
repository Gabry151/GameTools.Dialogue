namespace GameTools.Dialogue;

public class DialogueReader(string path)
{
    public string? Name { get; set; }
    public string? Content { get; set; }
    public event Action<(int, string)[]>? OnChoice;

    private readonly string path = path;
    private List<string> dialogue = new();
    private int lineIndex = -1;


    public bool Read(string dialogueName)
    {
        return Read(path, dialogueName);
    }
    public bool Read(string path, string dialogueName)
    {
        //clear the previous dialogue
        dialogue.Clear();
        //set the lineIndex to -1 so that the fist Next() will be lineIndex = 0
        lineIndex = -1;

        try
        {
            //check if there is any invalid character
            foreach (char c in path)
            {
                if (Path.GetInvalidPathChars().Contains(c))
                    throw new Exception($"invalid character: '{c}'");
            }

            //if the path doesn't exist, create it
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            //get the path of the txt file
            path = Path.Combine(path, dialogueName + ".txt");

            using (StreamReader sr = new StreamReader(path))
            {
                //read each line
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    //if the line is empty, ignore it
                    if (line.Length <= 0) continue;
                    //if the line start with the comment symbole, ignore it
                    if (line[0] == DialogueConst.DIALOGUE_COMMENT) continue;

                    //otherwise add it to the list
                    dialogue.Add(line);
                }
            }

            //if it's arrived here, it means that it's all ok
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine("Dialogue Reader Exception -> " + e.Message);
            return false;
        }
    }

    public bool Next(int layer)
    {
        //get next command
        string? command = NextCommand(layer);
        //if it's null, the dialogue has ended
        if (command == null) return false;

        try
        {
            //check for the fist character
            switch (command[0])
            {
                //if it starts with the name symbol
                case DialogueConst.DIALOGUE_NAME:
                    //set the name (skip command and blank space)
                    Name = command[2..];
                    //and continue to the next line
                    Next(layer);
                    break;

                //if it starts with the content symbol
                case DialogueConst.DIALOGUE_CONTENT:
                    //set the content (skip command and blank space)
                    Content = command[2..];
                    break;

                case DialogueConst.DIALOGUE_STARTCHOICE:
                    //get all the choices
                    string? line;
                    //if ((line = NextCommand(layer)) == null) throw new Exception("no choices.");
                    List<(int, string)> choices = [];
                    while ((line = NextCommand(layer)) != null && line[0] == DialogueConst.DIALOGUE_OPTION)
                    {
                        //remove the dialogue_option symbol
                        line = line[1..];

                        //get the layer
                        string? lineLayerString = GetLineLayerString(line);
                        if (lineLayerString == null) throw new Exception("no layer.");

                        //set the line without the layer
                        line = line[(lineLayerString.Length + 1)..];

                        //add the choice
                        choices.Add((int.Parse(lineLayerString), line));
                    }

                    OnChoice?.Invoke(choices.ToArray());
                    break;

                //if there's a unhandled symbol, throw the exception
                default:
                    throw new Exception($"unhandled symbol: '{command[0]}'");
            }
            
            //the dialogue is not ended here, so return true
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine("Dialogue Reader Exception -> " + e.Message);
            return false;
        }
    }

    private string? NextCommand(int layer)
    {
        //increase index only if it's actually possible
        if (lineIndex < dialogue.Count - 1) lineIndex++;
        //otherwise return null, stating that the dialogue is ended
        else return null;

        //get the line layer
        string? lineLayerString = GetLineLayerString(dialogue[lineIndex]);

        //if there's not a number, then always execute it
        if (!int.TryParse(lineLayerString, out int lineLayer)) return dialogue[lineIndex];
        //if the layer it's equal to the line layer then return the command (without the line layer)
        if (layer == lineLayer) return dialogue[lineIndex][lineLayerString.Length..];
        //if the layer it's different, check for the next line
        return NextCommand(layer);

        // //get the line layer as a string
        // string lineLayerString = "";
        // foreach (char c in dialogue[lineIndex])
        // {
        //     //check all characters until it's not a number
        //     if (!int.TryParse(c.ToString(), out int temp)) break;
        //     //if it's a number add it to the string
        //     lineLayerString += temp.ToString();
        // }

        // //if there's not a number, then always execute it
        // if (!int.TryParse(lineLayerString, out int lineLayer)) return dialogue[lineIndex];
        // //if the layer it's equal to the line layer then return the command (without the line layer)
        // if (layer == lineLayer) return dialogue[lineIndex][lineLayerString.Length..];
        // //if the layer it's different, check for the next line
        // return NextCommand(layer);
    }

    private static string? GetLineLayerString(string line)
    {
        //get the line layer as a string
        string? lineLayerString = null;
        foreach (char c in line)
        {
            //check all characters until it's not a number
            if (!int.TryParse(c.ToString(), out int temp)) break;
            //if it's a number add it to the string
            lineLayerString += temp.ToString();
        }
        return lineLayerString;
    }
}
