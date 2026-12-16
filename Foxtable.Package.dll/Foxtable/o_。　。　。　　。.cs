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
	// Token: 0x02000334 RID: 820
	[DesignerGenerated]
	internal partial class o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x060030D8 RID: 12504 RVA: 0x0013C910 File Offset: 0x0013AB10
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

		// Token: 0x060030D9 RID: 12505 RVA: 0x0013C950 File Offset: 0x0013AB50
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

		// Token: 0x060030DA RID: 12506 RVA: 0x0013CF52 File Offset: 0x0013B152
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_o_O0O0__Oo.O.;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x0013CF5C File Offset: 0x0013B15C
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

		// Token: 0x060030DC RID: 12508 RVA: 0x0013CF9F File Offset: 0x0013B19F
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0013CFA8 File Offset: 0x0013B1A8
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

		// Token: 0x060030DE RID: 12510 RVA: 0x0013CFEB File Offset: 0x0013B1EB
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo.oo__.;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x0013CFF4 File Offset: 0x0013B1F4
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

		// Token: 0x060030E0 RID: 12512 RVA: 0x0013D037 File Offset: 0x0013B237
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO._OOO0O0oOo.;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x0013D040 File Offset: 0x0013B240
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

		// Token: 0x060030E2 RID: 12514 RVA: 0x0013D083 File Offset: 0x0013B283
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x0013D08B File Offset: 0x0013B28B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.Oo.0_. = A_0;
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0013D094 File Offset: 0x0013B294
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0013D09C File Offset: 0x0013B29C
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

		// Token: 0x060030E6 RID: 12518 RVA: 0x0013D0DF File Offset: 0x0013B2DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.oo__.;
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0013D0E7 File Offset: 0x0013B2E7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo.oo__. = A_0;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x0013D0F0 File Offset: 0x0013B2F0
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0013D0F8 File Offset: 0x0013B2F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.Oo.0_. = A_0;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x0013D101 File Offset: 0x0013B301
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo.0_.;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x0013D10C File Offset: 0x0013B30C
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

		// Token: 0x060030EC RID: 12524 RVA: 0x0013D14F File Offset: 0x0013B34F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO._OOO0O0oOo.;
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x0013D158 File Offset: 0x0013B358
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

		// Token: 0x060030EE RID: 12526 RVA: 0x0013D19B File Offset: 0x0013B39B
		public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002()
		{
			base.FormClosed += this.oO.oooo0.;
			this.O00o.o0O0OO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x0013D1D0 File Offset: 0x0013B3D0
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

		// Token: 0x060030F0 RID: 12528 RVA: 0x0013D4B4 File Offset: 0x0013B6B4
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

		// Token: 0x060030F1 RID: 12529 RVA: 0x0013D515 File Offset: 0x0013B715
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO.oO0Oo0_.();
			this.O00o.o0O0OO.().ReadOnly = !this.oO.oO0Oo0_.().Checked;
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x0013D536 File Offset: 0x0013B736
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O00o.o0O0OO.().Text.Length > 0)
			{
				this.oO.oO0Oo0_.();
			}
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x0013D554 File Offset: 0x0013B754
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

		// Token: 0x060030F4 RID: 12532 RVA: 0x0013D5CC File Offset: 0x0013B7CC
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

		// Token: 0x060030F5 RID: 12533 RVA: 0x0013D648 File Offset: 0x0013B848
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400139D RID: 5021
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400139E RID: 5022
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400139F RID: 5023
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013A0 RID: 5024
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013A1 RID: 5025
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013A2 RID: 5026
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040013A3 RID: 5027
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013A4 RID: 5028
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013A5 RID: 5029
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x040013A6 RID: 5030
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040013A7 RID: 5031
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013A8 RID: 5032
		internal string <<EMPTY_NAME>>;
	}
}
