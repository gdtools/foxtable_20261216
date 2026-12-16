using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002A5 RID: 677
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class jp : Form
	{
		// Token: 0x060023C8 RID: 9160 RVA: 0x000F778C File Offset: 0x000F598C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.o00OooOo_. != null)
				{
					this.O.o00OooOo_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000F77CC File Offset: 0x000F59CC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(jp));
			this.O.0oO0O0_O.(new Label());
			this.O.0oO0O0_O.(new C1TextBox());
			this.oO0.0OO0_.(new C1Button());
			this.O.0oO0O0_O.(new C1Button());
			this.O.0oO0O0_O.(new C1FlexGrid());
			this.O.0oO0O0_O.(new C1CheckBox());
			((ISupportInitialize)this.O.0oO0O0_O.()).BeginInit();
			((ISupportInitialize)this.o000o0_0.OOo.()).BeginInit();
			((ISupportInitialize)this.O00o___Oo0OO.O.()).BeginInit();
			((ISupportInitialize)this.o000o0_0.OOo.()).BeginInit();
			((ISupportInitialize)this.O.0oO0O0_O.()).BeginInit();
			base.SuspendLayout();
			this.O.0oO0O0_O.().AutoSize = true;
			this.O.0oO0O0_O.().Location = new Point(12, 14);
			this.O.0oO0O0_O.().Name = "Label1";
			this.O.0oO0O0_O.().Size = new Size(155, 12);
			this.O.0oO0O0_O.().TabIndex = 15;
			this.O.0oO0O0_O.().Text = "请选择用于生成筛选树的列:";
			this.O.0oO0O0_O.().Location = new Point(12, 35);
			this.O.0oO0O0_O.().Name = "TextBox1";
			this.O.0oO0O0_O.().ReadOnly = true;
			this.O.0oO0O0_O.().Size = new Size(494, 19);
			this.O.0oO0O0_O.().TabIndex = 14;
			this.O.0oO0O0_O.().Tag = null;
			this.o000o0_0.OOo.().Location = new Point(263, 408);
			this.o000o0_0.OOo.().Name = "Button2";
			this.o000o0_0.OOo.().Size = new Size(75, 23);
			this.o000o0_0.OOo.().TabIndex = 13;
			this.o000o0_0.OOo.().Text = "取消";
			this.o000o0_0.OOo.().UseVisualStyleBackColor = true;
			this.O00o___Oo0OO.O.().Location = new Point(182, 408);
			this.O00o___Oo0OO.O.().Name = "Button1";
			this.O00o___Oo0OO.O.().Size = new Size(75, 23);
			this.O00o___Oo0OO.O.().TabIndex = 12;
			this.O00o___Oo0OO.O.().Text = "确定";
			this.O00o___Oo0OO.O.().UseVisualStyleBackColor = true;
			this.o000o0_0.OOo.().AllowSorting = AllowSortingEnum.None;
			this.o000o0_0.OOo.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
			this.o000o0_0.OOo.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.o000o0_0.OOo.().ExtendLastCol = true;
			this.o000o0_0.OOo.().FocusRect = FocusRectEnum.None;
			this.o000o0_0.OOo.().Font = new Font("宋体", 9f);
			this.o000o0_0.OOo.().Location = new Point(12, 75);
			this.o000o0_0.OOo.().Name = "C1FlexGrid1";
			this.o000o0_0.OOo.().Rows.Count = 1;
			this.o000o0_0.OOo.().Rows.DefaultSize = 21;
			this.o000o0_0.OOo.().SelectionMode = SelectionModeEnum.Row;
			this.o000o0_0.OOo.().Size = new Size(494, 290);
			this.o000o0_0.OOo.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.o000o0_0.OOo.().TabIndex = 11;
			this.O.0oO0O0_O.().AutoSize = true;
			this.O.0oO0O0_O.().BorderStyle = BorderStyle.None;
			this.O.0oO0O0_O.().Location = new Point(12, 372);
			this.O.0oO0O0_O.().Name = "CheckBox1";
			this.O.0oO0O0_O.().Size = new Size(108, 16);
			this.O.0oO0O0_O.().TabIndex = 16;
			this.O.0oO0O0_O.().Text = "自动显示筛选树";
			this.O.0oO0O0_O.().UseVisualStyleBackColor = true;
			this.O.0oO0O0_O.().Value = null;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(520, 443);
			base.Controls.Add(this.O.0oO0O0_O.());
			base.Controls.Add(this.O.0oO0O0_O.());
			base.Controls.Add(this.O.0oO0O0_O.());
			base.Controls.Add(this.o000o0_0.OOo.());
			base.Controls.Add(this.O00o___Oo0OO.O.());
			base.Controls.Add(this.o000o0_0.OOo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..ooO..o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "筛选树";
			((ISupportInitialize)this.O.0oO0O0_O.()).EndInit();
			((ISupportInitialize)this.o000o0_0.OOo.()).EndInit();
			((ISupportInitialize)this.O00o___Oo0OO.O.()).EndInit();
			((ISupportInitialize)this.o000o0_0.OOo.()).EndInit();
			((ISupportInitialize)this.O.0oO0O0_O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000F7C86 File Offset: 0x000F5E86
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.o00OooOo_.;
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000F7C8E File Offset: 0x000F5E8E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.o00OooOo_. = A_0;
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000F7C97 File Offset: 0x000F5E97
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.o00OooOo_.;
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000F7C9F File Offset: 0x000F5E9F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.o00OooOo_. = A_0;
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000F7CA8 File Offset: 0x000F5EA8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.o00OooOo_.;
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000F7CB0 File Offset: 0x000F5EB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0O0oo_0OOO.oO.);
			C1Button o.o00OooOo_. = this.O.o00OooOo_.;
			if (o.o00OooOo_. != null)
			{
				o.o00OooOo_..Click -= value;
			}
			this.O.o00OooOo_. = A_0;
			o.o00OooOo_. = this.O.o00OooOo_.;
			if (o.o00OooOo_. != null)
			{
				o.o00OooOo_..Click += value;
			}
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000F7CF3 File Offset: 0x000F5EF3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0.o0.;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000F7CFC File Offset: 0x000F5EFC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O00o___Oo0OO.O.);
			C1Button c1Button = this.oo0.o0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0.o0. = A_0;
			c1Button = this.oo0.o0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000F7D3F File Offset: 0x000F5F3F
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O.o00OooOo_.;
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000F7D48 File Offset: 0x000F5F48
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.O00o___Oo0OO.O.);
			RowColEventHandler value2 = new RowColEventHandler(this.o000o0_0.OOo.);
			C1FlexGrid o.o00OooOo_. = this.O.o00OooOo_.;
			if (o.o00OooOo_. != null)
			{
				o.o00OooOo_..AfterEdit -= value;
				o.o00OooOo_..BeforeEdit -= value2;
			}
			this.O.o00OooOo_. = A_0;
			o.o00OooOo_. = this.O.o00OooOo_.;
			if (o.o00OooOo_. != null)
			{
				o.o00OooOo_..AfterEdit += value;
				o.o00OooOo_..BeforeEdit += value2;
			}
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000F7DA6 File Offset: 0x000F5FA6
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.o00OooOo_.;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000F7DAE File Offset: 0x000F5FAE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.o00OooOo_. = A_0;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000F7DB8 File Offset: 0x000F5FB8
		public jp(Table A_0)
		{
			base.FormClosed += this.o000o0_0.OOo.;
			base.Activated += this.o000o0_0.OOo.;
			this.O.o00OooOo_. = new Dictionary<string, string>();
			int num2;
			int num5;
			object obj;
			try
			{
				IL_35:
				int num = 1;
				this.O.0oO0O0_O.();
				IL_3D:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_54:
				num = 3;
				C1FlexGrid c1FlexGrid = this.o000o0_0.OOo.();
				IL_5D:
				num = 4;
				c1FlexGrid.Styles.SelectedColumnHeader.Clear();
				IL_6F:
				num = 5;
				c1FlexGrid.Styles.Alternate.Clear();
				IL_81:
				num = 6;
				c1FlexGrid.FocusRect = FocusRectEnum.None;
				IL_8A:
				num = 7;
				c1FlexGrid.AllowSorting = AllowSortingEnum.None;
				IL_93:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_9A:
				num = 9;
				this.O.o00OooOo_. = A_0;
				IL_A4:
				num = 10;
				string[] array = new string[0];
				IL_AF:
				num = 11;
				if (Operators.CompareString(A_0.o_OO_o0O0.00__., "", true) <= 0)
				{
					goto IL_E1;
				}
				IL_C6:
				num = 12;
				array = A_0.o_OO_o0O0.00__..Split(new char[]
				{
					'|'
				});
				IL_E1:
				num = 13;
				string text = "";
				IL_EB:
				num = 14;
				IEnumerator<Col> enumerator = A_0.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_109:
					num = 15;
					if (!this.O.o00OooOo_..ContainsKey(col.Caption))
					{
						IL_120:
						num = 16;
						this.O.o00OooOo_..Add(col.Caption, col.Name);
						IL_13C:
						num = 17;
						this.o000o0_0.OOo.().AddItem(col.Caption);
					}
					else
					{
						IL_154:
						num = 19;
						if (!this.O.o00OooOo_..ContainsKey(col.Name))
						{
							IL_16B:
							num = 20;
							this.O.o00OooOo_..Add(col.Name, col.Name);
							IL_187:
							num = 21;
							this.o000o0_0.OOo.().AddItem(col.Name);
						}
					}
					IL_19D:
					num = 22;
					int row = this.o000o0_0.OOo.().Rows.Count - 1;
					IL_1B4:
					num = 23;
					this.o000o0_0.OOo.().SetCellCheck(row, 0, CheckEnum.Unchecked);
					IL_1C6:
					num = 24;
					int num3 = array.Length - 1;
					for (int i = 0; i <= num3; i++)
					{
						IL_1D9:
						num = 25;
						if (Operators.CompareString(array[i], col.Name, true) == 0 || array[i].StartsWith(col.Name + " ", StringComparison.CurrentCultureIgnoreCase))
						{
							IL_211:
							num = 26;
							this.o000o0_0.OOo.().SetCellCheck(row, 0, CheckEnum.Checked);
							IL_223:
							num = 27;
							if (col.IsDate())
							{
								IL_232:
								num = 28;
								if (array[i].EndsWith("Y", StringComparison.CurrentCultureIgnoreCase))
								{
									IL_247:
									num = 29;
									this.o000o0_0.OOo.()[row, 1] = true;
								}
								IL_25E:
								num = 30;
								if (array[i].EndsWith("YQ", StringComparison.CurrentCultureIgnoreCase))
								{
									IL_273:
									num = 31;
									this.o000o0_0.OOo.()[row, 2] = true;
								}
								IL_28A:
								num = 32;
								if (array[i].EndsWith("YM", StringComparison.CurrentCultureIgnoreCase))
								{
									IL_29F:
									num = 33;
									this.o000o0_0.OOo.()[row, 3] = true;
								}
								IL_2B6:
								num = 34;
								if (array[i].EndsWith("YW", StringComparison.CurrentCultureIgnoreCase))
								{
									IL_2CB:
									num = 35;
									this.o000o0_0.OOo.()[row, 4] = true;
								}
								IL_2E2:
								num = 36;
								if (array[i].EndsWith("YMD", StringComparison.CurrentCultureIgnoreCase))
								{
									IL_2F7:
									num = 37;
									this.o000o0_0.OOo.()[row, 5] = true;
								}
							}
						}
						IL_30E:
						num = 38;
					}
					IL_320:
					num = 39;
				}
				IL_32F:
				num = 40;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_33D:
				num = 41;
				foreach (string text2 in array)
				{
					IL_353:
					num = 42;
					string[] array3 = text2.Split(new char[]
					{
						' '
					});
					IL_36A:
					num = 43;
					if (A_0.Cols.Contains(array3[0]))
					{
						IL_381:
						num = 44;
						Dictionary<string, string>.KeyCollection.Enumerator enumerator2 = this.O.o00OooOo_..Keys.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							string text3 = enumerator2.Current;
							IL_3A1:
							num = 45;
							if (Operators.CompareString(this.O.o00OooOo_.[text3], array3[0], true) == 0)
							{
								IL_3BD:
								num = 46;
								text += text3;
								break;
							}
							IL_3CD:
							num = 48;
						}
						IL_3D9:
						num = 49;
						((IDisposable)enumerator2).Dispose();
						IL_3E9:
						num = 50;
						if (array3.Length == 2)
						{
							IL_3F3:
							num = 51;
							text = text + " " + array3[1];
						}
						IL_408:
						num = 52;
						text += "|";
					}
					IL_419:
					num = 53;
				}
				IL_42D:
				num = 54;
				this.O.0oO0O0_O.().Value = text.Trim(new char[]
				{
					'|'
				});
				IL_44D:
				num = 55;
				this.O.0oO0O0_O.().Checked = this.O.o00OooOo_..oO0_o.OOooo.;
				IL_466:
				goto IL_598;
				IL_46B:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_559:
				goto IL_58D;
				IL_55B:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_56B:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_55B;
			}
			IL_58D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_598:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000F8384 File Offset: 0x000F6584
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			int num;
			int num8;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.Col != 0)
				{
					goto IL_F3;
				}
				IL_14:
				num2 = 3;
				string a_ = this.O.o00OooOo_.[this.o000o0_0.OOo.().Rows[A_1.Row][0].ToString()];
				IL_44:
				num2 = 4;
				if (!this.O.o00OooOo_..Cols[a_].IsDate())
				{
					goto IL_F3;
				}
				IL_62:
				num2 = 5;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 0) != CheckEnum.Unchecked)
				{
					goto IL_A3;
				}
				IL_79:
				num2 = 6;
				int num3 = 1;
				do
				{
					IL_7E:
					num2 = 7;
					this.o000o0_0.OOo.().SetCellCheck(A_1.Row, num3, CheckEnum.Unchecked);
					IL_94:
					num2 = 8;
					num3++;
				}
				while (num3 <= 5);
				goto IL_F3;
				IL_A3:
				num2 = 10;
				int num4 = 1;
				bool flag;
				do
				{
					IL_A9:
					num2 = 11;
					if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, num4) == CheckEnum.Checked)
					{
						IL_C2:
						num2 = 12;
						flag = true;
					}
					IL_C8:
					num2 = 13;
					num4++;
				}
				while (num4 <= 5);
				IL_D6:
				num2 = 14;
				if (flag)
				{
					goto IL_F3;
				}
				IL_DD:
				num2 = 15;
				this.o000o0_0.OOo.().SetCellCheck(A_1.Row, 3, CheckEnum.Checked);
				IL_F3:
				num2 = 16;
				if (A_1.Col < 1 || A_1.Col > 5)
				{
					goto IL_15D;
				}
				IL_108:
				num2 = 17;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, A_1.Col) != CheckEnum.Checked)
				{
					goto IL_15D;
				}
				IL_125:
				num2 = 18;
				int num5 = 1;
				do
				{
					IL_12B:
					num2 = 19;
					if (A_1.Col != num5)
					{
						IL_138:
						num2 = 20;
						this.o000o0_0.OOo.().SetCellCheck(A_1.Row, num5, CheckEnum.Unchecked);
					}
					IL_14F:
					num2 = 21;
					num5++;
				}
				while (num5 <= 5);
				IL_15D:
				num2 = 22;
				string text = this.o000o0_0.OOo.().Rows[A_1.Row][0].ToString();
				IL_182:
				num2 = 23;
				List<string> list = new List<string>();
				IL_18C:
				num2 = 24;
				string item = text;
				IL_192:
				num2 = 25;
				if (Operators.CompareString(this.O.0oO0O0_O.().Text, "", true) <= 0)
				{
					goto IL_1D3;
				}
				IL_1AE:
				num2 = 26;
				list.AddRange(this.O.0oO0O0_O.().Text.Split(new char[]
				{
					'|'
				}));
				IL_1D3:
				num2 = 27;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 1) != CheckEnum.Checked)
				{
					goto IL_200;
				}
				IL_1EB:
				num2 = 28;
				item = text + " Y";
				goto IL_2A6;
				IL_200:
				num2 = 30;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 2) != CheckEnum.Checked)
				{
					goto IL_22A;
				}
				IL_218:
				num2 = 31;
				item = text + " YQ";
				goto IL_2A6;
				IL_22A:
				num2 = 33;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 3) != CheckEnum.Checked)
				{
					goto IL_254;
				}
				IL_242:
				num2 = 34;
				item = text + " YM";
				goto IL_2A6;
				IL_254:
				num2 = 36;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 4) != CheckEnum.Checked)
				{
					goto IL_27E;
				}
				IL_26C:
				num2 = 37;
				item = text + " YW";
				goto IL_2A6;
				IL_27E:
				num2 = 39;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 5) != CheckEnum.Checked)
				{
					goto IL_2A6;
				}
				IL_296:
				num2 = 40;
				item = text + " YMD";
				IL_2A6:
				num2 = 41;
				if (A_1.Col != 0)
				{
					goto IL_345;
				}
				IL_2B4:
				num2 = 42;
				List<string>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					IL_2CB:
					num2 = 43;
					if (Operators.CompareString(text2, text, true) == 0 || text2.StartsWith(text + " ", StringComparison.CurrentCultureIgnoreCase))
					{
						IL_2EE:
						num2 = 44;
						list.Remove(text2);
						break;
					}
					IL_2FD:
					num2 = 46;
				}
				IL_309:
				num2 = 47;
				((IDisposable)enumerator).Dispose();
				IL_319:
				num2 = 48;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 0) != CheckEnum.Checked)
				{
					goto IL_3CB;
				}
				IL_334:
				num2 = 49;
				list.Add(item);
				goto IL_3CB;
				IL_345:
				num2 = 51;
				if (this.o000o0_0.OOo.().GetCellCheck(A_1.Row, 0) != CheckEnum.Checked)
				{
					goto IL_3CB;
				}
				IL_35D:
				num2 = 52;
				int num6 = list.Count - 1;
				for (int i = 0; i <= num6; i++)
				{
					IL_370:
					num2 = 53;
					if (Operators.CompareString(list[i], text, true) == 0 || list[i].StartsWith(text + " "))
					{
						IL_3A0:
						num2 = 54;
						list.RemoveAt(i);
						IL_3AC:
						num2 = 55;
						list.Insert(i, item);
						break;
					}
					IL_3BC:
					num2 = 57;
				}
				IL_3CB:
				num2 = 58;
				this.O.0oO0O0_O.().Value = string.Join("|", list.ToArray());
				IL_3EA:
				goto IL_528;
				IL_3EF:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_4E9:
				goto IL_51D;
				IL_4EB:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4FB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4EB;
			}
			IL_51D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_528:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000F88E0 File Offset: 0x000F6AE0
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col > 0)
			{
				string a_ = this.O.o00OooOo_.[this.o000o0_0.OOo.().Rows[A_1.Row][0].ToString()];
				A_1.Cancel = !this.O.o00OooOo_..Cols[a_].IsDate();
			}
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000F8942 File Offset: 0x000F6B42
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000F894C File Offset: 0x000F6B4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(this.O.0oO0O0_O.().Text.Trim(), "", true) != 0)
				{
					goto IL_4A;
				}
				IL_26:
				num2 = 3;
				this.O.o00OooOo_..o_OO_o0O0.00__. = "";
				IL_38:
				num2 = 4;
				this.O.o00OooOo_..CloseFilterTree();
				goto IL_1BD;
				IL_4A:
				num2 = 6;
				string[] array = this.O.0oO0O0_O.().Text.Trim().Split(new char[]
				{
					'|'
				});
				IL_6D:
				num2 = 7;
				List<string> list = new List<string>();
				IL_76:
				num2 = 8;
				foreach (string text in array)
				{
					IL_8A:
					num2 = 9;
					if (!this.O.o00OooOo_..ContainsKey(text))
					{
						IL_9C:
						num2 = 10;
						string[] array3 = text.Split(new char[]
						{
							' '
						});
						IL_B3:
						num2 = 11;
						text = this.O.o00OooOo_.[array3[0]];
						IL_C7:
						num2 = 12;
						if (array3.Length == 2)
						{
							IL_D1:
							num2 = 13;
							text = text + " " + array3[1];
						}
						IL_E6:
						num2 = 14;
						list.Add(text);
					}
					else
					{
						IL_F4:
						num2 = 16;
						list.Add(this.O.o00OooOo_.[text]);
					}
					IL_10B:
					num2 = 17;
				}
				IL_11F:
				num2 = 18;
				if (list.Count != 0)
				{
					goto IL_140;
				}
				IL_12B:
				num2 = 19;
				this.O.o00OooOo_..o_OO_o0O0.00__. = "";
				goto IL_15F;
				IL_140:
				num2 = 21;
				this.O.o00OooOo_..o_OO_o0O0.00__. = string.Join("|", list.ToArray());
				IL_15F:
				num2 = 22;
				if (Operators.CompareString(this.O.o00OooOo_..o_OO_o0O0.00__., "", true) != 0)
				{
					goto IL_18A;
				}
				IL_17A:
				num2 = 23;
				this.O.o00OooOo_..CloseFilterTree();
				goto IL_1BD;
				IL_18A:
				num2 = 25;
				this.O.o00OooOo_..OpenFilterTree(this.O.o00OooOo_..o_OO_o0O0.00__., 0);
				IL_1A4:
				num2 = 26;
				this.O.o00OooOo_..oO0_o.OOooo. = this.O.0oO0O0_O.().Checked;
				IL_1BD:
				num2 = 27;
				base.Close();
				IL_1C6:
				num2 = 28;
				Application.DoEvents();
				IL_1CE:
				num2 = 29;
				this.O.o00OooOo_..NeedSaveSetting = true;
				IL_1DD:
				num2 = 30;
				this.O.o00OooOo_..O.O0_00o.(true);
				IL_1EC:
				num2 = 31;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				IL_209:
				goto IL_2DB;
				IL_20E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_29C:
				goto IL_2D0;
				IL_29E:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2AE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_29E;
			}
			IL_2D0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2DB:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000F8C58 File Offset: 0x000F6E58
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000F8C6C File Offset: 0x000F6E6C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.o000o0_0.OOo.();
			if (c1FlexGrid.BottomRow < c1FlexGrid.Rows.Count - 1)
			{
				c1FlexGrid.Cols[0].Width = c1FlexGrid.Cols[0].Width - SystemInformation.VerticalScrollBarWidth;
			}
		}

		// Token: 0x04000ED0 RID: 3792
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000ED1 RID: 3793
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000ED2 RID: 3794
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000ED3 RID: 3795
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000ED4 RID: 3796
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000ED5 RID: 3797
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000ED6 RID: 3798
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000ED7 RID: 3799
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000ED8 RID: 3800
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
