using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000362 RID: 866
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3002\u3000\u3000 : Form
	{
		// Token: 0x06003607 RID: 13831 RVA: 0x0016CC5C File Offset: 0x0016AE5C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0_Oo0.o_00_0_. != null)
				{
					this.o0_Oo0.o_00_0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x0016CC9C File Offset: 0x0016AE9C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0Oo.o_.(new CheckedListBox());
			this.o.0__.(new Label());
			this.O0Oo.o_.(new C1CheckBox());
			this.O0Oo.o_.(new C1Button());
			this.o.0__.(new C1Button());
			this.O0Oo.o_.(new Label());
			this.o.0__.(new RadioButton());
			this.o._0Oo0o.(new RadioButton());
			this.O0Oo.o_.(new C1TextBox());
			((ISupportInitialize)this.o._0Oo0o.()).BeginInit();
			((ISupportInitialize)this.o._0Oo0o.()).BeginInit();
			((ISupportInitialize)this.o_o_O0_o.0_000.()).BeginInit();
			((ISupportInitialize)this.o._0Oo0o.()).BeginInit();
			base.SuspendLayout();
			this.o._0Oo0o.().CheckOnClick = true;
			this.o._0Oo0o.().FormattingEnabled = true;
			this.o._0Oo0o.().Location = new Point(16, 102);
			this.o._0Oo0o.().Margin = new Padding(4, 4, 4, 4);
			this.o._0Oo0o.().Name = "CheckedListBox1";
			this.o._0Oo0o.().Size = new Size(416, 224);
			this.o._0Oo0o.().TabIndex = 4;
			this.o._0Oo0o.().AutoSize = true;
			this.o._0Oo0o.().Location = new Point(16, 75);
			this.o._0Oo0o.().Margin = new Padding(4, 0, 4, 0);
			this.o._0Oo0o.().Name = "Label1";
			this.o._0Oo0o.().Size = new Size(180, 15);
			this.o._0Oo0o.().TabIndex = 3;
			this.o._0Oo0o.().Text = "根据以下列内容调整高度:";
			this.o._0Oo0o.().AutoSize = true;
			this.o._0Oo0o.().BorderStyle = BorderStyle.None;
			this.o._0Oo0o.().Checked = true;
			this.o._0Oo0o.().CheckState = CheckState.Checked;
			this.o._0Oo0o.().Location = new Point(16, 335);
			this.o._0Oo0o.().Margin = new Padding(4, 4, 4, 4);
			this.o._0Oo0o.().Name = "chkSameHeight";
			this.o._0Oo0o.().Size = new Size(89, 19);
			this.o._0Oo0o.().TabIndex = 5;
			this.o._0Oo0o.().Text = "相等行高";
			this.o._0Oo0o.().UseVisualStyleBackColor = true;
			this.o._0Oo0o.().Value = true;
			this.o._0Oo0o.().DialogResult = DialogResult.OK;
			this.o._0Oo0o.().Location = new Point(121, 400);
			this.o._0Oo0o.().Margin = new Padding(4, 4, 4, 4);
			this.o._0Oo0o.().Name = "btnOK";
			this.o._0Oo0o.().Size = new Size(100, 29);
			this.o._0Oo0o.().TabIndex = 7;
			this.o._0Oo0o.().Text = "确定";
			this.o._0Oo0o.().UseVisualStyleBackColor = true;
			this.o_o_O0_o.0_000.().DialogResult = DialogResult.Cancel;
			this.o_o_O0_o.0_000.().Location = new Point(229, 400);
			this.o_o_O0_o.0_000.().Margin = new Padding(4, 4, 4, 4);
			this.o_o_O0_o.0_000.().Name = "Button2";
			this.o_o_O0_o.0_000.().Size = new Size(100, 29);
			this.o_o_O0_o.0_000.().TabIndex = 8;
			this.o_o_O0_o.0_000.().Text = "取消";
			this.o_o_O0_o.0_000.().UseVisualStyleBackColor = true;
			this.o_o_O0_o.0_000.().AutoSize = true;
			this.o_o_O0_o.0_000.().Location = new Point(16, 359);
			this.o_o_O0_o.0_000.().Margin = new Padding(4, 0, 4, 0);
			this.o_o_O0_o.0_000.().Name = "Label2";
			this.o_o_O0_o.0_000.().Size = new Size(397, 15);
			this.o_o_O0_o.0_000.().TabIndex = 6;
			this.o_o_O0_o.0_000.().Text = "提示：如果未选择特定列，将根据所有列的内容调整行高。";
			this.o._0Oo0o.().AutoSize = true;
			this.o._0Oo0o.().Checked = true;
			this.o._0Oo0o.().Location = new Point(16, 18);
			this.o._0Oo0o.().Margin = new Padding(4, 4, 4, 4);
			this.o._0Oo0o.().Name = "EnterRowHeight";
			this.o._0Oo0o.().Size = new Size(88, 19);
			this.o._0Oo0o.().TabIndex = 0;
			this.o._0Oo0o.().TabStop = true;
			this.o._0Oo0o.().Text = "指定行高";
			this.o._0Oo0o.().UseVisualStyleBackColor = true;
			this.O_O.o.().AutoSize = true;
			this.O_O.o.().Location = new Point(16, 49);
			this.O_O.o.().Margin = new Padding(4, 4, 4, 4);
			this.O_O.o.().Name = "AutoRowHeight";
			this.O_O.o.().Size = new Size(118, 19);
			this.O_O.o.().TabIndex = 2;
			this.O_O.o.().Text = "自动调整行高";
			this.O_O.o.().UseVisualStyleBackColor = true;
			this.o._0Oo0o.().DataType = typeof(int);
			this.o._0Oo0o.().Location = new Point(121, 15);
			this.o._0Oo0o.().Margin = new Padding(4, 4, 4, 4);
			this.o._0Oo0o.().Name = "txtRowHeight";
			this.o._0Oo0o.().Size = new Size(133, 23);
			this.o._0Oo0o.().TabIndex = 1;
			this.o._0Oo0o.().Tag = null;
			base.AutoScaleDimensions = new SizeF(8f, 15f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(451, 445);
			base.Controls.Add(this.o._0Oo0o.());
			base.Controls.Add(this.O_O.o.());
			base.Controls.Add(this.o._0Oo0o.());
			base.Controls.Add(this.o_o_O0_o.0_000.());
			base.Controls.Add(this.o_o_O0_o.0_000.());
			base.Controls.Add(this.o._0Oo0o.());
			base.Controls.Add(this.o._0Oo0o.());
			base.Controls.Add(this.o._0Oo0o.());
			base.Controls.Add(this.o._0Oo0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Oll.lo.1.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "行高";
			((ISupportInitialize)this.o._0Oo0o.()).EndInit();
			((ISupportInitialize)this.o._0Oo0o.()).EndInit();
			((ISupportInitialize)this.o_o_O0_o.0_000.()).EndInit();
			((ISupportInitialize)this.o._0Oo0o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x0016D345 File Offset: 0x0016B545
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.o0_Oo0.o_00_0_.;
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x0016D350 File Offset: 0x0016B550
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.oOo0O.OO.);
			CheckedListBox checkedListBox = this.o0_Oo0.o_00_0_.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck -= value;
			}
			this.o0_Oo0.o_00_0_. = A_0;
			checkedListBox = this.o0_Oo0.o_00_0_.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck += value;
			}
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x0016D393 File Offset: 0x0016B593
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0_Oo0.o_00_0_.;
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x0016D39B File Offset: 0x0016B59B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0_Oo0.o_00_0_. = A_0;
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x0016D3A4 File Offset: 0x0016B5A4
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o0_Oo0.o_00_0_.;
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x0016D3AC File Offset: 0x0016B5AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o0_Oo0.o_00_0_. = A_0;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x0016D3B5 File Offset: 0x0016B5B5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0Oo.o_.;
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x0016D3C0 File Offset: 0x0016B5C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOo0O.OO.);
			C1Button o0Oo.o_. = this.O0Oo.o_.;
			if (o0Oo.o_. != null)
			{
				o0Oo.o_..Click -= value;
			}
			this.O0Oo.o_. = A_0;
			o0Oo.o_. = this.O0Oo.o_.;
			if (o0Oo.o_. != null)
			{
				o0Oo.o_..Click += value;
			}
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x0016D403 File Offset: 0x0016B603
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_o.0O.;
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x0016D40B File Offset: 0x0016B60B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo_o.0O. = A_0;
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x0016D414 File Offset: 0x0016B614
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_o.0O.;
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x0016D41C File Offset: 0x0016B61C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_o.0O. = A_0;
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x0016D425 File Offset: 0x0016B625
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0_Oo0.o_00_0_.;
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x0016D42D File Offset: 0x0016B62D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0_Oo0.o_00_0_. = A_0;
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x0016D436 File Offset: 0x0016B636
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o.0__.;
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x0016D43E File Offset: 0x0016B63E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o.0__. = A_0;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x0016D447 File Offset: 0x0016B647
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0_Oo0.o_00_0_.;
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x0016D44F File Offset: 0x0016B64F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0_Oo0.o_00_0_. = A_0;
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x0016D458 File Offset: 0x0016B658
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int @fixed = this.o0_Oo0.o_00_0_..Cols.Fixed;
			int num = this.o0_Oo0.o_00_0_..Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				this.o._0Oo0o.().Items.Add(this.o0_Oo0.o_00_0_..Cols[i].Name);
			}
			this.o._0Oo0o.().Value = this.o0_Oo0.o_00_0_..Rows.DefaultSize.ToString();
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x0016D4E0 File Offset: 0x0016B6E0
		public O\u3002\u3000\u3002\u3002\u3000\u3000(Table A_0)
		{
			base.Load += this.O_O.o.;
			base.FormClosed += this.oOo0O.OO.;
			this.o._0Oo0o.();
			this.o0_Oo0.o_00_0_. = A_0;
			this.o0_Oo0.o_00_0_. = A_0.foxGrid;
			this.o._0Oo0o.().Checked = !A_0.AllowResizeSingleRow;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x0016D55C File Offset: 0x0016B75C
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			if (A_1.NewValue == CheckState.Checked)
			{
				int num = this.o._0Oo0o.().Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (i != A_1.Index)
					{
						this.o._0Oo0o.().SetItemChecked(i, false);
					}
				}
			}
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x0016D5A8 File Offset: 0x0016B7A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!this.O_O.o.().Checked)
				{
					goto IL_1D7;
				}
				IL_19:
				num2 = 3;
				int num3 = this.o._0Oo0o.().Items.Count - 1;
				int index;
				for (int i = 0; i <= num3; i++)
				{
					IL_34:
					num2 = 4;
					if (this.o._0Oo0o.().GetItemChecked(i))
					{
						IL_45:
						num2 = 5;
						index = this.o0_Oo0.o_00_0_..Cols[this.o._0Oo0o.().Items[i].ToString()].Index;
					}
					IL_74:
					num2 = 6;
				}
				IL_82:
				num2 = 7;
				C1FlexGrid c1FlexGrid = this.o0_Oo0.o_00_0_.;
				IL_8C:
				num2 = 8;
				c1FlexGrid.BeginUpdate();
				IL_95:
				num2 = 9;
				c1FlexGrid.Rows.DefaultSize = c1FlexGrid.Font.Height + 4;
				IL_B2:
				num2 = 10;
				if (index <= 0)
				{
					goto IL_12B;
				}
				IL_B9:
				num2 = 11;
				if (!this.o._0Oo0o.().Checked)
				{
					goto IL_FA;
				}
				IL_C9:
				num2 = 12;
				this.o0_Oo0.o_00_0_..AutoSizeRows(c1FlexGrid.Rows.Fixed, index, c1FlexGrid.Rows.Count - 1, index, 2, AutoSizeFlags.SameSize | AutoSizeFlags.IgnoreHidden | AutoSizeFlags.IgnoreMerged);
				goto IL_1C5;
				IL_FA:
				num2 = 14;
				this.o0_Oo0.o_00_0_..AutoSizeRows(c1FlexGrid.Rows.Fixed, index, c1FlexGrid.Rows.Count - 1, index, 2, AutoSizeFlags.IgnoreHidden | AutoSizeFlags.IgnoreMerged);
				goto IL_1C5;
				IL_12B:
				num2 = 16;
				if (!this.o._0Oo0o.().Checked)
				{
					goto IL_181;
				}
				IL_13B:
				num2 = 17;
				this.o0_Oo0.o_00_0_..AutoSizeRows(c1FlexGrid.Rows.Fixed, c1FlexGrid.Cols.Fixed, c1FlexGrid.Rows.Count - 1, c1FlexGrid.Cols.Count - 1, 2, AutoSizeFlags.SameSize | AutoSizeFlags.IgnoreHidden | AutoSizeFlags.IgnoreMerged);
				goto IL_1C5;
				IL_181:
				num2 = 19;
				this.o0_Oo0.o_00_0_..AutoSizeRows(c1FlexGrid.Rows.Fixed, c1FlexGrid.Cols.Fixed, c1FlexGrid.Rows.Count - 1, c1FlexGrid.Cols.Count - 1, 2, AutoSizeFlags.IgnoreHidden | AutoSizeFlags.IgnoreMerged);
				IL_1C5:
				num2 = 20;
				c1FlexGrid.EndUpdate();
				IL_1CF:
				c1FlexGrid = null;
				goto IL_34E;
				IL_1D7:
				num2 = 23;
				if ((int)Math.Round(Conversion.Val(this.o._0Oo0o.().Text)) <= 0)
				{
					goto IL_34E;
				}
				IL_1F6:
				num2 = 24;
				if (this.o0_Oo0.o_00_0_..Rows.Fixed >= this.o0_Oo0.o_00_0_..Rows.Count)
				{
					goto IL_26E;
				}
				IL_21B:
				num2 = 25;
				this.o0_Oo0.o_00_0_..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o0O_0(this.o0_Oo0.o_00_0_., this.o0_Oo0.o_00_0_..Rows.Fixed, this.o0_Oo0.o_00_0_..Rows[this.o0_Oo0.o_00_0_..Rows.Fixed].Height));
				IL_26E:
				num2 = 26;
				C1FlexGrid c1FlexGrid2 = this.o0_Oo0.o_00_0_.;
				IL_279:
				num2 = 27;
				c1FlexGrid2.BeginUpdate();
				IL_283:
				num2 = 28;
				int num4 = c1FlexGrid2.Rows.Fixed - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_29B:
					num2 = 29;
					c1FlexGrid2.Rows[j].Height = c1FlexGrid2.Rows[j].HeightDisplay;
					IL_2C4:
					num2 = 30;
				}
				IL_2D3:
				num2 = 31;
				c1FlexGrid2.Rows.DefaultSize = (int)Math.Round(Conversion.Val(this.o._0Oo0o.().Text));
				IL_2F8:
				num2 = 32;
				int @fixed = c1FlexGrid2.Rows.Fixed;
				int num5 = c1FlexGrid2.Rows.Count - 1;
				for (int k = @fixed; k <= num5; k++)
				{
					IL_31B:
					num2 = 33;
					c1FlexGrid2.Rows[k].Height = -1;
					IL_332:
					num2 = 34;
				}
				IL_341:
				num2 = 35;
				c1FlexGrid2.EndUpdate();
				IL_34B:
				c1FlexGrid2 = null;
				IL_34E:
				goto IL_434;
				IL_353:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_3F5:
				goto IL_429;
				IL_3F7:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_407:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3F7;
			}
			IL_429:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_434:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x0016DA10 File Offset: 0x0016BC10
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001639 RID: 5689
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400163A RID: 5690
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x0400163B RID: 5691
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400163C RID: 5692
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400163D RID: 5693
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400163E RID: 5694
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400163F RID: 5695
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001640 RID: 5696
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001641 RID: 5697
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001642 RID: 5698
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001643 RID: 5699
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001644 RID: 5700
		private Table <<EMPTY_NAME>>;
	}
}
