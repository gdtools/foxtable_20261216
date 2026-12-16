using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000340 RID: 832
	[DesignerGenerated]
	internal partial class O\u3002O\u3000\u3000 : Form
	{
		// Token: 0x060032A8 RID: 12968 RVA: 0x001592C4 File Offset: 0x001574C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.oooo0O_. != null)
				{
					this.O.oooo0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x00159304 File Offset: 0x00157504
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0o00O000.o_.(new RadioButton());
			this.O00___00.O_0oo.(new RadioButton());
			this.O00___00.O_0oo.(new CheckedListBox());
			this.O00___00.O_0oo.(new System.Windows.Forms.Label());
			this.o0._o0_.(new C1Button());
			this.O00___00.O_0oo.(new C1Button());
			this.O00___00.O_0oo.(new SaveFileDialog());
			this.oO0o00O000.o_.(new C1CheckBox());
			this.O00___00.O_0oo.(new C1CheckBox());
			this.ooOO000O_O.OO0.(new RadioButton());
			this.O.O__O0_o.(new C1TextBox());
			base.SuspendLayout();
			this.oo_0.oOo0O_O.().AutoSize = true;
			this.oo_0.oOo0O_O.().Checked = true;
			this.oo_0.oOo0O_O.().Location = new Point(14, 320);
			this.oo_0.oOo0O_O.().Name = "Tab";
			this.oo_0.oOo0O_O.().Size = new Size(101, 16);
			this.oo_0.oOo0O_O.().TabIndex = 1;
			this.oo_0.oOo0O_O.().TabStop = true;
			this.oo_0.oOo0O_O.().Text = "用Tab符分隔列";
			this.oo_0.oOo0O_O.().UseVisualStyleBackColor = true;
			this.o.O0OO0__O.().AutoSize = true;
			this.o.O0OO0__O.().Location = new Point(14, 342);
			this.o.O0OO0__O.().Name = "Comma";
			this.o.O0OO0__O.().Size = new Size(95, 16);
			this.o.O0OO0__O.().TabIndex = 2;
			this.o.O0OO0__O.().Text = "用逗号分割列";
			this.o.O0OO0__O.().UseVisualStyleBackColor = true;
			this.o.O0OO0__O.().FormattingEnabled = true;
			this.o.O0OO0__O.().Location = new Point(12, 28);
			this.o.O0OO0__O.().Name = "lstColumns";
			this.o.O0OO0__O.().Size = new Size(471, 276);
			this.o.O0OO0__O.().TabIndex = 0;
			this.o.O0OO0__O.().AutoSize = true;
			this.o.O0OO0__O.().Location = new Point(12, 9);
			this.o.O0OO0__O.().Name = "Label1";
			this.o.O0OO0__O.().Size = new Size(47, 12);
			this.o.O0OO0__O.().TabIndex = 33;
			this.o.O0OO0__O.().Text = "选择列:";
			this.o.OO0oOoO0___.().DialogResult = DialogResult.OK;
			this.o.OO0oOoO0___.().Location = new Point(164, 408);
			this.o.OO0oOoO0___.().Name = "Button2";
			this.o.OO0oOoO0___.().Size = new Size(75, 23);
			this.o.OO0oOoO0___.().TabIndex = 7;
			this.o.OO0oOoO0___.().Text = "确定";
			this.o.OO0oOoO0___.().UseVisualStyleBackColor = true;
			this.O_._o0OOo0__0O.().DialogResult = DialogResult.Cancel;
			this.O_._o0OOo0__0O.().Location = new Point(255, 408);
			this.O_._o0OOo0__0O.().Name = "Button3";
			this.O_._o0OOo0__0O.().Size = new Size(75, 23);
			this.O_._o0OOo0__0O.().TabIndex = 8;
			this.O_._o0OOo0__0O.().Text = "取消";
			this.O_._o0OOo0__0O.().UseVisualStyleBackColor = true;
			this.o.O0OO0__O.().Filter = "文本文件(*.txt)|*.txt";
			this.o.O0OO0__O.().AutoSize = true;
			this.o.O0OO0__O.().Location = new Point(388, 342);
			this.o.O0OO0__O.().Name = "OnlySelected";
			this.o.O0OO0__O.().Size = new Size(72, 16);
			this.o.O0OO0__O.().TabIndex = 6;
			this.o.O0OO0__O.().Text = "仅选定行";
			this.o.O0OO0__O.().UseVisualStyleBackColor = true;
			this.O_._o0OOo0__0O.().AutoSize = true;
			this.O_._o0OOo0__0O.().Checked = true;
			this.O_._o0OOo0__0O.().CheckState = CheckState.Checked;
			this.O_._o0OOo0__0O.().Location = new Point(388, 321);
			this.O_._o0OOo0__0O.().Name = "IncludeFixed";
			this.O_._o0OOo0__0O.().Size = new Size(72, 16);
			this.O_._o0OOo0__0O.().TabIndex = 5;
			this.O_._o0OOo0__0O.().Text = "含标题行";
			this.O_._o0OOo0__0O.().UseVisualStyleBackColor = true;
			this.O_._o0OOo0__0O.().AutoSize = true;
			this.O_._o0OOo0__0O.().Location = new Point(14, 364);
			this.O_._o0OOo0__0O.().Name = "Custom";
			this.O_._o0OOo0__0O.().Size = new Size(107, 16);
			this.O_._o0OOo0__0O.().TabIndex = 3;
			this.O_._o0OOo0__0O.().TabStop = true;
			this.O_._o0OOo0__0O.().Text = "自定义列分隔符";
			this.O_._o0OOo0__0O.().UseVisualStyleBackColor = true;
			this.o.O0OO0__O.().AcceptsReturn = true;
			this.o.O0OO0__O.().Location = new Point(127, 359);
			this.o.O0OO0__O.().Name = "txtSeparator";
			this.o.O0OO0__O.().ReadOnly = true;
			this.o.O0OO0__O.().Size = new Size(100, 21);
			this.o.O0OO0__O.().TabIndex = 4;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(495, 443);
			base.Controls.Add(this.o.O0OO0__O.());
			base.Controls.Add(this.O_._o0OOo0__0O.());
			base.Controls.Add(this.O_._o0OOo0__0O.());
			base.Controls.Add(this.o.O0OO0__O.());
			base.Controls.Add(this.O_._o0OOo0__0O.());
			base.Controls.Add(this.o.OO0oOoO0___.());
			base.Controls.Add(this.o.O0OO0__O.());
			base.Controls.Add(this.o.O0OO0__O.());
			base.Controls.Add(this.o.O0OO0__O.());
			base.Controls.Add(this.oo_0.oOo0O_O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.O....O";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "导出";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x0015992F File Offset: 0x00157B2F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x00159937 File Offset: 0x00157B37
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x00159940 File Offset: 0x00157B40
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x00159948 File Offset: 0x00157B48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x00159951 File Offset: 0x00157B51
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x0015995C File Offset: 0x00157B5C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.O00___00.O_0oo.);
			CheckedListBox o.oooo0O_. = this.O.oooo0O_.;
			if (o.oooo0O_. != null)
			{
				o.oooo0O_..ItemCheck -= value;
			}
			this.O.oooo0O_. = A_0;
			o.oooo0O_. = this.O.oooo0O_.;
			if (o.oooo0O_. != null)
			{
				o.oooo0O_..ItemCheck += value;
			}
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x0015999F File Offset: 0x00157B9F
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Label <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x001599A7 File Offset: 0x00157BA7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Label A_0)
		{
			this.O.O__O0_o. = A_0;
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x001599B0 File Offset: 0x00157BB0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x001599B8 File Offset: 0x00157BB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O._0oOoo_.);
			C1Button o.O__O0_o. = this.O.O__O0_o.;
			if (o.O__O0_o. != null)
			{
				o.O__O0_o..Click -= value;
			}
			this.O.O__O0_o. = A_0;
			o.O__O0_o. = this.O.O__O0_o.;
			if (o.O__O0_o. != null)
			{
				o.O__O0_o..Click += value;
			}
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x001599FB File Offset: 0x00157BFB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x00159A03 File Offset: 0x00157C03
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x00159A0C File Offset: 0x00157C0C
		[CompilerGenerated]
		internal virtual SaveFileDialog <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x00159A14 File Offset: 0x00157C14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SaveFileDialog A_0)
		{
			this.O.O__O0_o. = A_0;
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x00159A1D File Offset: 0x00157C1D
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x00159A25 File Offset: 0x00157C25
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00159A2E File Offset: 0x00157C2E
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x00159A36 File Offset: 0x00157C36
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x00159A3F File Offset: 0x00157C3F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo_oO00.0.;
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00159A48 File Offset: 0x00157C48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o.OO0oOoO0___.);
			RadioButton oo_oO00.0. = this.Oo_oO00.0.;
			if (oo_oO00.0. != null)
			{
				oo_oO00.0..CheckedChanged -= value;
			}
			this.Oo_oO00.0. = A_0;
			oo_oO00.0. = this.Oo_oO00.0.;
			if (oo_oO00.0. != null)
			{
				oo_oO00.0..CheckedChanged += value;
			}
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00159A8B File Offset: 0x00157C8B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x00159A93 File Offset: 0x00157C93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x00159A9C File Offset: 0x00157C9C
		public O\u3002O\u3000\u3000()
		{
			base.Load += this.ooo0_oO.0ooooo.;
			base.FormClosed += this.o.OO0oOoO0___.;
			this.O00___00.O_0oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x00159AF0 File Offset: 0x00157CF0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Table table = OO_00oOO.CurrentTable;
			this.o.O0OO0__O.().Items.Add("全选", true);
			int @fixed = table.foxGrid.Cols.Fixed;
			int num = table.foxGrid.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				this.o.O0OO0__O.().Items.Add(table.foxGrid.Cols[i].Name, true);
			}
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x00159B70 File Offset: 0x00157D70
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			if (this.o.O0OO0__O.().GetItemRectangle(A_1.Index).Contains(this.o.O0OO0__O.().PointToClient(Control.MousePosition)) && A_1.Index == 0)
			{
				bool value = A_1.NewValue == CheckState.Checked;
				int num = this.o.O0OO0__O.().Items.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.o.O0OO0__O.().SetItemChecked(i, value);
				}
			}
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x00159BE8 File Offset: 0x00157DE8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<string> list = new List<string>();
			OO_00oOO.CurrentTable.DataTable.BaseTable;
			StringBuilder stringBuilder = new StringBuilder();
			char value;
			if (this.oo_0.oOo0O_O.().Checked)
			{
				value = '\t';
			}
			else if (this.o.O0OO0__O.().Checked)
			{
				value = ',';
			}
			else
			{
				if (Operators.CompareString(this.o.O0OO0__O.().Text, "", true) == 0)
				{
					MessageBox.Show("请输入列分隔符！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				value = this.o.O0OO0__O.().Text.ToCharArray()[0];
			}
			this.Cursor = Cursors.WaitCursor;
			Foxtable.RibbonMenu.StatusBar.Message1 = "正在导出...";
			Application.DoEvents();
			int num = this.o.O0OO0__O.().Items.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (this.o.O0OO0__O.().GetItemChecked(i))
				{
					list.Add(this.o.O0OO0__O.().Items[i].ToString());
				}
			}
			if (this.O_._o0OOo0__0O.().Checked)
			{
				int num2 = list.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					stringBuilder.Append(list[j]);
					if (j < list.Count - 1)
					{
						stringBuilder.Append(value);
					}
				}
			}
			int num3 = OO_00oOO.CurrentTable.foxGrid.Rows.Fixed;
			int num4 = OO_00oOO.CurrentTable.foxGrid.Rows.Count - 1;
			if (this.o.O0OO0__O.().Checked)
			{
				num3 = OO_00oOO.CurrentTable.foxGrid.Selection.TopRow;
				num4 = OO_00oOO.CurrentTable.foxGrid.Selection.BottomRow;
			}
			int num5 = num3;
			int num6 = num4;
			for (int k = num5; k <= num6; k++)
			{
				if (OO_00oOO.CurrentTable.foxGrid.Rows[k].DataIndex >= 0)
				{
					DataRowView dataRowView = OO_00oOO.CurrentTable.View.O_.o_oOo_O.(OO_00oOO.CurrentTable.foxGrid.Rows[k].DataIndex);
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append("\r\n");
					}
					int num7 = list.Count - 1;
					for (int l = 0; l <= num7; l++)
					{
						if (!dataRowView.Row.IsNull(list[l]))
						{
							string text = "";
							if (OO_00oOO.CurrentTable.Cols.Contains(list[l]))
							{
								text = OO_00oOO.CurrentTable.foxGrid.Cols[list[l]].Format;
							}
							if (Operators.CompareString(text, "", true) > 0)
							{
								stringBuilder.Append(Strings.Format(RuntimeHelpers.GetObjectValue(dataRowView[list[l]]), text));
							}
							else
							{
								stringBuilder.Append(dataRowView[list[l]].ToString());
							}
						}
						if (l < list.Count - 1)
						{
							stringBuilder.Append(value);
						}
					}
				}
			}
			c.oo0o__o00O._.().FileSystem.WriteAllText(this.O.oooo0O_., stringBuilder.ToString(), false);
			this.Cursor = Cursors.Default;
			Foxtable.RibbonMenu.StatusBar.Message1 = "";
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x00159F25 File Offset: 0x00158125
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0OO0__O.().ReadOnly = !this.O_._o0OOo0__0O.().Checked;
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x00159F40 File Offset: 0x00158140
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400144E RID: 5198
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400144F RID: 5199
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001450 RID: 5200
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001451 RID: 5201
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001452 RID: 5202
		[CompilerGenerated]
		private System.Windows.Forms.Label <<EMPTY_NAME>>;

		// Token: 0x04001453 RID: 5203
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001454 RID: 5204
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001455 RID: 5205
		[CompilerGenerated]
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001456 RID: 5206
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001457 RID: 5207
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001458 RID: 5208
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001459 RID: 5209
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400145A RID: 5210
		internal string <<EMPTY_NAME>>;
	}
}
