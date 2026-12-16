This is an easy tool made for managing videogame dialogues. With this tool you can handle dialogues that change based on player choices.
At first, you put the layer number. Each line that has the same layer number as the current is read, the others are ignored.
After the layer number, you put the command symbol.

As default:
- "n" is to set the name of the speaker;
- "c" is to set the content of the dialogue;
- "[" is to start a choice line;
- "o" is to present the options in a choice;
- "]" is to stop a choice line;

Here's an example:
>000n Professor
>
>000c So... Which one do you choose?
>
>
>000[
>
>o1 Bulb
>
>o2 Turtle
>
>o3 Salamander
>
>]
>
>
>001c A bulb will help you in the grass!
>
>
>002c A turtle will help you in the water!
>
>
>003c A salamander will help you in the heat!
