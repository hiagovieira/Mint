using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace Project_Mint.Data
{
    internal static class UiTranslation
    {
        private static DateTime lastLayoutPass = DateTime.MinValue;

        internal static string Text(string original, string portuguese)
        {
            return System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt"
                ? portuguese : original;
        }

        internal static void ApplyPortugueseLayoutToOpenForms()
        {
            if (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "pt")
                return;

            DateTime now = DateTime.Now;
            if ((now - lastLayoutPass).TotalMilliseconds < 750)
                return;
            lastLayoutPass = now;

            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                ApplyPortugueseLayout(form);
        }

        internal static void ApplyPortugueseLayout(Control parent)
        {
            // The F8 menu measures and positions its own wrapped captions.
            if (parent is Project_Mint.ChoixActionModule)
                return;

            if (parent == null || System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "pt")
                return;

            parent.SuspendLayout();
            foreach (Control control in parent.Controls)
            {
                ApplyPortugueseLayout(control);
                AdjustControlSize(control);
            }
            AlignTextAndFields(parent);
            parent.ResumeLayout(false);
        }

        internal static void InitializeCombo(System.Windows.Forms.ComboBox combo, Type formType, params string[] values)
        {
            int selectedIndex = combo.SelectedIndex;
            var resources = new System.ComponentModel.ComponentResourceManager(formType);
            combo.Items.Clear();
            for (int index = 0; index < values.Length; index++)
            {
                string key = combo.Name + ".Items" + (index == 0 ? "" : index.ToString());
                combo.Items.Add(new ComboBoxItem(resources.GetString(key) ?? values[index], values[index]));
            }
            combo.SelectedIndex = selectedIndex;
        }

        internal static string ComboValue(System.Windows.Forms.ComboBox combo)
        {
            var item = combo.SelectedItem as ComboBoxItem;
            return item != null ? item.Value : combo.Text;
        }

        internal static void SelectComboValue(System.Windows.Forms.ComboBox combo, string value)
        {
            foreach (object entry in combo.Items)
            {
                var item = entry as ComboBoxItem;
                if (item != null && item.Value == value)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
            combo.Text = value;
        }

        internal static void TranslateGridValues(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control control in parent.Controls)
            {
                var grid = control as System.Windows.Forms.DataGridView;
                if (grid != null)
                    grid.CellFormatting += TranslateGridCell;
                TranslateGridValues(control);
            }
        }

        private static void AdjustControlSize(Control control)
        {
            if (string.IsNullOrEmpty(control.Text))
                return;

            Label label = control as Label;
            if (label != null)
            {
                label.AutoEllipsis = false;
                ExpandControlForText(label, 6);
                return;
            }

            Button button = control as Button;
            if (button != null)
            {
                ExpandControlForText(button, 18);
                return;
            }

            CheckBox checkBox = control as CheckBox;
            if (checkBox != null)
            {
                ExpandControlForText(checkBox, 8);
                return;
            }

            RadioButton radioButton = control as RadioButton;
            if (radioButton != null)
            {
                ExpandControlForText(radioButton, 8);
                return;
            }

            GroupBox groupBox = control as GroupBox;
            if (groupBox != null)
            {
                ExpandControlForText(groupBox, 16);
                return;
            }

            ComboBox comboBox = control as ComboBox;
            if (comboBox != null)
                AdjustComboDropDownWidth(comboBox);
        }

        private static void ExpandControlForText(Control control, int padding)
        {
            Size preferred = TextRenderer.MeasureText(control.Text, control.Font);
            int neededWidth = preferred.Width + padding;
            int neededHeight = preferred.Height + 4;
            int maxWidth = control.Parent != null ? Math.Max(control.Width, control.Parent.ClientSize.Width - control.Left - 6) : neededWidth;

            if (neededWidth > control.Width)
                control.Width = Math.Min(neededWidth, maxWidth);

            if (neededHeight > control.Height && !(control is Button))
                control.Height = neededHeight;
        }

        private static void AdjustComboDropDownWidth(ComboBox comboBox)
        {
            int width = comboBox.Width;
            foreach (object item in comboBox.Items)
            {
                if (item == null)
                    continue;
                width = Math.Max(width, TextRenderer.MeasureText(item.ToString(), comboBox.Font).Width + 24);
            }
            comboBox.DropDownWidth = Math.Max(comboBox.DropDownWidth, width);
        }

        private static void AlignTextAndFields(Control parent)
        {
            if (parent.ClientSize.Width <= 0 || parent.Controls.Count < 2)
                return;

            List<Control> controls = parent.Controls.Cast<Control>()
                .Where(c => !(c is DataGridView) && !(c is TabControl))
                .OrderBy(c => c.Top)
                .ThenBy(c => c.Left)
                .ToList();

            foreach (Label label in controls.OfType<Label>())
            {
                if (string.IsNullOrEmpty(label.Text))
                    continue;

                Control field = controls.FirstOrDefault(c => IsFieldControl(c)
                    && c.Left > label.Left
                    && Math.Abs(ControlCenterY(c) - ControlCenterY(label)) <= Math.Max(10, label.Height / 2));

                if (field == null)
                    continue;

                int gap = 8;
                int overlap = label.Right + gap - field.Left;
                if (overlap <= 0)
                    continue;

                int freeRight = parent.ClientSize.Width - RightMostOnRow(controls, field) - 6;
                int shift = Math.Min(overlap, Math.Max(0, freeRight));
                if (shift > 0)
                    MoveRowControls(controls, field, shift);

                if (label.Right + gap > field.Left)
                    WrapLabelBeforeField(label, field.Left - label.Left - gap);
            }
        }

        private static bool IsFieldControl(Control control)
        {
            return control is TextBoxBase
                || control is ComboBox
                || control is NumericUpDown
                || control is DateTimePicker
                || control is ListControl;
        }

        private static int ControlCenterY(Control control)
        {
            return control.Top + control.Height / 2;
        }

        private static int RightMostOnRow(List<Control> controls, Control start)
        {
            int center = ControlCenterY(start);
            return controls
                .Where(c => c.Left >= start.Left && Math.Abs(ControlCenterY(c) - center) <= Math.Max(10, start.Height / 2))
                .Select(c => c.Right)
                .DefaultIfEmpty(start.Right)
                .Max();
        }

        private static void MoveRowControls(List<Control> controls, Control start, int shift)
        {
            int center = ControlCenterY(start);
            foreach (Control control in controls.Where(c => c.Left >= start.Left && Math.Abs(ControlCenterY(c) - center) <= Math.Max(10, start.Height / 2)))
                control.Left += shift;
        }

        private static void WrapLabelBeforeField(Label label, int width)
        {
            if (width < 40)
                return;

            Size wrapped = TextRenderer.MeasureText(label.Text, label.Font, new Size(width, 0), TextFormatFlags.WordBreak);
            label.AutoSize = false;
            label.Width = width;
            label.Height = Math.Max(label.Height, wrapped.Height + 2);
        }

        private static void TranslateGridCell(object sender, System.Windows.Forms.DataGridViewCellFormattingEventArgs e)
        {
            if (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "pt" || e.ColumnIndex < 0)
                return;
            var grid = (System.Windows.Forms.DataGridView)sender;
            string field = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(field))
                field = grid.Columns[e.ColumnIndex].Name;
            if (field != "Status" && field != "MachineStatus" && field != "EtatMachine"
                && field != "PointType" && field != "IntervalUnit")
                return;
            switch (e.Value as string)
            {
                case "ACTIVATED": e.Value = "ATIVADO"; break;
                case "DISABLED": e.Value = "DESATIVADO"; break;
                case "Started": e.Value = "Em funcionamento"; break;
                case "Stopped": e.Value = "Parado"; break;
                case "Individual": e.Value = "Individual"; break;
                case "Block": e.Value = "Bloco"; break;
                case "Jour(s)": e.Value = "Dia(s)"; break;
                case "Semaine(s)": e.Value = "Semana(s)"; break;
                case "Mois": e.Value = "Mês/Meses"; break;
                case "Année(s)": e.Value = "Ano(s)"; break;
            }
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
        public ComboBoxItem(string text, string val)
        {
            Text = text;
            Value = val;
        }
    }
}

