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
	// Token: 0x02000331 RID: 817
	[DesignerGenerated]
	internal partial class O\u3002O\u3000\u3000 : Form
	{
		// Token: 0x06003089 RID: 12425 RVA: 0x00139CCC File Offset: 0x00137ECC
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

		// Token: 0x0600308A RID: 12426 RVA: 0x00139D0C File Offset: 0x00137F0C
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

		// Token: 0x0600308B RID: 12427 RVA: 0x0013A337 File Offset: 0x00138537
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x0013A33F File Offset: 0x0013853F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x0013A348 File Offset: 0x00138548
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x0013A350 File Offset: 0x00138550
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0013A359 File Offset: 0x00138559
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0013A364 File Offset: 0x00138564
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

		// Token: 0x06003091 RID: 12433 RVA: 0x0013A3A7 File Offset: 0x001385A7
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Label <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0013A3AF File Offset: 0x001385AF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Label A_0)
		{
			this.O.O__O0_o. = A_0;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x0013A3B8 File Offset: 0x001385B8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x0013A3C0 File Offset: 0x001385C0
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

		// Token: 0x06003095 RID: 12437 RVA: 0x0013A403 File Offset: 0x00138603
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x0013A40B File Offset: 0x0013860B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x0013A414 File Offset: 0x00138614
		[CompilerGenerated]
		internal virtual SaveFileDialog <<EMPTY_NAME>>()
		{
			return this.O.O__O0_o.;
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x0013A41C File Offset: 0x0013861C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SaveFileDialog A_0)
		{
			this.O.O__O0_o. = A_0;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x0013A425 File Offset: 0x00138625
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x0013A42D File Offset: 0x0013862D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x0013A436 File Offset: 0x00138636
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oO0o00O000.o_.;
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x0013A43E File Offset: 0x0013863E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oO0o00O000.o_. = A_0;
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x0013A447 File Offset: 0x00138647
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo_oO00.0.;
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x0013A450 File Offset: 0x00138650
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

		// Token: 0x0600309F RID: 12447 RVA: 0x0013A493 File Offset: 0x00138693
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.oooo0O_.;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x0013A49B File Offset: 0x0013869B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.oooo0O_. = A_0;
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x0013A4A4 File Offset: 0x001386A4
		public O\u3002O\u3000\u3000()
		{
			base.Load += this.ooo0_oO.0ooooo.;
			base.FormClosed += this.o.OO0oOoO0___.;
			this.O00___00.O_0oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x0013A4F8 File Offset: 0x001386F8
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

		// Token: 0x060030A3 RID: 12451 RVA: 0x0013A578 File Offset: 0x00138778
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

		// Token: 0x060030A4 RID: 12452 RVA: 0x0013A5F0 File Offset: 0x001387F0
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

		// Token: 0x060030A5 RID: 12453 RVA: 0x0013A92D File Offset: 0x00138B2D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0OO0__O.().ReadOnly = !this.O_._o0OOo0__0O.().Checked;
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x0013A948 File Offset: 0x00138B48
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400137E RID: 4990
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400137F RID: 4991
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001380 RID: 4992
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001381 RID: 4993
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001382 RID: 4994
		[CompilerGenerated]
		private System.Windows.Forms.Label <<EMPTY_NAME>>;

		// Token: 0x04001383 RID: 4995
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001384 RID: 4996
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001385 RID: 4997
		[CompilerGenerated]
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001386 RID: 4998
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001387 RID: 4999
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001388 RID: 5000
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001389 RID: 5001
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400138A RID: 5002
		internal string <<EMPTY_NAME>>;
	}
}
