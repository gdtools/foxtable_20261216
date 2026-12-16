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
	// Token: 0x02000343 RID: 835
	[DesignerGenerated]
	internal partial class o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x060032F7 RID: 13047 RVA: 0x0015BF08 File Offset: 0x0015A108
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_o_O0O0__Oo.O. != null)
				{
					this.O_o_O0O0__Oo.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x0015BF48 File Offset: 0x0015A148
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o__O__0.0_.(new C1TextBox());
			this.O.O__oOoO00o0.(new RadioButton());
			this.o__O__0.0_.(new RadioButton());
			this.Oo_o._o.(new RadioButton());
			this.o__O__0.0_.(new C1FlexGrid());
			this.oO.oO0Oo0_.(new C1Button());
			this.O.O__oOoO00o0.(new C1Button());
			this.o__O__0.0_.(new OpenFileDialog());
			this.o__O__0.0_.(new C1CheckBox());
			this.o__O__0.0_.(new C1Button());
			((ISupportInitialize)this.O00o.o0O0OO.()).BeginInit();
			base.SuspendLayout();
			this.O00o.o0O0OO.().AcceptsReturn = true;
			this.O00o.o0O0OO.().Location = new Point(127, 346);
			this.O00o.o0O0OO.().Name = "txtSeparator";
			this.O00o.o0O0OO.().ReadOnly = true;
			this.O00o.o0O0OO.().Size = new Size(100, 21);
			this.O00o.o0O0OO.().TabIndex = 5;
			this.O00o.o0O0OO.().Value = ",";
			this.oO.oO0Oo0_.().AutoSize = true;
			this.oO.oO0Oo0_.().Location = new Point(14, 348);
			this.oO.oO0Oo0_.().Name = "Custom";
			this.oO.oO0Oo0_.().Size = new Size(107, 16);
			this.oO.oO0Oo0_.().TabIndex = 4;
			this.oO.oO0Oo0_.().TabStop = true;
			this.oO.oO0Oo0_.().Text = "自定义列分隔符";
			this.oO.oO0Oo0_.().UseVisualStyleBackColor = true;
			this.O00o.o0O0OO.().AutoSize = true;
			this.O00o.o0O0OO.().Location = new Point(133, 316);
			this.O00o.o0O0OO.().Name = "Comma";
			this.O00o.o0O0OO.().Size = new Size(95, 16);
			this.O00o.o0O0OO.().TabIndex = 2;
			this.O00o.o0O0OO.().Text = "用逗号分割列";
			this.O00o.o0O0OO.().UseVisualStyleBackColor = true;
			this.oOoOo_O.O.().AutoSize = true;
			this.oOoOo_O.O.().Checked = true;
			this.oOoOo_O.O.().Location = new Point(14, 317);
			this.oOoOo_O.O.().Name = "Tab";
			this.oOoOo_O.O.().Size = new Size(101, 16);
			this.oOoOo_O.O.().TabIndex = 1;
			this.oOoOo_O.O.().TabStop = true;
			this.oOoOo_O.O.().Text = "用Tab符分隔列";
			this.oOoOo_O.O.().UseVisualStyleBackColor = true;
			this.O00o.o0O0OO.().AllowDragging = AllowDraggingEnum.None;
			this.O00o.o0O0OO.().AllowEditing = false;
			this.O00o.o0O0OO.().AllowSorting = AllowSortingEnum.None;
			this.O00o.o0O0OO.().ColumnInfo = "10,1,0,25,0,0,Columns:";
			this.O00o.o0O0OO.().Location = new Point(14, 14);
			this.O00o.o0O0OO.().Name = "Grid";
			this.O00o.o0O0OO.().Rows.DefaultSize = 20;
			this.O00o.o0O0OO.().SelectionMode = SelectionModeEnum.ColumnRange;
			this.O00o.o0O0OO.().Size = new Size(597, 287);
			this.O00o.o0O0OO.().TabIndex = 0;
			this.O._O_.().Location = new Point(455, 382);
			this.O._O_.().Name = "Button1";
			this.O._O_.().Size = new Size(75, 23);
			this.O._O_.().TabIndex = 7;
			this.O._O_.().Text = "确定";
			this.O._O_.().UseVisualStyleBackColor = true;
			this.oO.oooo0.().DialogResult = DialogResult.OK;
			this.oO.oooo0.().Location = new Point(536, 382);
			this.oO.oooo0.().Name = "Button2";
			this.oO.oooo0.().Size = new Size(75, 23);
			this.oO.oooo0.().TabIndex = 8;
			this.oO.oooo0.().Text = "取消";
			this.oO.oooo0.().UseVisualStyleBackColor = true;
			this.O00o.o0O0OO.().Filter = "Text文件(*.txt)|*.txt";
			this.O00o.o0O0OO.().AutoSize = true;
			this.O00o.o0O0OO.().Checked = true;
			this.O00o.o0O0OO.().CheckState = CheckState.Checked;
			this.O00o.o0O0OO.().Location = new Point(527, 317);
			this.O00o.o0O0OO.().Name = "FirstRowIsFixed";
			this.O00o.o0O0OO.().Size = new Size(84, 16);
			this.O00o.o0O0OO.().TabIndex = 3;
			this.O00o.o0O0OO.().Text = "首行为标题";
			this.O00o.o0O0OO.().UseVisualStyleBackColor = true;
			this.o__0Ooo0.0Ooo.().Location = new Point(14, 382);
			this.o__0Ooo0.0Ooo.().Name = "Button3";
			this.o__0Ooo0.0Ooo.().Size = new Size(75, 23);
			this.o__0Ooo0.0Ooo.().TabIndex = 6;
			this.o__0Ooo0.0Ooo.().Text = "删除列";
			this.o__0Ooo0.0Ooo.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(623, 417);
			base.Controls.Add(this.o__0Ooo0.0Ooo.());
			base.Controls.Add(this.O00o.o0O0OO.());
			base.Controls.Add(this.oO.oooo0.());
			base.Controls.Add(this.O._O_.());
			base.Controls.Add(this.O00o.o0O0OO.());
			base.Controls.Add(this.O00o.o0O0OO.());
			base.Controls.Add(this.oO.oO0Oo0_.());
			base.Controls.Add(this.O00o.o0O0OO.());
			base.Controls.Add(this.oOoOo_O.O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.0.O..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "导入";
			((ISupportInitialize)this.O00o.o0O0OO.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x0015C54A File Offset: 0x0015A74A
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_o_O0O0__Oo.O.;
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x0015C554 File Offset: 0x0015A754
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			EventHandler value = new EventHandler(this.oO._OOO0O0oOo.);
			C1TextBox o_o_O0O0__Oo.O. = this.O_o_O0O0__Oo.O.;
			if (o_o_O0O0__Oo.O. != null)
			{
				o_o_O0O0__Oo.O..TextChanged -= value;
			}
			this.O_o_O0O0__Oo.O. = A_0;
			o_o_O0O0__Oo.O. = this.O_o_O0O0__Oo.O.;
			if (o_o_O0O0__Oo.O. != null)
			{
				o_o_O0O0__Oo.O..TextChanged += value;
			}
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x0015C597 File Offset: 0x0015A797
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x0015C5A0 File Offset: 0x0015A7A0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO.o00o.);
			RadioButton oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..CheckedChanged -= value;
			}
			this.Oo.0_. = A_0;
			oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..CheckedChanged += value;
			}
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x0015C5E3 File Offset: 0x0015A7E3
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo.oo__.;
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x0015C5EC File Offset: 0x0015A7EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO.o00o.);
			RadioButton oo.oo__. = this.Oo.oo__.;
			if (oo.oo__. != null)
			{
				oo.oo__..CheckedChanged -= value;
			}
			this.Oo.oo__. = A_0;
			oo.oo__. = this.Oo.oo__.;
			if (oo.oo__. != null)
			{
				oo.oo__..CheckedChanged += value;
			}
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x0015C62F File Offset: 0x0015A82F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO._OOO0O0oOo.;
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x0015C638 File Offset: 0x0015A838
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.oO.o00o.);
			RadioButton radioButton = this.oO._OOO0O0oOo.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.oO._OOO0O0oOo. = A_0;
			radioButton = this.oO._OOO0O0oOo.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x0015C67B File Offset: 0x0015A87B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x0015C683 File Offset: 0x0015A883
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.Oo.0_. = A_0;
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x0015C68C File Offset: 0x0015A88C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x0015C694 File Offset: 0x0015A894
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.oooo0.);
			C1Button oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..Click -= value;
			}
			this.Oo.0_. = A_0;
			oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..Click += value;
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x0015C6D7 File Offset: 0x0015A8D7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.oo__.;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x0015C6DF File Offset: 0x0015A8DF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo.oo__. = A_0;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x0015C6E8 File Offset: 0x0015A8E8
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x0015C6F0 File Offset: 0x0015A8F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.Oo.0_. = A_0;
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x0015C6F9 File Offset: 0x0015A8F9
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x0015C704 File Offset: 0x0015A904
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.oO.o00o.);
			C1CheckBox oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..CheckedChanged -= value;
			}
			this.Oo.0_. = A_0;
			oo.0_. = this.Oo.0_.;
			if (oo.0_. != null)
			{
				oo.0_..CheckedChanged += value;
			}
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x0015C747 File Offset: 0x0015A947
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO._OOO0O0oOo.;
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x0015C750 File Offset: 0x0015A950
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__0Ooo0.0Ooo.);
			C1Button c1Button = this.oO._OOO0O0oOo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO._OOO0O0oOo. = A_0;
			c1Button = this.oO._OOO0O0oOo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x0015C793 File Offset: 0x0015A993
		public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002()
		{
			base.FormClosed += this.oO.oooo0.;
			this.O00o.o0O0OO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x0015C7C8 File Offset: 0x0015A9C8
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.O_o_O0O0__Oo.O., "", true) != 0)
			{
				this.O00o.o0O0OO.().AutoResize = true;
				this.O00o.o0O0OO.().Rows.Count = 1;
				this.O00o.o0O0OO.().Cols.Count = 1;
				this.O00o.o0O0OO.().Clear(ClearFlags.All);
				if (this.oOoOo_O.O.().Checked)
				{
					if (this.O00o.o0O0OO.().Checked)
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextTab, FileFlags.IncludeFixedCells, Encoding.Default);
						this.O00o.o0O0OO.().Cols.Insert(0);
					}
					else
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextTab, FileFlags.None, Encoding.Default);
					}
				}
				else if (this.O00o.o0O0OO.().Checked)
				{
					if (this.O00o.o0O0OO.().Checked)
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextComma, FileFlags.IncludeFixedCells, Encoding.Default);
						this.O00o.o0O0OO.().Cols.Insert(0);
					}
					else
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextComma, FileFlags.None, Encoding.Default);
					}
				}
				else if (Operators.CompareString(this.O00o.o0O0OO.().Text, "", true) > 0)
				{
					this.O00o.o0O0OO.().ClipSeparators = Conversions.ToString(this.O00o.o0O0OO.().Text.ToCharArray()[0]) + "\r";
					if (this.O00o.o0O0OO.().Checked)
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextCustom, FileFlags.IncludeFixedCells, Encoding.Default);
						this.O00o.o0O0OO.().Cols.Insert(0);
					}
					else
					{
						this.O00o.o0O0OO.().LoadGrid(this.O_o_O0O0__Oo.O., FileFormatEnum.TextCustom, FileFlags.None, Encoding.Default);
					}
				}
				for (int i = this.O00o.o0O0OO.().Cols.Count - 1; i >= 1; i += -1)
				{
					string text = "";
					if (this.O00o.o0O0OO.()[0, i] != null)
					{
						text = this.O00o.o0O0OO.()[0, i].ToString();
					}
					if (O__OO0__O.oO0.o0O..Contains(text))
					{
						this.O00o.o0O0OO.().Cols.Remove(i);
					}
					else
					{
						if (Operators.CompareString(text, "", true) == 0 || !O__OO0__O.O.__.(text, true))
						{
							int num = 1;
							while (this.oO.oooo0.("第" + Conversions.ToString(num) + "列", i))
							{
								num++;
							}
							this.O00o.o0O0OO.()[0, i] = "第" + Conversions.ToString(num) + "列";
							text = "第" + Conversions.ToString(num) + "列";
						}
						this.O00o.o0O0OO.().Cols[i].Name = text;
					}
				}
				this.O00o.o0O0OO.().AutoSizeCols();
				this.O00o.o0O0OO.().Cols[0].Width = 23;
			}
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x0015CAAC File Offset: 0x0015ACAC
		private bool <<EMPTY_NAME>>(string A_0, int A_1)
		{
			int num = this.O00o.o0O0OO.().Cols.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (i != A_1 && this.O00o.o0O0OO.()[0, i] != null && Operators.CompareString(this.O00o.o0O0OO.()[0, i].ToString(), A_0, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x0015CB0D File Offset: 0x0015AD0D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO.oO0Oo0_.();
			this.O00o.o0O0OO.().ReadOnly = !this.oO.oO0Oo0_.().Checked;
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x0015CB2E File Offset: 0x0015AD2E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O00o.o0O0OO.().Text.Length > 0)
			{
				this.oO.oO0Oo0_.();
			}
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x0015CB4C File Offset: 0x0015AD4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O00o.o0O0OO.().Col >= this.O00o.o0O0OO.().Cols.Fixed)
			{
				int leftCol = this.O00o.o0O0OO.().Selection.LeftCol;
				int rightCol = this.O00o.o0O0OO.().Selection.RightCol;
				int num = leftCol;
				int num2 = rightCol;
				for (int i = num; i <= num2; i++)
				{
					this.O00o.o0O0OO.().Cols.Remove(leftCol);
				}
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x0015CBC4 File Offset: 0x0015ADC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				if (OooOOoOOo.o0oo.0O00_o.(this.O00o.o0O0OO.(), Path.GetFileNameWithoutExtension(this.O_o_O0O0__Oo.O.)))
				{
					base.DialogResult = DialogResult.OK;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x0015CC40 File Offset: 0x0015AE40
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400146D RID: 5229
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400146E RID: 5230
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400146F RID: 5231
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001470 RID: 5232
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001471 RID: 5233
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001472 RID: 5234
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001473 RID: 5235
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001474 RID: 5236
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001475 RID: 5237
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001476 RID: 5238
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001477 RID: 5239
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001478 RID: 5240
		internal string <<EMPTY_NAME>>;
	}
}
