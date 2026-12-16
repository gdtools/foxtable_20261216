using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000389 RID: 905
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003A14 RID: 14868 RVA: 0x00191F28 File Offset: 0x00190128
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO0.__OOO. != null)
				{
					this.oO0.__OOO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x00191F68 File Offset: 0x00190168
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(o\u3002\u3002\u3002\u3000\u3002\u3000));
			this.O0O_0o.0o0O.(new C1FlexGrid());
			this.oo0OOO._.(new C1Button());
			this.o0.0o.(new C1Button());
			this.ooO00.o_O.(new C1Button());
			this.O0_O0O.oO_00O.(new C1Button());
			this.o.00o_o_.(new C1Button());
			this.o0oo__O00._.(new C1Button());
			this.O.____.(new C1Button());
			this.oo.o_o_o0O.(new C1Button());
			((ISupportInitialize)this.oo00_O.00Oo_.()).BeginInit();
			((ISupportInitialize)this.ooo_.0.()).BeginInit();
			((ISupportInitialize)this.OO0._Oo_oO__.()).BeginInit();
			((ISupportInitialize)this.oO0_0_.oo__.()).BeginInit();
			((ISupportInitialize)this.oo00_O.00Oo_.()).BeginInit();
			((ISupportInitialize)this.oO0o.0O_0_OO.()).BeginInit();
			((ISupportInitialize)this.o_oo_O.0Oo_o0O.()).BeginInit();
			((ISupportInitialize)this.o0OO0O__._O00.()).BeginInit();
			((ISupportInitialize)this.O.o0oO.()).BeginInit();
			base.SuspendLayout();
			this.oo00_O.00Oo_.().AllowDragging = AllowDraggingEnum.None;
			this.oo00_O.00Oo_.().AllowEditing = false;
			this.oo00_O.00Oo_.().AllowSorting = AllowSortingEnum.None;
			this.oo00_O.00Oo_.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oo00_O.00Oo_.().ColumnInfo = "5,0,0,30,0,100,Columns:0{Width:139;Caption:\"列名\";Style:\"ImageAlign:RightCenter;\";}\t1{Width:74;Caption:\"类型\";}\t2{Width:34;Caption:\"长度\";}\t3{Width:261;Caption:\"标题\";}\t4{Width:85;Caption:\"表达式\";}\t";
			this.oo00_O.00Oo_.().DrawMode = DrawModeEnum.OwnerDraw;
			this.oo00_O.00Oo_.().ExtendLastCol = true;
			this.oo00_O.00Oo_.().Font = new Font("宋体", 9f);
			this.oo00_O.00Oo_.().Location = new Point(11, 12);
			this.oo00_O.00Oo_.().Name = "C1FlexGrid1";
			this.oo00_O.00Oo_.().Rows.Count = 1;
			this.oo00_O.00Oo_.().Rows.DefaultSize = 20;
			this.oo00_O.00Oo_.().SelectionMode = SelectionModeEnum.Row;
			this.oo00_O.00Oo_.().Size = new Size(793, 433);
			this.oo00_O.00Oo_.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.oo00_O.00Oo_.().TabIndex = 0;
			this.ooo_.0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.ooo_.0.().Location = new Point(12, 451);
			this.ooo_.0.().Name = "btnAdd";
			this.ooo_.0.().Size = new Size(75, 23);
			this.ooo_.0.().TabIndex = 1;
			this.ooo_.0.().Text = "增加数据列";
			this.ooo_.0.().UseVisualStyleBackColor = true;
			this.OO0._Oo_oO__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OO0._Oo_oO__.().Location = new Point(184, 451);
			this.OO0._Oo_oO__.().Name = "btnDelete";
			this.OO0._Oo_oO__.().Size = new Size(75, 23);
			this.OO0._Oo_oO__.().TabIndex = 5;
			this.OO0._Oo_oO__.().Text = "删除列";
			this.OO0._Oo_oO__.().UseVisualStyleBackColor = true;
			this.oO0_0_.oo__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO0_0_.oo__.().Location = new Point(265, 451);
			this.oO0_0_.oo__.().Name = "btnRename";
			this.oO0_0_.oo__.().Size = new Size(75, 23);
			this.oO0_0_.oo__.().TabIndex = 6;
			this.oO0_0_.oo__.().Text = "更改列";
			this.oO0_0_.oo__.().UseVisualStyleBackColor = true;
			this.oo00_O.00Oo_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oo00_O.00Oo_.().Location = new Point(93, 451);
			this.oo00_O.00Oo_.().Name = "Button1";
			this.oo00_O.00Oo_.().Size = new Size(85, 23);
			this.oo00_O.00Oo_.().TabIndex = 2;
			this.oo00_O.00Oo_.().Text = "增加表达式列";
			this.oo00_O.00Oo_.().UseVisualStyleBackColor = true;
			this.oO0o.0O_0_OO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO0o.0O_0_OO.().Location = new Point(346, 451);
			this.oO0o.0O_0_OO.().Name = "Button2";
			this.oO0o.0O_0_OO.().Size = new Size(75, 23);
			this.oO0o.0O_0_OO.().TabIndex = 3;
			this.oO0o.0O_0_OO.().Text = "修改表达式";
			this.oO0o.0O_0_OO.().UseVisualStyleBackColor = true;
			this.o_oo_O.0Oo_o0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o_oo_O.0Oo_o0O.().Location = new Point(427, 451);
			this.o_oo_O.0Oo_o0O.().Name = "Button3";
			this.o_oo_O.0Oo_o0O.().Size = new Size(75, 23);
			this.o_oo_O.0Oo_o0O.().TabIndex = 7;
			this.o_oo_O.0Oo_o0O.().Text = "上移";
			this.o_oo_O.0Oo_o0O.().UseVisualStyleBackColor = true;
			this.o0OO0O__._O00.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o0OO0O__._O00.().Location = new Point(508, 451);
			this.o0OO0O__._O00.().Name = "Button4";
			this.o0OO0O__._O00.().Size = new Size(75, 23);
			this.o0OO0O__._O00.().TabIndex = 8;
			this.o0OO0O__._O00.().Text = "下移";
			this.o0OO0O__._O00.().UseVisualStyleBackColor = true;
			this.O.o0oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O.o0oO.().Location = new Point(724, 451);
			this.O.o0oO.().Name = "btnPrint";
			this.O.o0oO.().Size = new Size(75, 23);
			this.O.o0oO.().TabIndex = 11;
			this.O.o0oO.().Text = "打印";
			this.O.o0oO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(814, 480);
			base.Controls.Add(this.O.o0oO.());
			base.Controls.Add(this.o0OO0O__._O00.());
			base.Controls.Add(this.o_oo_O.0Oo_o0O.());
			base.Controls.Add(this.oO0o.0O_0_OO.());
			base.Controls.Add(this.oo00_O.00Oo_.());
			base.Controls.Add(this.oO0_0_.oo__.());
			base.Controls.Add(this.OO0._Oo_oO__.());
			base.Controls.Add(this.ooo_.0.());
			base.Controls.Add(this.oo00_O.00Oo_.());
			base.MinimizeBox = false;
			base.Name = "o.0O0.OO.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "查看表结构";
			((ISupportInitialize)this.oo00_O.00Oo_.()).EndInit();
			((ISupportInitialize)this.ooo_.0.()).EndInit();
			((ISupportInitialize)this.OO0._Oo_oO__.()).EndInit();
			((ISupportInitialize)this.oO0_0_.oo__.()).EndInit();
			((ISupportInitialize)this.oo00_O.00Oo_.()).EndInit();
			((ISupportInitialize)this.oO0o.0O_0_OO.()).EndInit();
			((ISupportInitialize)this.o_oo_O.0Oo_o0O.()).EndInit();
			((ISupportInitialize)this.o0OO0O__._O00.()).EndInit();
			((ISupportInitialize)this.O.o0oO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x00192645 File Offset: 0x00190845
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0O_0o.0o0O.;
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x00192650 File Offset: 0x00190850
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			EventHandler value = new EventHandler(this.o0_O.0o00_.);
			OwnerDrawCellEventHandler value2 = new OwnerDrawCellEventHandler(this.O0_0_.oOO.);
			C1FlexGrid o0O_0o.0o0O. = this.O0O_0o.0o0O.;
			if (o0O_0o.0o0O. != null)
			{
				o0O_0o.0o0O..DoubleClick -= value;
				o0O_0o.0o0O..OwnerDrawCell -= value2;
			}
			this.O0O_0o.0o0O. = A_0;
			o0O_0o.0o0O. = this.O0O_0o.0o0O.;
			if (o0O_0o.0o0O. != null)
			{
				o0O_0o.0o0O..DoubleClick += value;
				o0O_0o.0o0O..OwnerDrawCell += value2;
			}
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x001926AE File Offset: 0x001908AE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O_0o.0o0O.;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x001926B8 File Offset: 0x001908B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__oOo0Oo_0.0_.);
			C1Button o0O_0o.0o0O. = this.O0O_0o.0o0O.;
			if (o0O_0o.0o0O. != null)
			{
				o0O_0o.0o0O..Click -= value;
			}
			this.O0O_0o.0o0O. = A_0;
			o0O_0o.0o0O. = this.O0O_0o.0o0O.;
			if (o0O_0o.0o0O. != null)
			{
				o0O_0o.0o0O..Click += value;
			}
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x001926FB File Offset: 0x001908FB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_._O__OO_O.;
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x00192704 File Offset: 0x00190904
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o.oOO_0_O.);
			C1Button c1Button = this.o_._O__OO_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_._O__OO_O. = A_0;
			c1Button = this.o_._O__OO_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x00192747 File Offset: 0x00190947
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.0.;
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x00192750 File Offset: 0x00190950
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO.ooO_oo0.);
			C1Button c1Button = this.oO0.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.0. = A_0;
			c1Button = this.oO0.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x00192793 File Offset: 0x00190993
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_._0OOOOoo.;
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x0019279C File Offset: 0x0019099C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OooO0_OO_o00.o.);
			C1Button c1Button = this.oo_._0OOOOoo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_._0OOOOoo. = A_0;
			c1Button = this.oo_._0OOOOoo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x001927DF File Offset: 0x001909DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Ooo0_.ooo_.;
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x001927E8 File Offset: 0x001909E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.__00.);
			C1Button ooo0_.ooo_. = this.Ooo0_.ooo_.;
			if (ooo0_.ooo_. != null)
			{
				ooo0_.ooo_..Click -= value;
			}
			this.Ooo0_.ooo_. = A_0;
			ooo0_.ooo_. = this.Ooo0_.ooo_.;
			if (ooo0_.ooo_. != null)
			{
				ooo0_.ooo_..Click += value;
			}
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x0019282B File Offset: 0x00190A2B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.0_00oo____.;
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x00192834 File Offset: 0x00190A34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0O.oO0.);
			C1Button c1Button = this.oo.0_00oo____.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.0_00oo____. = A_0;
			c1Button = this.oo.0_00oo____.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x00192877 File Offset: 0x00190A77
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O00_o0__00.;
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x00192880 File Offset: 0x00190A80
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO._oo_0_O.);
			C1Button c1Button = this.o.O00_o0__00.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.O00_o0__00. = A_0;
			c1Button = this.o.O00_o0__00.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x001928C3 File Offset: 0x00190AC3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0o.Ooo_Oo.;
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x001928CC File Offset: 0x00190ACC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.o_0_o__.);
			C1Button o_0o.Ooo_Oo. = this.O_0o.Ooo_Oo.;
			if (o_0o.Ooo_Oo. != null)
			{
				o_0o.Ooo_Oo..Click -= value;
			}
			this.O_0o.Ooo_Oo. = A_0;
			o_0o.Ooo_Oo. = this.O_0o.Ooo_Oo.;
			if (o_0o.Ooo_Oo. != null)
			{
				o_0o.Ooo_Oo..Click += value;
			}
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x00192910 File Offset: 0x00190B10
		public o\u3002\u3002\u3002\u3000\u3002\u3000()
		{
			base.Load += this.O0Oo__0.OOo.;
			base.FormClosed += this.O0_0_.oOO.;
			this.oO0o.0O_0_OO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo00_O.00Oo_.().Styles.SelectedColumnHeader.Clear();
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x00192977 File Offset: 0x00190B77
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo00_O.00Oo_.().Rows.DefaultSize = 25;
			this.oo0OOO._.();
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x00192994 File Offset: 0x00190B94
		private void <<EMPTY_NAME>>()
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
				if (OO_00oOO.CurrentTable == null)
				{
					goto IL_4A0;
				}
				IL_13:
				num2 = 4;
				string right = "";
				IL_1B:
				num2 = 5;
				if (this.oo00_O.00Oo_.().Row <= 0)
				{
					goto IL_45;
				}
				IL_2B:
				num2 = 6;
				right = this.oo00_O.00Oo_.().GetDataDisplay(this.oo00_O.00Oo_.().Row, 0);
				IL_45:
				num2 = 7;
				this.oo00_O.00Oo_.().Rows.Count = 1;
				IL_58:
				num2 = 8;
				IEnumerator<Col> enumerator = OO_00oOO.CurrentTable.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_79:
					num2 = 9;
					this.oo00_O.00Oo_.().Rows.Count = this.oo00_O.00Oo_.().Rows.Count + 1;
					IL_9E:
					num2 = 10;
					C1FlexGrid c1FlexGrid = this.oo00_O.00Oo_.();
					IL_A9:
					num2 = 11;
					c1FlexGrid.BeginUpdate();
					IL_B3:
					num2 = 12;
					c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 0, col.Name);
					IL_D4:
					num2 = 13;
					if (col.DataCol.BaseColumn.DataType == typeof(byte))
					{
						IL_F4:
						num2 = 14;
						c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "微整数");
					}
					else
					{
						IL_118:
						num2 = 16;
						if (col.DataCol.BaseColumn.DataType == typeof(short))
						{
							IL_138:
							num2 = 17;
							c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "短整数");
						}
						else
						{
							IL_15C:
							num2 = 19;
							if (col.DataCol.BaseColumn.DataType == typeof(int))
							{
								IL_17C:
								num2 = 20;
								c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "整数");
							}
							else
							{
								IL_1A0:
								num2 = 22;
								if (col.DataCol.BaseColumn.DataType == typeof(long))
								{
									IL_1C0:
									num2 = 23;
									c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "长整数");
								}
								else
								{
									IL_1E4:
									num2 = 25;
									if (col.DataCol.BaseColumn.DataType == typeof(float))
									{
										IL_204:
										num2 = 26;
										c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "单精度小数");
									}
									else
									{
										IL_228:
										num2 = 28;
										if (col.DataCol.BaseColumn.DataType == typeof(double))
										{
											IL_248:
											num2 = 29;
											c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "双精度小数");
										}
										else
										{
											IL_26C:
											num2 = 31;
											if (col.DataCol.BaseColumn.DataType == typeof(decimal))
											{
												IL_28C:
												num2 = 32;
												c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "高精度小数");
											}
											else
											{
												IL_2B0:
												num2 = 34;
												if (col.DataCol.BaseColumn.DataType == typeof(bool))
												{
													IL_2D0:
													num2 = 35;
													c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "逻辑型");
												}
												else
												{
													IL_2F4:
													num2 = 37;
													if (col.DataCol.BaseColumn.DataType == typeof(DateTime))
													{
														IL_314:
														num2 = 38;
														c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "日期时间型");
													}
													else
													{
														IL_338:
														num2 = 40;
														if (col.DataCol.BaseColumn.DataType == typeof(string))
														{
															IL_35B:
															num2 = 41;
															if (col.DataCol.BaseColumn.MaxLength == -1 || col.DataCol.BaseColumn.MaxLength > 255)
															{
																IL_38A:
																num2 = 42;
																c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "备注型");
															}
															else
															{
																IL_3AB:
																num2 = 44;
																c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 1, "字符型");
																IL_3CA:
																num2 = 45;
																c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 2, col.DataCol.BaseColumn.MaxLength);
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					IL_3FA:
					num2 = 46;
					c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 3, col.DataCol.Caption);
					IL_420:
					num2 = 47;
					c1FlexGrid.SetData(c1FlexGrid.Rows.Count - 1, 4, col.DataCol.BaseColumn.Expression);
					IL_44B:
					num2 = 48;
					if (Operators.CompareString(col.Name, right, true) == 0)
					{
						IL_45E:
						num2 = 49;
						c1FlexGrid.Row = c1FlexGrid.Rows.Count - 1;
					}
					IL_476:
					num2 = 50;
					c1FlexGrid.EndUpdate();
					IL_480:
					c1FlexGrid = null;
					IL_483:
					num2 = 52;
				}
				IL_492:
				num2 = 53;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_4A0:
				goto IL_5CA;
				IL_4A5:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_58B:
				goto IL_5BF;
				IL_58D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_59D:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_58D;
			}
			IL_5BF:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5CA:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x00192F90 File Offset: 0x00191190
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			if (OO_00oOO.CurrentTable == null)
			{
				result = false;
			}
			else if (this.oo00_O.00Oo_.().Row > 0)
			{
				string dataDisplay = this.oo00_O.00Oo_.().GetDataDisplay(this.oo00_O.00Oo_.().Row, 0);
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				if (oO0__0Oo.Cols.Contains(dataDisplay))
				{
					if (!oO0__0Oo.Cols[dataDisplay].Visible)
					{
						oO0__0Oo.Cols[dataDisplay].Visible = true;
					}
					oO0__0Oo.Select(oO0__0Oo.Row, oO0__0Oo.Cols[dataDisplay].Index, true);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x0019303C File Offset: 0x0019123C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int count = OO_00oOO.CurrentTable.DataTable.DataCols.Count;
			Foxtable.Syscmd.Column.AddDataColumn();
			if (count != OO_00oOO.CurrentTable.DataTable.DataCols.Count)
			{
				this.oo0OOO._.();
				this.oo00_O.00Oo_.().Row = this.oo00_O.00Oo_.().Rows.Count - 1;
				this.oo00_O.00Oo_.().ShowCell(this.oo00_O.00Oo_.().Row, 1);
			}
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x001930B4 File Offset: 0x001912B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int count = OO_00oOO.CurrentTable.DataTable.DataCols.Count;
			Foxtable.Syscmd.Column.AddExpressionColumn();
			if (count != OO_00oOO.CurrentTable.DataTable.DataCols.Count)
			{
				this.oo0OOO._.();
				this.oo00_O.00Oo_.().Row = this.oo00_O.00Oo_.().Rows.Count - 1;
				this.oo00_O.00Oo_.().ShowCell(this.oo00_O.00Oo_.().Row, 1);
			}
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x0019312A File Offset: 0x0019132A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.EditExpression();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x0019313F File Offset: 0x0019133F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.ChangeType();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x00193154 File Offset: 0x00191354
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				int row = this.oo00_O.00Oo_.().Row;
				int count = OO_00oOO.CurrentTable.DataTable.DataCols.Count;
				Foxtable.Syscmd.Column.Delete();
				if (count != OO_00oOO.CurrentTable.DataTable.DataCols.Count)
				{
					this.oo0OOO._.();
					this.oo00_O.00Oo_.().Row = Math.Min(this.oo00_O.00Oo_.().Rows.Count - 1, row);
					this.oo00_O.00Oo_.().ShowCell(this.oo00_O.00Oo_.().Row, 1);
				}
			}
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x001931E4 File Offset: 0x001913E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				int row = this.oo00_O.00Oo_.().Row;
				Foxtable.Syscmd.Column.Rename();
				this.oo0OOO._.();
				this.oo00_O.00Oo_.().Row = row;
				this.oo00_O.00Oo_.().ShowCell(this.oo00_O.00Oo_.().Row, 1);
			}
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x00193233 File Offset: 0x00191433
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.EditGetValueCode();
			}
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x00193242 File Offset: 0x00191442
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.MoveLeft();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x00193257 File Offset: 0x00191457
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.MoveRight();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x0019326C File Offset: 0x0019146C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.Rename();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x00193284 File Offset: 0x00191484
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Col == 0 && A_1.Row > 0 && Operators.CompareString(A_1.Text, "", true) > 0)
			{
				DataCol dataCol = OO_00oOO.CurrentTable.DataTable.DataCols[A_1.Text];
				if ((OO_00oOO.CurrentTable.DataTable.frd_IsInnerTable || OO_00oOO.CurrentTable.DataTable.frd_IsOuterTable) && dataCol.IsTemporary)
				{
					A_1.Image = a.OO0__0._0.().ToBitmap();
				}
			}
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x0019330C File Offset: 0x0019150C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo00_O.00Oo_.().PrintParameters.PrintGridFlags = PrintGridFlags.FitToPageWidth;
			this.oo00_O.00Oo_.().PrintParameters.Footer = OO_00oOO.CurrentTable.DataTable.Name;
			this.oo00_O.00Oo_.().PrintGrid(OO_00oOO.CurrentTable.DataTable.Name);
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x00193364 File Offset: 0x00191564
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400180F RID: 6159
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001810 RID: 6160
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001811 RID: 6161
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001812 RID: 6162
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001813 RID: 6163
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001814 RID: 6164
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001815 RID: 6165
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001816 RID: 6166
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001817 RID: 6167
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001818 RID: 6168
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
