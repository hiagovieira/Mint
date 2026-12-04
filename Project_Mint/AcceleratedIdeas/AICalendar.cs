using System;
using System.Drawing;
using System.Windows.Forms;

namespace AcceleratedIdeas
{
    public class AICalendar : UserControl
    {
        public event EventHandler<AICalendarEventArgs> CalendarDayClick;
        public event EventHandler<AICalendarEventArgs> CalendarDayDoubleClick;
        public event EventHandler<EventArgs> CalendarMonthChange;

        public int CurrentMonth { get; set; } = DateTime.Now.Month;
        public int CurrentYear { get; set; } = DateTime.Now.Year;

        public Font HeaderFont { get; set; } = SystemFonts.DefaultFont;
        public Color HeaderForeColor { get; set; } = Color.Black;
        public bool PaintDayPanelsDuringDesignMode { get; set; } = true;
        public Color SelectedBorderColor { get; set; } = Color.Blue;
        public bool SelectExpand { get; set; } = false;
        public bool WithContextMenu { get; set; } = false;

        public enum AIStyleTypes
        {
            _VISTA,
            _CLASSIC
        }
        public AIStyleTypes StyleType { get; set; } = AIStyleTypes._VISTA;

        protected void OnDayClick(AIDayPanel panel)
        {
            CalendarDayClick?.Invoke(this, new AICalendarEventArgs(panel));
        }

        protected void OnDayDoubleClick(AIDayPanel panel)
        {
            CalendarDayDoubleClick?.Invoke(this, new AICalendarEventArgs(panel));
        }

        public void SetDisplayDate(int year, DateTime date)
        {
            CurrentMonth = date.Month;
            CurrentYear = date.Year;
            OnMonthChanged(); // Dispara o evento de mudança de mês, se necessário
        }
        public AIDayPanel GetPanel(DateTime date)
        {
            // Implementação real virá depois.
            // Por enquanto, retorna um novo painel com a data solicitada.
            return new AIDayPanel { Date = date };
        }
        // Define o mês e ano visíveis no calendário a partir de uma data
        public void SetDisplayDate(DateTime date)
        {
            CurrentMonth = date.Month;
            CurrentYear = date.Year;
            OnMonthChanged(); // Dispara o evento de mudança de mês, se alguém estiver escutando
        }

        // Sobrecarga opcional: permite chamar SetDisplayDate(2025, 8)
        public void SetDisplayDate(int year, int month)
        {
            SetDisplayDate(new DateTime(year, month, 1));
        }



        protected void OnMonthChanged()
        {
            CalendarMonthChange?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawString($"Mês: {CurrentMonth} / Ano: {CurrentYear}", HeaderFont, new SolidBrush(HeaderForeColor), 10, 10);
        }
    }
}

