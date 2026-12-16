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
	// Token: 0x02000346 RID: 838
	[DesignerGenerated]
	internal partial class O\u3000\u3000 : Form
	{
		// Token: 0x06003342 RID: 13122 RVA: 0x0015E3B8 File Offset: 0x0015C5B8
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

		// Token: 0x06003343 RID: 13123 RVA: 0x0015E3F8 File Offset: 0x0015C5F8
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

		// Token: 0x06003344 RID: 13124 RVA: 0x0015EA7C File Offset: 0x0015CC7C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x0015EA84 File Offset: 0x0015CC84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0015EA8D File Offset: 0x0015CC8D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o00o.O0oOO0.;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0015EA98 File Offset: 0x0015CC98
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

		// Token: 0x06003348 RID: 13128 RVA: 0x0015EADB File Offset: 0x0015CCDB
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0015EAE3 File Offset: 0x0015CCE3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0015EAEC File Offset: 0x0015CCEC
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oOo.0ooo0o_O.;
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0015EAF4 File Offset: 0x0015CCF4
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

		// Token: 0x0600334C RID: 13132 RVA: 0x0015EB37 File Offset: 0x0015CD37
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0015EB40 File Offset: 0x0015CD40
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

		// Token: 0x0600334E RID: 13134 RVA: 0x0015EB83 File Offset: 0x0015CD83
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o_o00o.O0oOO0.;
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x0015EB8C File Offset: 0x0015CD8C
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

		// Token: 0x06003350 RID: 13136 RVA: 0x0015EBCF File Offset: 0x0015CDCF
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o.oO00OoO.;
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x0015EBD8 File Offset: 0x0015CDD8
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

		// Token: 0x06003352 RID: 13138 RVA: 0x0015EC1B File Offset: 0x0015CE1B
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.ooO_0_.o___00O.;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x0015EC23 File Offset: 0x0015CE23
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.ooO_0_.o___00O. = A_0;
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x0015EC2C File Offset: 0x0015CE2C
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OOO0.0_o_o0.;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x0015EC34 File Offset: 0x0015CE34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OOO0.0_o_o0. = A_0;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x0015EC3D File Offset: 0x0015CE3D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OOO0.oO0oO.;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x0015EC45 File Offset: 0x0015CE45
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OOO0.oO0oO. = A_0;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x0015EC4E File Offset: 0x0015CE4E
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0O.0o0o.;
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0015EC56 File Offset: 0x0015CE56
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0O.0o0o. = A_0;
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x0015EC5F File Offset: 0x0015CE5F
		public O\u3000\u3000()
		{
			base.FormClosed += this.o.0O_oO0_O0o_.;
			this.o0._0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x0015EC94 File Offset: 0x0015CE94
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

		// Token: 0x0600335C RID: 13148 RVA: 0x0015EEF8 File Offset: 0x0015D0F8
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

		// Token: 0x0600335D RID: 13149 RVA: 0x0015EF59 File Offset: 0x0015D159
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_oO.0.();
			this.o0._0.().ReadOnly = !this.OO_o__ooo.0.().Checked;
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x0015EF7A File Offset: 0x0015D17A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0._0.().Text.Length > 0)
			{
				this.O_oO.0.();
			}
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x0015EF98 File Offset: 0x0015D198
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

		// Token: 0x06003360 RID: 13152 RVA: 0x0015F038 File Offset: 0x0015D238
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400148B RID: 5259
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400148C RID: 5260
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400148D RID: 5261
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400148E RID: 5262
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400148F RID: 5263
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001490 RID: 5264
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001491 RID: 5265
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001492 RID: 5266
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001493 RID: 5267
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001494 RID: 5268
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001495 RID: 5269
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001496 RID: 5270
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001497 RID: 5271
		internal string <<EMPTY_NAME>>;
	}
}
