using System;

namespace AcceleratedIdeas
{
    public class AICalendarEventArgs : EventArgs
    {
        public AIDayPanel DayPanel { get; }

        public AICalendarEventArgs(AIDayPanel panel)
        {
            DayPanel = panel;
        }
    }
}

