from pathlib import Path

p = Path(__file__).resolve().parents[1] / 'Project_Mint/ChoixActionModule.cs'
b = p.read_bytes()
encoding = 'utf-8-sig'
try:
    s = b.decode(encoding)
except UnicodeDecodeError:
    encoding = 'cp1252'
    s = b.decode(encoding)
s = s.replace('\r\n', '\n')
assert 'private void ArrangeModuleActions()' not in s
s = s.replace('\t\t\tCreateClearModesControls();', '\t\t\tCreateClearModesControls();\n\t\t\tConfigureModuleActions();', 1)
marker = '\t\tprivate void bClearModes_Click(object sender, EventArgs e)'
method = '''
		private bool arrangingModuleActions;

		private void ConfigureModuleActions()
		{
			// Remove these shortcuts only from the F8 module menu.
			foreach (Control control in new Control[] { bExcelImport, labelModeManu, bDelTag, LDelTag })
			{
				control.Visible = false;
				control.TabStop = false;
				Controls.Remove(control);
			}
			AutoScroll = true;
			Resize += delegate { ArrangeModuleActions(); };
			ArrangeModuleActions();
		}

		private void ArrangeModuleActions()
		{
			if (bClearModes == null || arrangingModuleActions)
				return;

			arrangingModuleActions = true;
			SuspendLayout();
			try
			{
				System.Windows.Forms.Button[] buttons = { bTrans, bLoadData, bSynchro, bBootloader, bClearModes };
				System.Windows.Forms.Label[] labels = { LTransfertdata, LLoadData, LSynchro, lMiseAJour, LClearModes };
				float scale = bTrans.Width / 136f;
				int margin = (int)Math.Ceiling(24 * scale);
				int gap = (int)Math.Ceiling(8 * scale);
				int cellWidth = (int)Math.Ceiling(216 * scale);
				int availableWidth = Math.Max(cellWidth, ClientSize.Width - 2 * margin);
				int columns = Math.Max(1, Math.Min(3, (availableWidth + margin) / (cellWidth + margin)));
				int buttonHeight = buttons.Max(button => button.Height);
				int labelHeight = Math.Max((int)Math.Ceiling(46 * scale),
					labels.Max(label => label.GetPreferredSize(new Size(cellWidth, 0)).Height));
				int rowHeight = buttonHeight + gap + labelHeight + margin;
				int top = Math.Max(LTitle.Bottom, pictureBox1.Bottom) + (int)Math.Ceiling(40 * scale);

				for (int i = 0; i < buttons.Length; i++)
				{
					int row = i / columns;
					int count = Math.Min(columns, buttons.Length - row * columns);
					int rowWidth = count * cellWidth + (count - 1) * margin;
					int left = Math.Max(margin, (ClientSize.Width - rowWidth) / 2) + (i % columns) * (cellWidth + margin);
					int y = top + row * rowHeight;
					buttons[i].Location = new Point(left + (cellWidth - buttons[i].Width) / 2, y);
					buttons[i].TabIndex = i;
					labels[i].AutoSize = false;
					labels[i].TextAlign = ContentAlignment.MiddleCenter;
					labels[i].Bounds = new Rectangle(left, y + buttonHeight + gap, cellWidth, labelHeight);
				}
				int rows = (buttons.Length + columns - 1) / columns;
				AutoScrollMinSize = new Size(0, top + rows * rowHeight);
			}
			finally
			{
				ResumeLayout();
				arrangingModuleActions = false;
			}
		}

'''
assert marker in s
s = s.replace(marker, method + marker, 1)
s = s.replace('if (LClearModes != null) LClearModes.Text = Project_Mint.Data.UiTranslation.Text("Limpeza do\\r\\nmodulo", "Limpeza do\\r\\nmódulo");', 'if (LClearModes != null) LClearModes.Text = Project_Mint.Data.UiTranslation.Text("Limpeza do\\r\\nmodulo", "Limpeza do\\r\\nmódulo");\n\t\t\tArrangeModuleActions();', 1)
temporary = p.with_suffix('.cs.layout-tmp')
temporary.write_bytes(s.replace('\n', '\r\n').encode(encoding))
temporary.replace(p)
print('F8 module menu updated')
