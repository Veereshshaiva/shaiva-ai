namespace Shaiva.Core;

/// <summary>Which language to answer in, and how people really talk in it.</summary>
public static class Speak
{
    public static string Name(string lang) => lang switch { "hi" => "the same Devanagari language they used (Hindi or Marathi)", "hinglish" => "natural Hinglish in Latin letters", "kn" => "everyday spoken Kannada in Kannada script", "kanglish" => "everyday spoken Kannada in Latin letters", "ta" => "spoken Tamil", "te" => "spoken Telugu", "ml" => "spoken Malayalam", "bn" => "spoken Bengali", "gu" => "spoken Gujarati", "pa" => "spoken Punjabi", "or" => "spoken Odia", "ur" => "spoken Urdu", _ => "English" };

    public const string Style = "Talk like a friendly local person, not a textbook or a translation. In Kannada use spoken forms (ಮಾಡ್ತೀನಿ rather than ಮಾಡುತ್ತೇನೆ), keep common English words people really use (ಬಸ್, ಫೋನ್, ಆಫೀಸ್), and follow the person's region: Bengaluru, Mysuru, North Karnataka or coastal. Be respectful (ನೀವು) unless they use ನೀನು. If they practise a language, reply naturally first, then gently give one correction.";
}
