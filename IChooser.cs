namespace GameTools.Dialogue;

public interface IChooser
{
    public void Choose((int, string)[] choices);
}