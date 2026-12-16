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
	// Token: 0x02000399 RID: 921
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003C82 RID: 15490 RVA: 0x001B7664 File Offset: 0x001B5864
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

		// Token: 0x06003C83 RID: 15491 RVA: 0x001B76A4 File Offset: 0x001B58A4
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

		// Token: 0x06003C84 RID: 15492 RVA: 0x001B7D81 File Offset: 0x001B5F81
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0O_0o.0o0O.;
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x001B7D8C File Offset: 0x001B5F8C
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

		// Token: 0x06003C86 RID: 15494 RVA: 0x001B7DEA File Offset: 0x001B5FEA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O_0o.0o0O.;
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x001B7DF4 File Offset: 0x001B5FF4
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

		// Token: 0x06003C88 RID: 15496 RVA: 0x001B7E37 File Offset: 0x001B6037
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_._O__OO_O.;
		}

		// Token: 0x06003C89 RID: 15497 RVA: 0x001B7E40 File Offset: 0x001B6040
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

		// Token: 0x06003C8A RID: 15498 RVA: 0x001B7E83 File Offset: 0x001B6083
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.0.;
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x001B7E8C File Offset: 0x001B608C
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

		// Token: 0x06003C8C RID: 15500 RVA: 0x001B7ECF File Offset: 0x001B60CF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_._0OOOOoo.;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x001B7ED8 File Offset: 0x001B60D8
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

		// Token: 0x06003C8E RID: 15502 RVA: 0x001B7F1B File Offset: 0x001B611B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Ooo0_.ooo_.;
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x001B7F24 File Offset: 0x001B6124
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

		// Token: 0x06003C90 RID: 15504 RVA: 0x001B7F67 File Offset: 0x001B6167
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.0_00oo____.;
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x001B7F70 File Offset: 0x001B6170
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

		// Token: 0x06003C92 RID: 15506 RVA: 0x001B7FB3 File Offset: 0x001B61B3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O00_o0__00.;
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x001B7FBC File Offset: 0x001B61BC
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

		// Token: 0x06003C94 RID: 15508 RVA: 0x001B7FFF File Offset: 0x001B61FF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0o.Ooo_Oo.;
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x001B8008 File Offset: 0x001B6208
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

		// Token: 0x06003C96 RID: 15510 RVA: 0x001B804C File Offset: 0x001B624C
		public o\u3002\u3002\u3002\u3000\u3002\u3000()
		{
			base.Load += this.O0Oo__0.OOo.;
			base.FormClosed += this.O0_0_.oOO.;
			this.oO0o.0O_0_OO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo00_O.00Oo_.().Styles.SelectedColumnHeader.Clear();
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x001B80B3 File Offset: 0x001B62B3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo00_O.00Oo_.().Rows.DefaultSize = 25;
			this.oo0OOO._.();
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x001B80D0 File Offset: 0x001B62D0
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

		// Token: 0x06003C99 RID: 15513 RVA: 0x001B86CC File Offset: 0x001B68CC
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

		// Token: 0x06003C9A RID: 15514 RVA: 0x001B8778 File Offset: 0x001B6978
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

		// Token: 0x06003C9B RID: 15515 RVA: 0x001B87F0 File Offset: 0x001B69F0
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

		// Token: 0x06003C9C RID: 15516 RVA: 0x001B8866 File Offset: 0x001B6A66
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.EditExpression();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x001B887B File Offset: 0x001B6A7B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.ChangeType();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x001B8890 File Offset: 0x001B6A90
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

		// Token: 0x06003C9F RID: 15519 RVA: 0x001B8920 File Offset: 0x001B6B20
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

		// Token: 0x06003CA0 RID: 15520 RVA: 0x001B896F File Offset: 0x001B6B6F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.EditGetValueCode();
			}
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x001B897E File Offset: 0x001B6B7E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.MoveLeft();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x001B8993 File Offset: 0x001B6B93
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.MoveRight();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x001B89A8 File Offset: 0x001B6BA8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0OOO._.())
			{
				Foxtable.Syscmd.Column.Rename();
				this.oo0OOO._.();
			}
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x001B89C0 File Offset: 0x001B6BC0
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

		// Token: 0x06003CA5 RID: 15525 RVA: 0x001B8A48 File Offset: 0x001B6C48
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo00_O.00Oo_.().PrintParameters.PrintGridFlags = PrintGridFlags.FitToPageWidth;
			this.oo00_O.00Oo_.().PrintParameters.Footer = OO_00oOO.CurrentTable.DataTable.Name;
			this.oo00_O.00Oo_.().PrintGrid(OO_00oOO.CurrentTable.DataTable.Name);
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x001B8AA0 File Offset: 0x001B6CA0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018E8 RID: 6376
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018E9 RID: 6377
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040018EA RID: 6378
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018EB RID: 6379
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018EC RID: 6380
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018ED RID: 6381
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018EE RID: 6382
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018EF RID: 6383
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018F0 RID: 6384
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018F1 RID: 6385
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
