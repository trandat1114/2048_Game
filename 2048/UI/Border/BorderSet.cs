namespace _2048.UI.Border;

public readonly record struct BorderSet(
    char TopLeft,  char TopRight,
    char BotLeft,  char BotRight,
    char Horiz,    char Vert,
    char TeeRight, char TeeLeft,
    char TeeDown,  char TeeUp,
    char Cross
);
