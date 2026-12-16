using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200037C RID: 892
	[DesignerGenerated]
	internal partial class oo\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000 : Form
	{
		// Token: 0x060038C4 RID: 14532 RVA: 0x001852E0 File Offset: 0x001834E0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oooo0_o_OOO.OO. != null)
				{
					this.oooo0_o_OOO.OO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x00185320 File Offset: 0x00183520
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.OO_o__0___o.(new C1ComboBox());
			this.O.0oOOoOOO0o.(new Label());
			this.oo__0.00O__O.(new C1Button());
			this.Oo.oOo_OO000_o.(new C1Button());
			this.Ooo_oo0.Oo_0O.(new Label());
			this.o.__oO0.(new Label());
			this.o.__oO0.(new C1NumericEdit());
			this.O__O0_.oo.(new Label());
			this.O.00o__000.(new C1TextBox());
			this.o.__oO0.(new C1TextBox());
			this.O.00o__000.(new Label());
			this.O_00_O0O._O0o0.(new Label());
			this.Ooo_.O0o0__00.(new Label());
			((ISupportInitialize)this.oo__0.00O__O.()).BeginInit();
			((ISupportInitialize)this.Oo._o0o.()).BeginInit();
			((ISupportInitialize)this.o_O00oo.oO0.()).BeginInit();
			((ISupportInitialize)this.oo__0.00O__O.()).BeginInit();
			((ISupportInitialize)this.oo__0.00O__O.()).BeginInit();
			((ISupportInitialize)this.Oo.oOo_OO000_o.()).BeginInit();
			base.SuspendLayout();
			this.oo__0.00O__O.().AllowSpinLoop = false;
			this.oo__0.00O__O.().Cursor = Cursors.Arrow;
			this.oo__0.00O__O.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo__0.00O__O.().GapHeight = 0;
			this.oo__0.00O__O.().ImagePadding = new Padding(0, 0, 0, 0);
			this.oo__0.00O__O.().ItemsDisplayMember = "";
			this.oo__0.00O__O.().ItemsValueMember = "";
			this.oo__0.00O__O.().Location = new Point(201, 206);
			this.oo__0.00O__O.().Margin = new Padding(4, 4, 4, 4);
			this.oo__0.00O__O.().Name = "TypeList";
			this.oo__0.00O__O.().Size = new Size(142, 26);
			this.oo__0.00O__O.().TabIndex = 2;
			this.oo__0.00O__O.().Tag = null;
			this.Oo._o0o.().AutoSize = true;
			this.Oo._o0o.().Location = new Point(16, 212);
			this.Oo._o0o.().Margin = new Padding(4, 0, 4, 0);
			this.Oo._o0o.().Name = "Label1";
			this.Oo._o0o.().Size = new Size(179, 18);
			this.Oo._o0o.().TabIndex = 1;
			this.Oo._o0o.().Text = "请选择新的数据类型:";
			this.Oo._o0o.().Location = new Point(152, 424);
			this.Oo._o0o.().Margin = new Padding(4, 4, 4, 4);
			this.Oo._o0o.().Name = "Button1";
			this.Oo._o0o.().Size = new Size(112, 34);
			this.Oo._o0o.().TabIndex = 4;
			this.Oo._o0o.().Text = "确定";
			this.Oo._o0o.().UseVisualStyleBackColor = true;
			this.o_O00oo.oO0.().Location = new Point(273, 424);
			this.o_O00oo.oO0.().Margin = new Padding(4, 4, 4, 4);
			this.o_O00oo.oO0.().Name = "Button2";
			this.o_O00oo.oO0.().Size = new Size(112, 34);
			this.o_O00oo.oO0.().TabIndex = 5;
			this.o_O00oo.oO0.().Text = "取消";
			this.o_O00oo.oO0.().UseVisualStyleBackColor = true;
			this.OOo0.O_00.().Location = new Point(18, 303);
			this.OOo0.O_00.().Margin = new Padding(4, 0, 4, 0);
			this.OOo0.O_00.().Name = "Description";
			this.OOo0.O_00.().Size = new Size(510, 104);
			this.OOo0.O_00.().TabIndex = 5;
			this.OOo0.O_00.().Text = "说明:";
			this.OoO.___.().AutoSize = true;
			this.OoO.___.().Location = new Point(106, 258);
			this.OoO.___.().Margin = new Padding(4, 0, 4, 0);
			this.OoO.___.().Name = "lblLenght";
			this.OoO.___.().Size = new Size(89, 18);
			this.OoO.___.().TabIndex = 6;
			this.OoO.___.().Text = "字符长度:";
			this.oo__0.00O__O.().Enabled = false;
			this.oo__0.00O__O.().ImagePadding = new Padding(0, 0, 0, 0);
			this.oo__0.00O__O.().Location = new Point(201, 252);
			this.oo__0.00O__O.().Margin = new Padding(4, 4, 4, 4);
			this.oo__0.00O__O.().Name = "Length";
			ValueIntervalCollection intervals = this.oo__0.00O__O.().PostValidation.Intervals;
			ValueInterval[] array = new ValueInterval[1];
			int num = 0;
			int[] array2 = new int[4];
			array2[0] = 1;
			object minValue = new decimal(array2);
			int[] array3 = new int[4];
			array3[0] = 255;
			array[num] = new ValueInterval(minValue, new decimal(array3), true, true);
			intervals.AddRange(array);
			this.oo__0.00O__O.().Size = new Size(78, 26);
			this.oo__0.00O__O.().TabIndex = 3;
			this.oo__0.00O__O.().Tag = null;
			C1TextBox c1TextBox = this.oo__0.00O__O.();
			int[] array4 = new int[4];
			array4[0] = 1;
			c1TextBox.Value = new decimal(array4);
			this.oo__0.00O__O.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.Oo.o_oO0o0_.().Location = new Point(18, 156);
			this.Oo.o_oO0o0_.().Margin = new Padding(4, 0, 4, 0);
			this.Oo.o_oO0o0_.().Name = "Label3";
			this.Oo.o_oO0o0_.().Size = new Size(510, 45);
			this.Oo.o_oO0o0_.().TabIndex = 11;
			this.Oo.o_oO0o0_.().Text = "提示:标题是列名更具描述性的表示，可以不输入，直接用列名作为标题。";
			this.oo__0.00O__O.().Location = new Point(18, 114);
			this.oo__0.00O__O.().Margin = new Padding(4, 4, 4, 4);
			this.oo__0.00O__O.().Name = "txtCaption";
			this.oo__0.00O__O.().Size = new Size(510, 26);
			this.oo__0.00O__O.().TabIndex = 1;
			this.oo__0.00O__O.().Tag = null;
			this.Oo.oOo_OO000_o.().Location = new Point(18, 44);
			this.Oo.oOo_OO000_o.().Margin = new Padding(4, 4, 4, 4);
			this.Oo.oOo_OO000_o.().Name = "txtName";
			this.Oo.oOo_OO000_o.().Size = new Size(510, 26);
			this.Oo.oOo_OO000_o.().TabIndex = 0;
			this.Oo.oOo_OO000_o.().Tag = null;
			this.O_o.0O0.().AutoSize = true;
			this.O_o.0O0.().Location = new Point(18, 86);
			this.O_o.0O0.().Margin = new Padding(4, 0, 4, 0);
			this.O_o.0O0.().Name = "Label2";
			this.O_o.0O0.().Size = new Size(143, 18);
			this.O_o.0O0.().TabIndex = 9;
			this.O_o.0O0.().Text = "请输入新的标题:";
			this.oo__0.00O__O.().AutoSize = true;
			this.oo__0.00O__O.().Location = new Point(18, 15);
			this.oo__0.00O__O.().Margin = new Padding(4, 0, 4, 0);
			this.oo__0.00O__O.().Name = "Label4";
			this.oo__0.00O__O.().Size = new Size(143, 18);
			this.oo__0.00O__O.().TabIndex = 7;
			this.oo__0.00O__O.().Text = "请输入新的列名:";
			this.O00_.0oO0Ooo.().AutoSize = true;
			this.O00_.0oO0Ooo.().Location = new Point(288, 258);
			this.O00_.0oO0Ooo.().Margin = new Padding(4, 0, 4, 0);
			this.O00_.0oO0Ooo.().Name = "Label5";
			this.O00_.0oO0Ooo.().Size = new Size(242, 18);
			this.O00_.0oO0Ooo.().TabIndex = 22;
			this.O00_.0oO0Ooo.().Text = "(字符列允许输入的最大长度)";
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(546, 474);
			base.Controls.Add(this.O00_.0oO0Ooo.());
			base.Controls.Add(this.Oo.o_oO0o0_.());
			base.Controls.Add(this.oo__0.00O__O.());
			base.Controls.Add(this.Oo.oOo_OO000_o.());
			base.Controls.Add(this.O_o.0O0.());
			base.Controls.Add(this.oo__0.00O__O.());
			base.Controls.Add(this.oo__0.00O__O.());
			base.Controls.Add(this.oo__0.00O__O.());
			base.Controls.Add(this.OoO.___.());
			base.Controls.Add(this.OOo0.O_00.());
			base.Controls.Add(this.o_O00oo.oO0.());
			base.Controls.Add(this.Oo._o0o.());
			base.Controls.Add(this.Oo._o0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "OO.lI.IO.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "更改列";
			((ISupportInitialize)this.oo__0.00O__O.()).EndInit();
			((ISupportInitialize)this.Oo._o0o.()).EndInit();
			((ISupportInitialize)this.o_O00oo.oO0.()).EndInit();
			((ISupportInitialize)this.oo__0.00O__O.()).EndInit();
			((ISupportInitialize)this.oo__0.00O__O.()).EndInit();
			((ISupportInitialize)this.Oo.oOo_OO000_o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x00185C81 File Offset: 0x00183E81
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.oooo0_o_OOO.OO.;
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x00185C8C File Offset: 0x00183E8C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oO.00oOoOOo.);
			C1ComboBox c1ComboBox = this.oooo0_o_OOO.OO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.oooo0_o_OOO.OO. = A_0;
			c1ComboBox = this.oooo0_o_OOO.OO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x00185CCF File Offset: 0x00183ECF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.OO_o__0___o.;
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00185CD7 File Offset: 0x00183ED7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.OO_o__0___o. = A_0;
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x00185CE0 File Offset: 0x00183EE0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.OO_o__0___o.;
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00185CE8 File Offset: 0x00183EE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_O00oo.oO0.);
			C1Button c1Button = this.o.OO_o__0___o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.OO_o__0___o. = A_0;
			c1Button = this.o.OO_o__0___o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x00185D2B File Offset: 0x00183F2B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__0Oo.o.;
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x00185D34 File Offset: 0x00183F34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo._o0o.);
			C1Button c1Button = this.o__0Oo.o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__0Oo.o. = A_0;
			c1Button = this.o__0Oo.o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x00185D77 File Offset: 0x00183F77
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o__0Oo.o.;
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x00185D7F File Offset: 0x00183F7F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o__0Oo.o. = A_0;
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x00185D88 File Offset: 0x00183F88
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00OO.oo.;
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x00185D90 File Offset: 0x00183F90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00OO.oo. = A_0;
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x00185D99 File Offset: 0x00183F99
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.oooo0_o_OOO.OO.;
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x00185DA1 File Offset: 0x00183FA1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.oooo0_o_OOO.OO. = A_0;
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x00185DAA File Offset: 0x00183FAA
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_.00.;
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00185DB2 File Offset: 0x00183FB2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_.00. = A_0;
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00185DBB File Offset: 0x00183FBB
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oooo0_o_OOO.OO.;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00185DC3 File Offset: 0x00183FC3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oooo0_o_OOO.OO. = A_0;
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x00185DCC File Offset: 0x00183FCC
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0ooo0_.O.;
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00185DD4 File Offset: 0x00183FD4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0ooo0_.O. = A_0;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x00185DDD File Offset: 0x00183FDD
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OooO0O_0o0.__.;
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x00185DE5 File Offset: 0x00183FE5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OooO0O_0o0.__. = A_0;
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00185DEE File Offset: 0x00183FEE
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOo0._ooOOoo0o.;
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x00185DF6 File Offset: 0x00183FF6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOo0._ooOOoo0o. = A_0;
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x00185DFF File Offset: 0x00183FFF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0o00_ooO0.O_.;
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x00185E07 File Offset: 0x00184007
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0o00_ooO0.O_. = A_0;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00185E10 File Offset: 0x00184010
		public oo\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000(DataTable A_0, DataCol A_1)
		{
			base.FormClosed += this.o_O00oo.oO0.;
			int num2;
			int num4;
			object obj;
			try
			{
				IL_18:
				int num = 1;
				this.oo__0.00O__O.();
				IL_20:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_37:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_3E:
				num = 4;
				this.ooO.Oo. = A_0;
				IL_47:
				num = 5;
				this.ooO.Oo. = A_1;
				IL_50:
				num = 6;
				Type dataType = A_1.BaseColumn.DataType;
				IL_5E:
				num = 7;
				if (!A_1.IsTemporary && (A_1.DataTable.frd_Connection == null || !O__OO0__O.oO_OO0.OOoOO.(A_1.DataTable.frd_Connection)))
				{
					goto IL_92;
				}
				IL_87:
				num = 8;
				this.ooO.Oo. = false;
				goto IL_9C;
				IL_92:
				num = 10;
				this.ooO.Oo. = true;
				IL_9C:
				num = 11;
				if (dataType != typeof(string))
				{
					goto IL_EB;
				}
				IL_AC:
				num = 12;
				if (A_1.MaxLength != -1 && A_1.MaxLength <= 255)
				{
					goto IL_D8;
				}
				IL_C5:
				num = 13;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Text;
				goto IL_1F8;
				IL_D8:
				num = 15;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.String;
				goto IL_1F8;
				IL_EB:
				num = 17;
				if (dataType != typeof(DateTime))
				{
					goto IL_10A;
				}
				IL_FB:
				num = 18;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.DateTime;
				goto IL_1F8;
				IL_10A:
				num = 20;
				if (dataType != typeof(bool))
				{
					goto IL_12A;
				}
				IL_11A:
				num = 21;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Boolean;
				goto IL_1F8;
				IL_12A:
				num = 23;
				if (dataType != typeof(byte))
				{
					goto IL_14A;
				}
				IL_13A:
				num = 24;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Byte;
				goto IL_1F8;
				IL_14A:
				num = 26;
				if (dataType != typeof(short))
				{
					goto IL_169;
				}
				IL_15A:
				num = 27;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Short;
				goto IL_1F8;
				IL_169:
				num = 29;
				if (dataType != typeof(int))
				{
					goto IL_185;
				}
				IL_179:
				num = 30;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Integer;
				goto IL_1F8;
				IL_185:
				num = 32;
				if (dataType != typeof(long))
				{
					goto IL_1A2;
				}
				IL_195:
				num = 33;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Long;
				goto IL_1F8;
				IL_1A2:
				num = 35;
				if (dataType != typeof(float))
				{
					goto IL_1BE;
				}
				IL_1B2:
				num = 36;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Single;
				goto IL_1F8;
				IL_1BE:
				num = 38;
				if (dataType != typeof(double))
				{
					goto IL_1DA;
				}
				IL_1CE:
				num = 39;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Double;
				goto IL_1F8;
				IL_1DA:
				num = 41;
				if (dataType != typeof(decimal))
				{
					goto IL_1F8;
				}
				IL_1EA:
				num = 42;
				this.oooo0_o_OOO.OO. = ColumnDataTypeEnum.Decimal;
				IL_1F8:
				num = 43;
				if (this.oooo0_o_OOO.OO. != ColumnDataTypeEnum.String)
				{
					goto IL_217;
				}
				IL_208:
				num = 44;
				this.ooO.Oo. = A_1.MaxLength;
				IL_217:
				num = 45;
				this.Oo.oOo_OO000_o.().Value = A_1.Name;
				IL_22B:
				num = 46;
				this.oo__0.00O__O.().Value = A_1.Caption;
				IL_23F:
				num = 47;
				this.Text = this.Text + " - " + A_1.Name;
				IL_25E:
				num = 48;
				this.oo__0.00O__O.().ItemsDisplayMember = "DisplayName";
				IL_271:
				num = 49;
				this.oo__0.00O__O.().ItemsValueMember = "DataType";
				IL_284:
				num = 50;
				this.oo__0.00O__O.().TranslateValue = true;
				IL_293:
				num = 51;
				this.oo__0.00O__O.().ItemsDataSource = DataTypePair.CreateDataTypePairs(this.ooO.Oo.);
				IL_2AC:
				num = 52;
				this.oo__0.00O__O.().SelectedIndex = 0;
				IL_2BB:
				num = 53;
				List<DataTypePair>.Enumerator enumerator = ((List<DataTypePair>)this.oo__0.00O__O.().ItemsDataSource).GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTypePair dataTypePair = enumerator.Current;
					IL_2E0:
					num = 54;
					if (dataTypePair.DataType == this.oooo0_o_OOO.OO.)
					{
						IL_2F2:
						num = 55;
						this.oo__0.00O__O.().SelectedItem = dataTypePair.DataType;
					}
					IL_30C:
					num = 56;
					if (this.oooo0_o_OOO.OO. == ColumnDataTypeEnum.String)
					{
						IL_31C:
						num = 57;
						this.oo__0.00O__O.().Value = this.ooO.Oo.;
					}
					else
					{
						IL_337:
						num = 59;
						this.oo__0.00O__O.().Value = 16;
					}
					IL_34C:
					num = 60;
				}
				IL_35B:
				num = 61;
				((IDisposable)enumerator).Dispose();
				IL_36B:
				num = 62;
				this.oO0o.o_o0OO_O. = this.oooo0_o_OOO.OO.;
				IL_37A:
				num = 63;
				this.oO0o.o_o0OO_O. = this.ooO.Oo.;
				IL_389:
				num = 64;
				this.oo._O. = A_1.Name;
				IL_398:
				num = 65;
				this.oO.o_o0O_. = A_1.Caption;
				IL_3A7:
				num = 66;
				if (Operators.CompareString(this.ooO.Oo..o_oO._., "", true) <= 0 || this.ooO.Oo..o_oO._..IndexOf("].[") <= 0)
				{
					goto IL_408;
				}
				IL_3DB:
				num = 67;
				this.Oo.oOo_OO000_o.().Enabled = false;
				IL_3EA:
				num = 68;
				this.oo__0.00O__O.().Enabled = false;
				IL_3F9:
				num = 69;
				this.oo__0.00O__O.().Enabled = false;
				IL_408:
				goto IL_572;
				IL_40D:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_533:
				goto IL_567;
				IL_535:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_545:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_535;
			}
			IL_567:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_572:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x001863B4 File Offset: 0x001845B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOo0.O_00.().Text = "说明:" + O0_0_O__.oO.0oO_0O.((ColumnDataTypeEnum)Conversions.ToInteger(this.oo__0.00O__O.().SelectedItem));
			if (Conversions.ToInteger(this.oo__0.00O__O.().SelectedItem) == 202)
			{
				this.oo__0.00O__O.().Enabled = true;
				return;
			}
			this.oo__0.00O__O.().Enabled = false;
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x0018641B File Offset: 0x0018461B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x00186424 File Offset: 0x00184624
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OO_o__0___o.())
			{
				this.oooo0_o_OOO.OO. = (ColumnDataTypeEnum)Conversions.ToInteger(this.oo__0.00O__O.().SelectedItem);
				this.ooO.Oo. = Conversions.ToInteger(this.oo__0.00O__O.().Value);
				this.oooo0_o_OOO.OO. = this.Oo.oOo_OO000_o.().Text.Trim();
				this.O0ooo0_.O. = this.oo__0.00O__O.().Text.Trim();
				if (this.oooo0_o_OOO.OO. != this.oO0o.o_o0OO_O. || this.ooO.Oo. != this.oO0o.o_o0OO_O. || Operators.CompareString(this.oooo0_o_OOO.OO., this.ooO.Oo..Name, true) != 0 || Operators.CompareString(this.O0ooo0_.O., this.ooO.Oo..Caption, true) != 0)
				{
					base.DialogResult = DialogResult.OK;
					return;
				}
				base.DialogResult = DialogResult.Cancel;
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x001864F4 File Offset: 0x001846F4
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			if (Operators.CompareString(this.ooO.Oo..Name, this.Oo.oOo_OO000_o.().Text.Trim(), true) == 0)
			{
				result = true;
			}
			else if (!OooOOoOOo.oO.Oo_OO.(this.ooO.Oo..BaseTable.TableName, this.Oo.oOo_OO000_o.().Text.Trim()))
			{
				result = false;
			}
			else if (this.ooO.Oo..BaseTable.Columns.Contains(this.Oo.oOo_OO000_o.().Text.Trim()))
			{
				MessageBox.Show("列[" + this.Oo.oOo_OO000_o.().Text.Trim() + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = O__OO0__O.O_0.Oooo.(this.Oo.oOo_OO000_o.().Text.Trim());
			}
			return result;
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x001865CC File Offset: 0x001847CC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400176F RID: 5999
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001770 RID: 6000
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001771 RID: 6001
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001772 RID: 6002
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001773 RID: 6003
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001774 RID: 6004
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001775 RID: 6005
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001776 RID: 6006
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001777 RID: 6007
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001778 RID: 6008
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001779 RID: 6009
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400177A RID: 6010
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400177B RID: 6011
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400177C RID: 6012
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400177D RID: 6013
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400177E RID: 6014
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x0400177F RID: 6015
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001780 RID: 6016
		internal ColumnDataTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001781 RID: 6017
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001782 RID: 6018
		internal ColumnDataTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001783 RID: 6019
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001784 RID: 6020
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001785 RID: 6021
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001786 RID: 6022
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001787 RID: 6023
		internal string <<EMPTY_NAME>>;
	}
}
