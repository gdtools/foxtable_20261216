using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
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
	// Token: 0x02000380 RID: 896
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 : Form
	{
		// Token: 0x060039D5 RID: 14805 RVA: 0x0019DCD4 File Offset: 0x0019BED4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO00o.0__o_0_. != null)
				{
					this.OO00o.0__o_0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x0019DD14 File Offset: 0x0019BF14
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooOoO.o00.(new C1Button());
			this.o_._0o_o0oo_OO.(new C1Button());
			this.OOO._oOooO0oo.(new C1Button());
			this.o0_O.00.(new C1Button());
			this.O0o00_o._0.(new C1FlexGrid());
			this.OoO_.oOOO_.(new C1Button());
			this.o_0.00o.(new C1Button());
			this.OO_Oo0._O_.(new C1Button());
			this.O_ooO.Oo.(new C1Button());
			this.Ooo.ooO_O_.(new C1Button());
			((ISupportInitialize)this.ooOoO.o00.()).BeginInit();
			base.SuspendLayout();
			this.o__o_o_o_._.().Location = new Point(322, 15);
			this.o__o_o_o_._.().Name = "btnAdd";
			this.o__o_o_o_._.().Size = new Size(82, 23);
			this.o__o_o_o_._.().TabIndex = 1;
			this.o__o_o_o_._.().Text = "增加";
			this.o__o_o_o_._.().UseVisualStyleBackColor = true;
			this.O_00O.OO0oo.().Location = new Point(322, 44);
			this.O_00O.OO0oo.().Name = "btnDelete";
			this.O_00O.OO0oo.().Size = new Size(82, 23);
			this.O_00O.OO0oo.().TabIndex = 2;
			this.O_00O.OO0oo.().Text = "删除";
			this.O_00O.OO0oo.().UseVisualStyleBackColor = true;
			this.oO00O0o.o.().Location = new Point(322, 73);
			this.oO00O0o.o.().Name = "btnEdit";
			this.oO00O0o.o.().Size = new Size(82, 23);
			this.oO00O0o.o.().TabIndex = 3;
			this.oO00O0o.o.().Text = "修改";
			this.oO00O0o.o.().UseVisualStyleBackColor = true;
			this.Oo_.o_0O.().Location = new Point(322, 160);
			this.Oo_.o_0O.().Name = "btnGroup";
			this.Oo_.o_0O.().Size = new Size(82, 23);
			this.Oo_.o_0O.().TabIndex = 6;
			this.Oo_.o_0O.().Text = "组定义";
			this.Oo_.o_0O.().UseVisualStyleBackColor = true;
			this.ooOoO.o00.().AllowDragging = AllowDraggingEnum.None;
			this.ooOoO.o00.().AllowResizing = AllowResizingEnum.None;
			this.ooOoO.o00.().AllowSorting = AllowSortingEnum.None;
			this.ooOoO.o00.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.ooOoO.o00.().ColumnInfo = "1,0,0,20,0,0,Columns:";
			this.ooOoO.o00.().ExtendLastCol = true;
			this.ooOoO.o00.().FocusRect = FocusRectEnum.None;
			this.ooOoO.o00.().Location = new Point(13, 15);
			this.ooOoO.o00.().Name = "lstUsers";
			this.ooOoO.o00.().Rows.Count = 1;
			this.ooOoO.o00.().Rows.DefaultSize = 19;
			this.ooOoO.o00.().Rows.Fixed = 0;
			this.ooOoO.o00.().SelectionMode = SelectionModeEnum.Row;
			this.ooOoO.o00.().Size = new Size(292, 363);
			this.ooOoO.o00.().TabIndex = 0;
			this.ooOoO.o00.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.oo0oo.OOO0o.().Location = new Point(322, 102);
			this.oo0oo.OOO0o.().Name = "btnDefault";
			this.oo0oo.OOO0o.().Size = new Size(82, 23);
			this.oo0oo.OOO0o.().TabIndex = 4;
			this.oo0oo.OOO0o.().Text = "默认用户";
			this.oo0oo.OOO0o.().UseVisualStyleBackColor = true;
			this.o0O.ooO.().Location = new Point(322, 131);
			this.o0O.ooO.().Name = "btnExtProperty";
			this.o0O.ooO.().Size = new Size(82, 23);
			this.o0O.ooO.().TabIndex = 5;
			this.o0O.ooO.().Text = "扩展属性";
			this.o0O.ooO.().UseVisualStyleBackColor = true;
			this.Oo._0o0o.().Location = new Point(322, 189);
			this.Oo._0o0o.().Name = "btnRole";
			this.Oo._0o0o.().Size = new Size(82, 23);
			this.Oo._0o0o.().TabIndex = 7;
			this.Oo._0o0o.().Text = "角色定义";
			this.Oo._0o0o.().UseVisualStyleBackColor = true;
			this.o0__O0.0OO_0O.().Location = new Point(322, 218);
			this.o0__O0.0OO_0O.().Name = "btnUserTable";
			this.o0__O0.0OO_0O.().Size = new Size(82, 23);
			this.o0__O0.0OO_0O.().TabIndex = 9;
			this.o0__O0.0OO_0O.().Text = "用户数据表";
			this.o0__O0.0OO_0O.().UseVisualStyleBackColor = true;
			this.OoO_OoO_oo0._.().Location = new Point(322, 355);
			this.OoO_OoO_oo0._.().Name = "Button2";
			this.OoO_OoO_oo0._.().Size = new Size(82, 23);
			this.OoO_OoO_oo0._.().TabIndex = 10;
			this.OoO_OoO_oo0._.().Text = "关闭";
			this.OoO_OoO_oo0._.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(418, 393);
			base.Controls.Add(this.OoO_OoO_oo0._.());
			base.Controls.Add(this.o0__O0.0OO_0O.());
			base.Controls.Add(this.Oo._0o0o.());
			base.Controls.Add(this.o0O.ooO.());
			base.Controls.Add(this.oo0oo.OOO0o.());
			base.Controls.Add(this.ooOoO.o00.());
			base.Controls.Add(this.Oo_.o_0O.());
			base.Controls.Add(this.oO00O0o.o.());
			base.Controls.Add(this.O_00O.OO0oo.());
			base.Controls.Add(this.o__o_o_o_._.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.O.o...";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "用户管理";
			((ISupportInitialize)this.ooOoO.o00.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x0019E347 File Offset: 0x0019C547
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o00_o._0.;
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x0019E350 File Offset: 0x0019C550
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO___.O.);
			C1Button o0o00_o._0. = this.O0o00_o._0.;
			if (o0o00_o._0. != null)
			{
				o0o00_o._0..Click -= value;
			}
			this.O0o00_o._0. = A_0;
			o0o00_o._0. = this.O0o00_o._0.;
			if (o0o00_o._0. != null)
			{
				o0o00_o._0..Click += value;
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x0019E393 File Offset: 0x0019C593
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_0OOO_o.__.;
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x0019E39C File Offset: 0x0019C59C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOoOO.O_0oo.);
			C1Button o0_0OOO_o.__. = this.O0_0OOO_o.__.;
			if (o0_0OOO_o.__. != null)
			{
				o0_0OOO_o.__..Click -= value;
			}
			this.O0_0OOO_o.__. = A_0;
			o0_0OOO_o.__. = this.O0_0OOO_o.__.;
			if (o0_0OOO_o.__. != null)
			{
				o0_0OOO_o.__..Click += value;
			}
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x0019E3DF File Offset: 0x0019C5DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_Oo0._O_.;
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x0019E3E8 File Offset: 0x0019C5E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_OoOo.O.);
			C1Button oo_Oo0._O_. = this.OO_Oo0._O_.;
			if (oo_Oo0._O_. != null)
			{
				oo_Oo0._O_..Click -= value;
			}
			this.OO_Oo0._O_. = A_0;
			oo_Oo0._O_. = this.OO_Oo0._O_.;
			if (oo_Oo0._O_. != null)
			{
				oo_Oo0._O_..Click += value;
			}
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x0019E42B File Offset: 0x0019C62B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO.o0OoO00_O0.;
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x0019E434 File Offset: 0x0019C634
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O__0.oo00_Oo.);
			C1Button c1Button = this.oO.o0OoO00_O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO.o0OoO00_O0. = A_0;
			c1Button = this.oO.o0OoO00_O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x0019E477 File Offset: 0x0019C677
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OO00o.0__o_0_.;
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x0019E480 File Offset: 0x0019C680
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			OwnerDrawCellEventHandler value = new OwnerDrawCellEventHandler(this.ooOoO.o00.);
			C1FlexGrid oo00o.0__o_0_. = this.OO00o.0__o_0_.;
			if (oo00o.0__o_0_. != null)
			{
				oo00o.0__o_0_..OwnerDrawCell -= value;
			}
			this.OO00o.0__o_0_. = A_0;
			oo00o.0__o_0_. = this.OO00o.0__o_0_.;
			if (oo00o.0__o_0_. != null)
			{
				oo00o.0__o_0_..OwnerDrawCell += value;
			}
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x0019E4C3 File Offset: 0x0019C6C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.0O__.;
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x0019E4CC File Offset: 0x0019C6CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO__._oOoO.);
			C1Button o_.0O__. = this.O_.0O__.;
			if (o_.0O__. != null)
			{
				o_.0O__..Click -= value;
			}
			this.O_.0O__. = A_0;
			o_.0O__. = this.O_.0O__.;
			if (o_.0O__. != null)
			{
				o_.0O__..Click += value;
			}
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x0019E50F File Offset: 0x0019C70F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO_.0.;
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x0019E518 File Offset: 0x0019C718
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0_o_.o0O0.);
			C1Button ooo_.0. = this.OOO_.0.;
			if (ooo_.0. != null)
			{
				ooo_.0..Click -= value;
			}
			this.OOO_.0. = A_0;
			ooo_.0. = this.OOO_.0.;
			if (ooo_.0. != null)
			{
				ooo_.0..Click += value;
			}
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x0019E55B File Offset: 0x0019C75B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_o00o0.oO.;
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x0019E564 File Offset: 0x0019C764
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_.O.);
			C1Button c1Button = this.o0_o00o0.oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_o00o0.oO. = A_0;
			c1Button = this.o0_o00o0.oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x0019E5A7 File Offset: 0x0019C7A7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0.o_O0oo00.;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x0019E5B0 File Offset: 0x0019C7B0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo0_._0_o.);
			C1Button c1Button = this.oo0.o_O0oo00.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0.o_O0oo00. = A_0;
			c1Button = this.oo0.o_O0oo00.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x0019E5F3 File Offset: 0x0019C7F3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_O_o._Ooo.;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x0019E5FC File Offset: 0x0019C7FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_O.0_0Ooo.);
			C1Button o0o_O_o._Ooo. = this.O0o_O_o._Ooo.;
			if (o0o_O_o._Ooo. != null)
			{
				o0o_O_o._Ooo..Click -= value;
			}
			this.O0o_O_o._Ooo. = A_0;
			o0o_O_o._Ooo. = this.O0o_O_o._Ooo.;
			if (o0o_O_o._Ooo. != null)
			{
				o0o_O_o._Ooo..Click += value;
			}
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x0019E640 File Offset: 0x0019C840
		public O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000()
		{
			base.FormClosed += this.oo_O.0_0Ooo.;
			base.Load += this.o_0O_0__O_.00.;
			this.o0_O.00.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x0019E694 File Offset: 0x0019C894
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
			OO_00oOO.Users.OOO_000.__OO0.();
			if (this.OO00o.0__o_0_. != O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()])
			{
				this.OO00o.0__o_0_..ExtendedProperties.Clear();
				this.OO00o.0__o_0_..Reset();
				this.OO00o.0__o_0_..Dispose();
			}
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x0019E6FD File Offset: 0x0019C8FD
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOoO.o00.();
			if (OO_00oOO.User.Type != UserTypeEnum.Developer && OO_00oOO.User.Type != UserTypeEnum.Administrator)
			{
				this.o0__O0.0OO_0O.().Enabled = false;
			}
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x0019E72C File Offset: 0x0019C92C
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.OO00o.0__o_0_. = null;
				IL_10:
				num2 = 3;
				this.OO00o.0__o_0_. = null;
				IL_19:
				num2 = 4;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
				IL_30:
				num2 = 5;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Rows.Count != 0)
				{
					goto IL_59;
				}
				IL_52:
				num2 = 6;
				OooOOoOOo.OOO._OO_.();
				IL_59:
				num2 = 7;
				DataRow dataRow = dataTable.Rows.Find(new object[]
				{
					"User",
					oooOo.o0_0_o00._.
				});
				IL_80:
				num2 = 8;
				if (dataRow == null || Operators.CompareString(dataRow["Config"].ToString(), "1", true) != 0)
				{
					goto IL_AE;
				}
				IL_A4:
				num2 = 9;
				this.OO00o.0__o_0_. = true;
				IL_AE:
				num2 = 10;
				if (!this.OO00o.0__o_0_.)
				{
					goto IL_550;
				}
				IL_BC:
				num2 = 11;
				string text = "";
				IL_C6:
				num2 = 12;
				string text2 = "";
				IL_D0:
				num2 = 13;
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.Oo_o_0_._.
				});
				IL_10B:
				num2 = 14;
				if (dataRow2 == null)
				{
					goto IL_128;
				}
				IL_112:
				num2 = 15;
				text = dataRow2["Config"].ToString();
				IL_128:
				num2 = 16;
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o__0._0o_00.
				});
				IL_163:
				num2 = 17;
				if (dataRow2 == null)
				{
					goto IL_180;
				}
				IL_16A:
				num2 = 18;
				text2 = dataRow2["Config"].ToString();
				IL_180:
				num2 = 19;
				if (Operators.CompareString(text, "", true) <= 0 || Operators.CompareString(text2, "", true) <= 0)
				{
					goto IL_531;
				}
				IL_1A9:
				num2 = 20;
				if (!O00O0_oo_.O.o0o_.().ContainsKey(text))
				{
					goto IL_291;
				}
				IL_1BD:
				num2 = 21;
				this.OO00o.0__o_0_. = O00O0_oo_.O.o0o_.()[text];
				IL_1D2:
				num2 = 22;
				this.OO00o.0__o_0_. = new DataTable();
				IL_1E0:
				num2 = 23;
				if (!O__OO0__O.OO_.0oo00Oo0O_.(O00O0_oo_.O.o0o_.()[text]))
				{
					goto IL_214;
				}
				IL_1F6:
				num2 = 24;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From " + text2, this.OO00o.0__o_0_.);
				goto IL_257;
				IL_214:
				num2 = 26;
				if (text2.StartsWith("["))
				{
					goto IL_23B;
				}
				IL_225:
				num2 = 27;
				text2 = "[" + text2 + "]";
				IL_23B:
				num2 = 28;
				oleDbDataAdapter = new OleDbDataAdapter("Select * From " + text2, this.OO00o.0__o_0_.);
				IL_257:
				num2 = 29;
				oleDbDataAdapter.Fill(this.OO00o.0__o_0_.);
				IL_268:
				num2 = 30;
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				IL_272:
				num2 = 31;
				this.OO00o.0__o_0_..ExtendedProperties.Add("DataAdapter", oleDbDataAdapter);
				goto IL_400;
				IL_291:
				num2 = 33;
				if (!O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
				{
					goto IL_400;
				}
				IL_2A5:
				num2 = 34;
				this.OO00o.0__o_0_. = O00O0_oo_.oo___O0OO.0.()[text];
				IL_2BA:
				num2 = 35;
				if (this.OO00o.0__o_0_..Oo.o00. != DataServerTypeEnum.Oracle)
				{
					goto IL_2DE;
				}
				IL_2CB:
				num2 = 36;
				string a_ = "Select * From " + text2;
				goto IL_316;
				IL_2DE:
				num2 = 38;
				if (text2.StartsWith("["))
				{
					goto IL_305;
				}
				IL_2EF:
				num2 = 39;
				text2 = "[" + text2 + "]";
				IL_305:
				num2 = 40;
				a_ = "Select * From " + text2;
				IL_316:
				num2 = 41;
				HttpClient httpClient = this.OO00o.0__o_0_..o_.O0O_O0o0.();
				IL_326:
				num2 = 42;
				Dictionary<string, string> dictionary = httpClient.FormData;
				string key = "Action";
				int num3 = 1;
				dictionary[key] = num3.ToString();
				IL_344:
				num2 = 43;
				httpClient.Select = a_;
				IL_350:
				num2 = 44;
				this.OO00o.0__o_0_. = httpClient.GetBaseDataTable();
				IL_360:
				num2 = 45;
				DataTable dataTable2 = new DataTable(this.OO00o.0__o_0_., null, null, text2, null);
				IL_375:
				num2 = 46;
				dataTable2.ConnectionName = text;
				IL_381:
				num2 = 47;
				dataTable2.DataServer = httpClient.O_.OO_00O0o.;
				IL_392:
				num2 = 48;
				dataTable2.UpdateServer = httpClient.O_.OO_00O0o.;
				IL_3A3:
				num2 = 49;
				dataTable2.HttpSelect = a_;
				IL_3AF:
				num2 = 50;
				dataTable2.UpdateColumns = (List<string>)this.OO00o.0__o_0_..ExtendedProperties["UpdateColumns"];
				IL_3D3:
				num2 = 51;
				this.OO00o.0__o_0_..ExtendedProperties.Clear();
				IL_3E6:
				num2 = 52;
				this.OO00o.0__o_0_..ExtendedProperties.Add("WebUpdater", dataTable2);
				IL_400:
				num2 = 53;
				this.OO00o.0__o_0_..Columns.Add("Row", typeof(DataRow));
				IL_423:
				num2 = 54;
				DataRow[] array = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Select("[Type] = " + Conversions.ToString(0) + " Or [Type] = " + Conversions.ToString(1));
				IL_45C:
				num2 = 55;
				num3 = array.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_46F:
					num2 = 56;
					DataRow dataRow3 = array[i];
					IL_479:
					num2 = 57;
					DataRow dataRow4 = this.OO00o.0__o_0_..NewRow();
					IL_489:
					num2 = 58;
					dataRow4["Name"] = RuntimeHelpers.GetObjectValue(dataRow3["Name"]);
					IL_4A9:
					num2 = 59;
					dataRow4["Type"] = RuntimeHelpers.GetObjectValue(dataRow3["Type"]);
					IL_4C9:
					num2 = 60;
					dataRow4["Config"] = RuntimeHelpers.GetObjectValue(dataRow3["Config"]);
					IL_4E9:
					num2 = 61;
					dataRow4["Row"] = dataRow3;
					IL_4FA:
					num2 = 62;
					this.OO00o.0__o_0_..Rows.Add(dataRow4);
					IL_50F:
					num2 = 63;
				}
				IL_521:
				num2 = 64;
				this.OO00o.0__o_0_..AcceptChanges();
				goto IL_56D;
				IL_531:
				num2 = 66;
				this.OO00o.0__o_0_. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
				goto IL_56D;
				IL_550:
				num2 = 68;
				this.OO00o.0__o_0_. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
				IL_56D:
				num2 = 69;
				DataView dataView = new DataView(this.OO00o.0__o_0_., "[Type] <= " + Conversions.ToString(4), "[Type]", DataViewRowState.CurrentRows);
				IL_594:
				num2 = 70;
				if (OO_00oOO.User.Type != UserTypeEnum.User && OO_00oOO.User.Type != UserTypeEnum.Default)
				{
					goto IL_5FA;
				}
				IL_5B1:
				num2 = 71;
				dataView.RowFilter = "[Name] = '" + OO_00oOO.User.Name + "' And [Type] <= " + Conversions.ToString(4);
				IL_5DA:
				num2 = 72;
				this.o__o_o_o_._.().Enabled = false;
				IL_5E9:
				num2 = 73;
				this.O_00O.OO0oo.().Enabled = false;
				goto IL_628;
				IL_5FA:
				num2 = 75;
				dataView.RowFilter = "[Type] >= " + Conversions.ToString((int)OO_00oOO.User.Type) + " And [Type] <= " + Conversions.ToString(4);
				IL_628:
				num2 = 76;
				this.oo0oo.OOO0o.().Enabled = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_643:
				num2 = 77;
				this.o0O.ooO.().Enabled = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_65E:
				num2 = 78;
				this.Oo._0o0o.().Enabled = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_679:
				num2 = 79;
				this.Oo_.o_0O.().Enabled = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_694:
				num2 = 80;
				this.o0__O0.0OO_0O.().Enabled = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_6AF:
				num2 = 81;
				this.ooOoO.o00.().DataSource = dataView;
				IL_6BF:
				num2 = 82;
				this.ooOoO.o00.().Styles.Normal.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
				IL_6DD:
				num2 = 83;
				for (int j = this.ooOoO.o00.().Cols.Count - 1; j >= 0; j += -1)
				{
					IL_6F6:
					num2 = 84;
					if (Operators.CompareString(this.ooOoO.o00.().Cols[j].Name, "Name", true) != 0)
					{
						IL_71D:
						num2 = 85;
						this.ooOoO.o00.().Cols.Remove(j);
					}
					else
					{
						IL_735:
						num2 = 87;
						this.ooOoO.o00.().AllowEditing = false;
					}
					IL_744:
					num2 = 88;
				}
				IL_752:
				num2 = 89;
				this.ooOoO.o00.().DrawMode = DrawModeEnum.OwnerDraw;
				IL_761:
				goto IL_91B;
				IL_766:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_8DC:
				goto IL_910;
				IL_8DE:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_8EE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_8DE;
			}
			IL_910:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_91B:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x0019F078 File Offset: 0x0019D278
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002(UserTypeEnum.Groups, this.OO00o.0__o_0_.).ShowDialog();
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x0019F08C File Offset: 0x0019D28C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new OOO\u3002\u3002\u3000o\u3002_\u3002\u3002(null, this.OO00o.0__o_0_.)
			{
				Text = "新增用户"
			}.ShowDialog();
			OO_00oOO.Users.OOO_000.__OO0.();
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x0019F0B8 File Offset: 0x0019D2B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOoO.o00.().Row >= 0)
			{
				DataRowView dataRowView = (DataRowView)this.ooOoO.o00.().Rows[this.ooOoO.o00.().Row].DataSource;
				UserTypeEnum userTypeEnum = (UserTypeEnum)Conversions.ToInteger(dataRowView["Type"]);
				if (userTypeEnum == UserTypeEnum.Administrator || userTypeEnum == UserTypeEnum.Developer)
				{
					MessageBox.Show("不能删除系统用户！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (OO_00oOO.Users.OOO_000.__OO0..ContainsKey(dataRowView.Row))
				{
					OO_00oOO.Users.OOO_000.__OO0..Remove(dataRowView.Row);
				}
				dataRowView.Delete();
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()], true);
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()] != this.OO00o.0__o_0_. && this.OO00o.0__o_0_. != null)
				{
					OooOOoOOo.OoO_0_OoO_._.(this.OO00o.0__o_0_., true);
				}
			}
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x0019F1A8 File Offset: 0x0019D3A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooOoO.o00.().Row >= 0)
			{
				DataRow row = ((DataRowView)this.ooOoO.o00.().Rows[this.ooOoO.o00.().Row].DataSource).Row;
				new OOO\u3002\u3002\u3000o\u3002_\u3002\u3002(row, this.OO00o.0__o_0_.).ShowDialog();
				if (OO_00oOO.Users.OOO_000.__OO0..ContainsKey(row))
				{
					OO_00oOO.Users.OOO_000.__OO0..Remove(row);
				}
			}
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x0019F224 File Offset: 0x0019D424
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.ooOoO.o00.().Row < 0)
				{
					goto IL_1CC;
				}
				IL_1A:
				num2 = 3;
				DataRow row = ((DataRowView)this.ooOoO.o00.().Rows[this.ooOoO.o00.().Row].DataSource).Row;
				IL_47:
				num2 = 4;
				UserTypeEnum userTypeEnum = (UserTypeEnum)Conversions.ToInteger(row["Type"]);
				IL_5B:
				num2 = 5;
				if (userTypeEnum != UserTypeEnum.Administrator && userTypeEnum != UserTypeEnum.Developer)
				{
					goto IL_80;
				}
				IL_66:
				num2 = 6;
				MessageBox.Show("开发者和管理员不能作为默认用户使用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_1CC;
				IL_80:
				num2 = 8;
				if (userTypeEnum != UserTypeEnum.Default)
				{
					goto IL_A0;
				}
				IL_87:
				num2 = 9;
				row["Type"] = UserTypeEnum.User;
				goto IL_16B;
				IL_A0:
				num2 = 11;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()] == this.OO00o.0__o_0_. || this.OO00o.0__o_0_. == null)
				{
					goto IL_E2;
				}
				IL_C7:
				num2 = 12;
				MessageBox.Show("使用外部数据表存储用户信息时，不能设置默认用户!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_16B;
				IL_E2:
				num2 = 14;
				IEnumerator enumerator = row.Table.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_107:
					num2 = 15;
					if (Conversions.ToInteger(dataRow["Type"]) == 4)
					{
						IL_11E:
						num2 = 16;
						dataRow["Type"] = UserTypeEnum.User;
					}
					IL_133:
					num2 = 17;
				}
				IL_13F:
				num2 = 18;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_157:
				num2 = 19;
				row["Type"] = UserTypeEnum.Default;
				IL_16B:
				num2 = 20;
				this.ooOoO.o00.().Refresh();
				IL_179:
				num2 = 21;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()], true);
				IL_196:
				num2 = 22;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()] == this.OO00o.0__o_0_. || this.OO00o.0__o_0_. == null)
				{
					goto IL_1CC;
				}
				IL_1BD:
				num2 = 23;
				OooOOoOOo.OoO_0_OoO_._.(this.OO00o.0__o_0_., true);
				IL_1CC:
				goto IL_27E;
				IL_1D1:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_23F:
				goto IL_273;
				IL_241:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_251:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_241;
			}
			IL_273:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_27E:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x0019F4D4 File Offset: 0x0019D6D4
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Row >= 0 && this.ooOoO.o00.().Rows[A_1.Row].DataSource != null)
			{
				DataRow row = ((DataRowView)this.ooOoO.o00.().Rows[A_1.Row].DataSource).Row;
				if (Conversions.ToInteger(row["Type"]) == 4)
				{
					A_1.Text = row["Name"].ToString() + "(默认)";
				}
			}
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x0019F560 File Offset: 0x0019D760
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3002\u3000\u3000\u3002(this.OO00o.0__o_0_.).ShowDialog();
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x0019F573 File Offset: 0x0019D773
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002(UserTypeEnum.Roles, this.OO00o.0__o_0_.).ShowDialog();
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x0019F587 File Offset: 0x0019D787
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (new o_\u3000().ShowDialog() == DialogResult.OK)
			{
				this.ooOoO.o00.();
			}
		}

		// Token: 0x060039F8 RID: 14840 RVA: 0x0019F59C File Offset: 0x0019D79C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x040017B2 RID: 6066
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017B3 RID: 6067
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017B4 RID: 6068
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017B5 RID: 6069
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017B6 RID: 6070
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017B7 RID: 6071
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040017B8 RID: 6072
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017B9 RID: 6073
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017BA RID: 6074
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017BB RID: 6075
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017BC RID: 6076
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017BD RID: 6077
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040017BE RID: 6078
		private bool <<EMPTY_NAME>>;

		// Token: 0x040017BF RID: 6079
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040017C0 RID: 6080
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040017C1 RID: 6081
		private OO00OOO <<EMPTY_NAME>>;
	}
}
