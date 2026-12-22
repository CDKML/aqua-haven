namespace AquaHaven
{
    // Where play data goes (#216). Nothing is recorded or sent unless the player has said yes.
    public interface ITelemetry
    {
        ShareChoice Choice { get; }

        // Asked before the play data question, kept on the device and never sent.
        AgeAnswer Age { get; }

        // Under 16 also settles the play data question as a no.
        void AnswerAge(bool sixteenOrOver);

        // The player's answer. A yes counts only from someone who said 16 or over. No also asks for everything sent earlier to be erased.
        void Choose(bool share);

        void Record(string name, params (string key, object value)[] values);

        // Sends what is waiting now, because the app may be about to close.
        void Flush();
    }

    // PlayerPrefs keep the number: add new answers at the end.
    public enum ShareChoice { Unasked, Yes, No }

    public enum AgeAnswer { Unasked, SixteenOrOver, Under16 }
}
