using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000337 RID: 823
	[DesignerGenerated]
	internal partial class O\u3000\u3000 : Form
	{
		// Token: 0x06003123 RID: 12579 RVA: 0x0013EDC0 File Offset: 0x0013CFC0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOo.0ooo0o_O. != null)
				{
					this.oOo.0ooo0o_O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x0013EE00 File Offset: 0x0013D000
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_oO.0.(new C1Button());
			this.OO0_000__._OO.(new C1Button());
			this.OO0_000__._OO.(new C1FlexGrid());
			this.ooO_0_.o___00O.(new C1TextBox());
			this.o.0_O000O0o.(new RadioButton());
			this.O_oO.0.(new RadioButton());
			this.oo0O_Oo._0O.(new RadioButton());
			this.OO0_000__._OO.(new OpenFileDialog());
			this.O_o_OO0.000.(new RadioButton());
			this.OO0_000__._OO.(new RadioButton());
			this.O000_0__00O_.O.(new RadioButton());
			((ISupportInitialize)this.o0._0.()).BeginInit();
			base.SuspendLayout();
			this.o.0O_oO0_O0o_.().DialogResult = DialogResult.OK;
			this.o.0O_oO0_O0o_.().Location = new Point(327, 395);
			this.o.0O_oO0_O0o_.().Name = "Button2";
			this.o.0O_oO0_O0o_.().Size = new Size(75, 23);
			this.o.0O_oO0_O0o_.().TabIndex = 9;
			this.o.0O_oO0_O0o_.().Text = "取消";
			this.o.0O_oO0_O0o_.().UseVisualStyleBackColor = true;
			this.o_0.oO_.().Location = new Point(236, 395);
			this.o_0.oO_.().Name = "Button1";
			this.o_0.oO_.().Size = new Size(75, 23);
			this.o_0.oO_.().TabIndex = 8;
			this.o_0.oO_.().Text = "确定";
			this.o_0.oO_.().UseVisualStyleBackColor = true;
			this.o0._0.().AllowEditing = false;
			this.o0._0.().ColumnInfo = "10,1,0,25,0,0,Columns:";
			this.o0._0.().Location = new Point(12, 12);
			this.o0._0.().Name = "Grid";
			this.o0._0.().Rows.DefaultSize = 20;
			this.o0._0.().SelectionMode = SelectionModeEnum.Column;
			this.o0._0.().Size = new Size(597, 287);
			this.o0._0.().TabIndex = 0;
			this.o0._0.().AcceptsReturn = true;
			this.o0._0.().Location = new Point(125, 344);
			this.o0._0.().Name = "txtSeparator";
			this.o0._0.().ReadOnly = true;
			this.o0._0.().Size = new Size(100, 21);
			this.o0._0.().TabIndex = 4;
			this.o0._0.().Value = ",";
			this.OO_o__ooo.0.().AutoSize = true;
			this.OO_o__ooo.0.().Location = new Point(12, 346);
			this.OO_o__ooo.0.().Name = "Custom";
			this.OO_o__ooo.0.().Size = new Size(107, 16);
			this.OO_o__ooo.0.().TabIndex = 3;
			this.OO_o__ooo.0.().TabStop = true;
			this.OO_o__ooo.0.().Text = "自定义列分隔符";
			this.OO_o__ooo.0.().UseVisualStyleBackColor = true;
			this.o0._0.().AutoSize = true;
			this.o0._0.().Location = new Point(131, 314);
			this.o0._0.().Name = "Comma";
			this.o0._0.().Size = new Size(95, 16);
			this.o0._0.().TabIndex = 2;
			this.o0._0.().Text = "用逗号分割列";
			this.o0._0.().UseVisualStyleBackColor = true;
			this.o0o_O000._0O.().AutoSize = true;
			this.o0o_O000._0O.().Checked = true;
			this.o0o_O000._0O.().Location = new Point(12, 315);
			this.o0o_O000._0O.().Name = "Tab";
			this.o0o_O000._0O.().Size = new Size(101, 16);
			this.o0o_O000._0O.().TabIndex = 1;
			this.o0o_O000._0O.().TabStop = true;
			this.o0o_O000._0O.().Text = "用Tab符分隔列";
			this.o0o_O000._0O.().UseVisualStyleBackColor = true;
			this.o0._0.().Filter = "Text文件(*.txt)|*.txt";
			this.Oo._OOoO.().AutoSize = true;
			this.Oo._OOoO.().Location = new Point(406, 358);
			this.Oo._OOoO.().Name = "IgnorePrimaryKey";
			this.Oo._OOoO.().Size = new Size(203, 16);
			this.Oo._OOoO.().TabIndex = 7;
			this.Oo._OOoO.().Text = "合并过程不比较主键(无条件合并)";
			this.Oo._OOoO.().UseVisualStyleBackColor = true;
			this.OoOoOoO.0Oo0o0.().AutoSize = true;
			this.OoOoOoO.0Oo0o0.().Checked = true;
			this.OoOoOoO.0Oo0o0.().Location = new Point(406, 336);
			this.OoOoOoO.0Oo0o0.().Name = "SkipExistRow";
			this.OoOoOoO.0Oo0o0.().Size = new Size(107, 16);
			this.OoOoOoO.0Oo0o0.().TabIndex = 6;
			this.OoOoOoO.0Oo0o0.().TabStop = true;
			this.OoOoOoO.0Oo0o0.().Text = "跳过同主键记录";
			this.OoOoOoO.0Oo0o0.().UseVisualStyleBackColor = true;
			this.O_.O_o.().AutoSize = true;
			this.O_.O_o.().Location = new Point(406, 314);
			this.O_.O_o.().Name = "UpdateExistRow";
			this.O_.O_o.().Size = new Size(107, 16);
			this.O_.O_o.().TabIndex = 5;
			this.O_.O_o.().Text = "更新同主键记录";
			this.O_.O_o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(628, 430);
			base.Controls.Add(this.Oo._OOoO.());
			base.Controls.Add(this.OoOoOoO.0Oo0o0.());
			base.Controls.Add(this.O_.O_o.());
			base.Controls.Add(this.o.0O_oO0_O0o_.());
			base.Controls.Add(this.o_0.oO_.());
			base.Controls.Add(this.o0._0.());
			base.Controls.Add(this.o0._0.());
			base.Controls.Add(this.OO_o__ooo.0.());
			base.Controls.Add(this.o0._0.());
			base.Controls.Add(this.o0o_O000._0O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO..o..O";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "合并";
			((ISupportInitialize)this.o0._0.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x0013F484 File Offset: 0x0013D684
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x0013F48C File Offset: 0x0013D68C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x0013F495 File Offset: 0x0013D695
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o00o.O0oOO0.;
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x0013F4A0 File Offset: 0x0013D6A0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.0O_oO0_O0o_.);
			C1Button c1Button = this.o_o00o.O0oOO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_o00o.O0oOO0. = A_0;
			c1Button = this.o_o00o.O0oOO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x0013F4E3 File Offset: 0x0013D6E3
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x0013F4EB File Offset: 0x0013D6EB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x0013F4F4 File Offset: 0x0013D6F4
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oOo.0ooo0o_O.;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x0013F4FC File Offset: 0x0013D6FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			EventHandler value = new EventHandler(this.o_o00o.O0oOO0.);
			C1TextBox c1TextBox = this.oOo.0ooo0o_O.;
			if (c1TextBox != null)
			{
				c1TextBox.TextChanged -= value;
			}
			this.oOo.0ooo0o_O. = A_0;
			c1TextBox = this.oOo.0ooo0o_O.;
			if (c1TextBox != null)
			{
				c1TextBox.TextChanged += value;
			}
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x0013F53F File Offset: 0x0013D73F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x0013F548 File Offset: 0x0013D748
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO00_0_.__.);
			RadioButton radioButton = this.ooO_0_.o___00O.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.ooO_0_.o___00O. = A_0;
			radioButton = this.ooO_0_.o___00O.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x0013F58B File Offset: 0x0013D78B
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o_o00o.O0oOO0.;
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x0013F594 File Offset: 0x0013D794
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO00_0_.__.);
			RadioButton radioButton = this.o_o00o.O0oOO0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o_o00o.O0oOO0. = A_0;
			radioButton = this.o_o00o.O0oOO0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x0013F5D7 File Offset: 0x0013D7D7
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o.oO00OoO.;
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x0013F5E0 File Offset: 0x0013D7E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO00_0_.__.);
			RadioButton radioButton = this.o.oO00OoO.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o.oO00OoO. = A_0;
			radioButton = this.o.oO00OoO.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x0013F623 File Offset: 0x0013D823
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x0013F62B File Offset: 0x0013D82B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x0013F634 File Offset: 0x0013D834
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OOO0.0_o_o0.;
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x0013F63C File Offset: 0x0013D83C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OOO0.0_o_o0. = A_0;
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x0013F645 File Offset: 0x0013D845
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OOO0.oO0oO.;
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x0013F64D File Offset: 0x0013D84D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OOO0.oO0oO. = A_0;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x0013F656 File Offset: 0x0013D856
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0O.0o0o.;
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x0013F65E File Offset: 0x0013D85E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0O.0o0o. = A_0;
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x0013F667 File Offset: 0x0013D867
		public O\u3000\u3000()
		{
			base.FormClosed += this.o.0O_oO0_O0o_.;
			this.o0._0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x0013F69C File Offset: 0x0013D89C
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.oOo.0ooo0o_O., "", true) != 0)
			{
				this.o0._0.().AutoResize = true;
				this.o0._0.().Rows.Count = 1;
				this.o0._0.().Cols.Count = 1;
				this.o0._0.().Clear(ClearFlags.All);
				if (this.o0o_O000._0O.().Checked)
				{
					this.o0._0.().LoadGrid(this.oOo.0ooo0o_O., FileFormatEnum.TextTab, FileFlags.IncludeFixedCells, Encoding.Default);
					this.o0._0.().Cols.Insert(0);
				}
				else if (this.o0._0.().Checked)
				{
					this.o0._0.().LoadGrid(this.oOo.0ooo0o_O., FileFormatEnum.TextComma, FileFlags.IncludeFixedCells, Encoding.Default);
					this.o0._0.().Cols.Insert(0);
				}
				else if (Operators.CompareString(this.o0._0.().Text, "", true) > 0)
				{
					this.o0._0.().ClipSeparators = Conversions.ToString(this.o0._0.().Text.ToCharArray()[0]) + "\r";
					this.o0._0.().LoadGrid(this.oOo.0ooo0o_O., FileFormatEnum.TextCustom, FileFlags.IncludeFixedCells, Encoding.Default);
					this.o0._0.().Cols.Insert(0);
				}
				for (int i = this.o0._0.().Cols.Count - 1; i >= 1; i += -1)
				{
					string text = "";
					if (this.o0._0.()[0, i] != null)
					{
						text = this.o0._0.()[0, i].ToString();
					}
					if (O__OO0__O.oO0.o0O..Contains(text))
					{
						this.o0._0.().Cols.Remove(i);
					}
					else
					{
						if (Operators.CompareString(text, "", true) == 0 || !O__OO0__O.O.__.(text, true))
						{
							int num = 1;
							while (this.o.0O_oO0_O0o_.("第" + Conversions.ToString(num) + "列", i))
							{
								num++;
							}
							this.o0._0.()[0, i] = "第" + Conversions.ToString(num) + "列";
							text = "第" + Conversions.ToString(num) + "列";
						}
						this.o0._0.().Cols[i].Name = text;
					}
				}
				this.o0._0.().AutoSizeCols();
				this.o0._0.().Cols[0].Width = 23;
			}
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x0013F900 File Offset: 0x0013DB00
		private bool <<EMPTY_NAME>>(string A_0, int A_1)
		{
			int num = this.o0._0.().Cols.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (i != A_1 && this.o0._0.()[0, i] != null && Operators.CompareString(this.o0._0.()[0, i].ToString(), A_0, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x0013F961 File Offset: 0x0013DB61
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_oO.0.();
			this.o0._0.().ReadOnly = !this.OO_o__ooo.0.().Checked;
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x0013F982 File Offset: 0x0013DB82
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0._0.().Text.Length > 0)
			{
				this.O_oO.0.();
			}
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x0013F9A0 File Offset: 0x0013DBA0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				TableMergeTypeEnum a_;
				if (this.O_.O_o.().Checked)
				{
					a_ = TableMergeTypeEnum.UpdateExistRow;
				}
				else if (this.Oo._OOoO.().Checked)
				{
					a_ = TableMergeTypeEnum.IgnorePrimaryKey;
				}
				else
				{
					a_ = TableMergeTypeEnum.UpdateExistRow;
				}
				this.Cursor = Cursors.WaitCursor;
				if (OooOOoOOo.o__o0__O_0O.0_.(this.o0._0.(), Path.GetFileNameWithoutExtension(this.oOo.0ooo0o_O.), a_))
				{
					base.DialogResult = DialogResult.OK;
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06003141 RID: 12609 RVA: 0x0013FA40 File Offset: 0x0013DC40
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040013BB RID: 5051
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040013BC RID: 5052
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013BD RID: 5053
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013BE RID: 5054
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040013BF RID: 5055
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040013C0 RID: 5056
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C1 RID: 5057
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C2 RID: 5058
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C3 RID: 5059
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x040013C4 RID: 5060
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C5 RID: 5061
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C6 RID: 5062
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013C7 RID: 5063
		internal string <<EMPTY_NAME>>;
	}
}
