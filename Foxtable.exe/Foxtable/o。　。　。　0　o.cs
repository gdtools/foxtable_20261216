using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000475 RID: 1141
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o : Form
	{
		// Token: 0x06004DB7 RID: 19895 RVA: 0x002302D0 File Offset: 0x0022E4D0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.oooo0. != null)
				{
					this.O.oooo0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x00230310 File Offset: 0x0022E510
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.oooo0. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o));
			this.OoO._0_0Oo.(new C1Button());
			this.oo_00o.O00.(new C1ComboBox());
			this.o_.oO0oo.(new ListBox());
			this.oo_00o.O00.(new C1CheckBox());
			this.o_.oO0oo.(new Timer(this.O.oooo0.));
			this.o_.oO0oo.(new C1NumericEdit());
			this.o00oO_.00_0.(new C1Button());
			this.O_0.O__.(new C1CheckBox());
			this.o_Oo_00.Oo_OO.(new Label());
			this.o_.oO0oo.(new Label());
			this.Oo0OO._oooO.(new Label());
			this.O_oo._O.(new C1Button());
			this.O_O_o.O.(new C1Button());
			this.O_O0_O.OO0____.(new C1Button());
			this.O0_.___.(new C1Button());
			this.oo_00o.O00.(new C1Button());
			this.O_0.O__.(new C1Button());
			this.o___oOoo.0o.(new C1Button());
			this.OO_.O_o00Oo_.(new C1Button());
			this.o_.oO0OO.(new C1Button());
			this.o_.0o_O0O.(new C1Button());
			this.O0O0Oo.OOO0.(new C1Button());
			((ISupportInitialize)this.Oo_O0_0o0_.00.()).BeginInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).BeginInit();
			((ISupportInitialize)this.oOOOo__0.oO__.()).BeginInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).BeginInit();
			((ISupportInitialize)this.O_O0.0O.()).BeginInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).BeginInit();
			((ISupportInitialize)this.o.Ooo0o.()).BeginInit();
			((ISupportInitialize)this.O0OO__._0_Ooo_.()).BeginInit();
			((ISupportInitialize)this.O0.o0__.()).BeginInit();
			((ISupportInitialize)this.O._0oO.()).BeginInit();
			((ISupportInitialize)this.O0_o0O__00oo.O.()).BeginInit();
			((ISupportInitialize)this.o0__._0_o__Oo.()).BeginInit();
			((ISupportInitialize)this.Oo.OOo_.()).BeginInit();
			((ISupportInitialize)this.o.0_OOOO0O_0.()).BeginInit();
			((ISupportInitialize)this.o0_Oo.0oo_o00.()).BeginInit();
			((ISupportInitialize)this.oOoOO_oOOo.o.()).BeginInit();
			((ISupportInitialize)this.oO00._Oo.()).BeginInit();
			base.SuspendLayout();
			this.Oo_O0_0o0_.00.().Anchor = AnchorStyles.Bottom;
			this.Oo_O0_0o0_.00.().Location = new System.Drawing.Point(171, 502);
			this.Oo_O0_0o0_.00.().Name = "btnPreview";
			this.Oo_O0_0o0_.00.().Size = new Size(115, 23);
			this.Oo_O0_0o0_.00.().TabIndex = 0;
			this.Oo_O0_0o0_.00.().Text = "预览报表";
			this.Oo_O0_0o0_.00.().UseVisualStyleBackColor = true;
			this.OooO__0O.oOOo0.().AllowSpinLoop = false;
			this.OooO__0O.oOOo0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.OooO__0O.oOOo0.().Cursor = Cursors.Arrow;
			this.OooO__0O.oOOo0.().DropDownStyle = DropDownStyle.DropDownList;
			this.OooO__0O.oOOo0.().GapHeight = 0;
			this.OooO__0O.oOOo0.().ImagePadding = new Padding(0);
			this.OooO__0O.oOOo0.().ItemsDisplayMember = "";
			this.OooO__0O.oOOo0.().ItemsValueMember = "";
			this.OooO__0O.oOOo0.().Location = new System.Drawing.Point(11, 9);
			this.OooO__0O.oOOo0.().Name = "cmbTables";
			this.OooO__0O.oOOo0.().Size = new Size(272, 19);
			this.OooO__0O.oOOo0.().TabIndex = 1;
			this.OooO__0O.oOOo0.().Tag = null;
			this.OooO__0O.oOOo0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.OooO__0O.oOOo0.().FormattingEnabled = true;
			this.OooO__0O.oOOo0.().IntegralHeight = false;
			this.OooO__0O.oOOo0.().ItemHeight = 12;
			this.OooO__0O.oOOo0.().Location = new System.Drawing.Point(11, 32);
			this.OooO__0O.oOOo0.().Name = "lstCols";
			this.OooO__0O.oOOo0.().Size = new Size(272, 304);
			this.OooO__0O.oOOo0.().TabIndex = 2;
			this.oOOOo__0.oO__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oOOOo__0.oO__.().AutoSize = true;
			this.oOOOo__0.oO__.().BorderStyle = BorderStyle.None;
			this.oOOOo__0.oO__.().Location = new System.Drawing.Point(11, 368);
			this.oOOOo__0.oO__.().Name = "CheckBox1";
			this.oOOOo__0.oO__.().Size = new Size(60, 16);
			this.oOOOo__0.oO__.().TabIndex = 3;
			this.oOOOo__0.oO__.().Text = "方括号";
			this.oOOOo__0.oO__.().UseVisualStyleBackColor = true;
			this.oOOOo__0.oO__.().Value = null;
			this.O_.___0_.().Interval = 500;
			this.OooO__0O.oOOo0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OooO__0O.oOOo0.().ImagePadding = new Padding(0);
			this.OooO__0O.oOOo0.().Location = new System.Drawing.Point(112, 390);
			this.OooO__0O.oOOo0.().Name = "NumericUpDown1";
			this.OooO__0O.oOOo0.().Size = new Size(65, 19);
			this.OooO__0O.oOOo0.().TabIndex = 5;
			this.OooO__0O.oOOo0.().Tag = null;
			C1TextBox c1TextBox = this.OooO__0O.oOOo0.();
			int[] array = new int[4];
			array[0] = 1;
			c1TextBox.Value = new decimal(array);
			this.OooO__0O.oOOo0.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.O_O0.0O.().AllowDrop = true;
			this.O_O0.0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O_O0.0O.().Location = new System.Drawing.Point(185, 338);
			this.O_O0.0O.().Name = "btnInsertTable";
			this.O_O0.0O.().Size = new Size(98, 23);
			this.O_O0.0O.().TabIndex = 4;
			this.O_O0.0O.().Text = "插入关联子表";
			this.O_O0.0O.().UseVisualStyleBackColor = true;
			this.OooO__0O.oOOo0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OooO__0O.oOOo0.().AutoSize = true;
			this.OooO__0O.oOOo0.().BorderStyle = BorderStyle.None;
			this.OooO__0O.oOOo0.().Location = new System.Drawing.Point(11, 342);
			this.OooO__0O.oOOo0.().Name = "CheckBox2";
			this.OooO__0O.oOOo0.().Size = new Size(60, 16);
			this.OooO__0O.oOOo0.().TabIndex = 2;
			this.OooO__0O.oOOo0.().Text = "带标签";
			this.OooO__0O.oOOo0.().UseVisualStyleBackColor = true;
			this.OooO__0O.oOOo0.().Value = null;
			this.OooO__0O.oOOo0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OooO__0O.oOOo0.().AutoSize = true;
			this.OooO__0O.oOOo0.().Location = new System.Drawing.Point(11, 438);
			this.OooO__0O.oOOo0.().Name = "Label1";
			this.OooO__0O.oOOo0.().Size = new Size(197, 12);
			this.OooO__0O.oOOo0.().TabIndex = 9;
			this.OooO__0O.oOOo0.().Text = "提示2： 按Ctrl双击，插入统计标记";
			this.oOOOo__0.oO__.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oOOOo__0.oO__.().AutoSize = true;
			this.oOOOo__0.oO__.().Location = new System.Drawing.Point(11, 416);
			this.oOOOo__0.oO__.().Name = "Label2";
			this.oOOOo__0.oO__.().Size = new Size(203, 12);
			this.oOOOo__0.oO__.().TabIndex = 8;
			this.oOOOo__0.oO__.().Text = "提示1： 按Shift双击，插入图片标记";
			this.o_o_O0.0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o_o_O0.0O.().AutoSize = true;
			this.o_o_O0.0O.().Location = new System.Drawing.Point(11, 394);
			this.o_o_O0.0O.().Name = "Label3";
			this.o_o_O0.0O.().Size = new Size(95, 12);
			this.o_o_O0.0O.().TabIndex = 7;
			this.o_o_O0.0O.().Text = "关联子表行位置:";
			this.o.Ooo0o.().Anchor = AnchorStyles.Bottom;
			this.o.Ooo0o.().Location = new System.Drawing.Point(6, 462);
			this.o.Ooo0o.().Name = "btnsym1";
			this.o.Ooo0o.().Size = new Size(27, 23);
			this.o.Ooo0o.().TabIndex = 6;
			this.o.Ooo0o.().Text = "\"\"";
			this.o.Ooo0o.().UseVisualStyleBackColor = true;
			this.O0OO__._0_Ooo_.().Anchor = AnchorStyles.Bottom;
			this.O0OO__._0_Ooo_.().Location = new System.Drawing.Point(34, 462);
			this.O0OO__._0_Ooo_.().Name = "btnsym2";
			this.O0OO__._0_Ooo_.().Size = new Size(27, 23);
			this.O0OO__._0_Ooo_.().TabIndex = 7;
			this.O0OO__._0_Ooo_.().Text = "<>";
			this.O0OO__._0_Ooo_.().UseVisualStyleBackColor = true;
			this.O0.o0__.().Anchor = AnchorStyles.Bottom;
			this.O0.o0__.().Location = new System.Drawing.Point(90, 462);
			this.O0.o0__.().Name = "btnsym5";
			this.O0.o0__.().Size = new Size(27, 23);
			this.O0.o0__.().TabIndex = 9;
			this.O0.o0__.().Text = "+";
			this.O0.o0__.().UseVisualStyleBackColor = true;
			this.O._0oO.().Anchor = AnchorStyles.Bottom;
			this.O._0oO.().Location = new System.Drawing.Point(118, 462);
			this.O._0oO.().Name = "btnsym4";
			this.O._0oO.().Size = new Size(27, 23);
			this.O._0oO.().TabIndex = 10;
			this.O._0oO.().Text = "-";
			this.O._0oO.().UseVisualStyleBackColor = true;
			this.O0_o0O__00oo.O.().Anchor = AnchorStyles.Bottom;
			this.O0_o0O__00oo.O.().Location = new System.Drawing.Point(146, 462);
			this.O0_o0O__00oo.O.().Name = "btnsym6";
			this.O0_o0O__00oo.O.().Size = new Size(27, 23);
			this.O0_o0O__00oo.O.().TabIndex = 11;
			this.O0_o0O__00oo.O.().Text = "*";
			this.O0_o0O__00oo.O.().UseVisualStyleBackColor = true;
			this.o0__._0_o__Oo.().Anchor = AnchorStyles.Bottom;
			this.o0__._0_o__Oo.().Location = new System.Drawing.Point(174, 462);
			this.o0__._0_o__Oo.().Name = "btnsym7";
			this.o0__._0_o__Oo.().Size = new Size(27, 23);
			this.o0__._0_o__Oo.().TabIndex = 12;
			this.o0__._0_o__Oo.().Text = "/";
			this.o0__._0_o__Oo.().UseVisualStyleBackColor = true;
			this.Oo.OOo_.().Anchor = AnchorStyles.Bottom;
			this.Oo.OOo_.().Location = new System.Drawing.Point(62, 462);
			this.Oo.OOo_.().Name = "btnsym3";
			this.Oo.OOo_.().Size = new Size(27, 23);
			this.Oo.OOo_.().TabIndex = 8;
			this.Oo.OOo_.().Text = "[]";
			this.Oo.OOo_.().UseVisualStyleBackColor = true;
			this.o.0_OOOO0O_0.().Anchor = AnchorStyles.Bottom;
			this.o.0_OOOO0O_0.().Location = new System.Drawing.Point(202, 462);
			this.o.0_OOOO0O_0.().Name = "btnsym8";
			this.o.0_OOOO0O_0.().Size = new Size(27, 23);
			this.o.0_OOOO0O_0.().TabIndex = 13;
			this.o.0_OOOO0O_0.().Text = "=";
			this.o.0_OOOO0O_0.().UseVisualStyleBackColor = true;
			this.o0_Oo.0oo_o00.().Anchor = AnchorStyles.Bottom;
			this.o0_Oo.0oo_o00.().Location = new System.Drawing.Point(230, 462);
			this.o0_Oo.0oo_o00.().Name = "btnsym9";
			this.o0_Oo.0oo_o00.().Size = new Size(27, 23);
			this.o0_Oo.0oo_o00.().TabIndex = 15;
			this.o0_Oo.0oo_o00.().Text = ",";
			this.o0_Oo.0oo_o00.().UseVisualStyleBackColor = true;
			this.oOoOO_oOOo.o.().Anchor = AnchorStyles.Bottom;
			this.oOoOO_oOOo.o.().Location = new System.Drawing.Point(258, 462);
			this.oOoOO_oOOo.o.().Name = "btnsym10";
			this.oOoOO_oOOo.o.().Size = new Size(27, 23);
			this.oOoOO_oOOo.o.().TabIndex = 16;
			this.oOoOO_oOOo.o.().Text = "\\";
			this.oOoOO_oOOo.o.().UseVisualStyleBackColor = true;
			this.oO00._Oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO00._Oo.().Location = new System.Drawing.Point(8, 502);
			this.oO00._Oo.().Name = "Button1";
			this.oO00._Oo.().Size = new Size(60, 23);
			this.oO00._Oo.().TabIndex = 17;
			this.oO00._Oo.().Text = "转半角";
			this.oO00._Oo.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(294, 528);
			base.Controls.Add(this.oO00._Oo.());
			base.Controls.Add(this.oOoOO_oOOo.o.());
			base.Controls.Add(this.o0_Oo.0oo_o00.());
			base.Controls.Add(this.o.0_OOOO0O_0.());
			base.Controls.Add(this.Oo.OOo_.());
			base.Controls.Add(this.o0__._0_o__Oo.());
			base.Controls.Add(this.O0_o0O__00oo.O.());
			base.Controls.Add(this.O._0oO.());
			base.Controls.Add(this.O0.o0__.());
			base.Controls.Add(this.O0OO__._0_Ooo_.());
			base.Controls.Add(this.o.Ooo0o.());
			base.Controls.Add(this.o_o_O0.0O.());
			base.Controls.Add(this.oOOOo__0.oO__.());
			base.Controls.Add(this.OooO__0O.oOOo0.());
			base.Controls.Add(this.OooO__0O.oOOo0.());
			base.Controls.Add(this.O_O0.0O.());
			base.Controls.Add(this.OooO__0O.oOOo0.());
			base.Controls.Add(this.oOOOo__0.oO__.());
			base.Controls.Add(this.OooO__0O.oOOo0.());
			base.Controls.Add(this.OooO__0O.oOOo0.());
			base.Controls.Add(this.Oo_O0_0o0_.00.());
			base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.oO.0.OO.";
			base.ShowInTaskbar = false;
			this.Text = "Word报表模版辅助设计器";
			((ISupportInitialize)this.Oo_O0_0o0_.00.()).EndInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).EndInit();
			((ISupportInitialize)this.oOOOo__0.oO__.()).EndInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).EndInit();
			((ISupportInitialize)this.O_O0.0O.()).EndInit();
			((ISupportInitialize)this.OooO__0O.oOOo0.()).EndInit();
			((ISupportInitialize)this.o.Ooo0o.()).EndInit();
			((ISupportInitialize)this.O0OO__._0_Ooo_.()).EndInit();
			((ISupportInitialize)this.O0.o0__.()).EndInit();
			((ISupportInitialize)this.O._0oO.()).EndInit();
			((ISupportInitialize)this.O0_o0O__00oo.O.()).EndInit();
			((ISupportInitialize)this.o0__._0_o__Oo.()).EndInit();
			((ISupportInitialize)this.Oo.OOo_.()).EndInit();
			((ISupportInitialize)this.o.0_OOOO0O_0.()).EndInit();
			((ISupportInitialize)this.o0_Oo.0oo_o00.()).EndInit();
			((ISupportInitialize)this.oOoOO_oOOo.o.()).EndInit();
			((ISupportInitialize)this.oO00._Oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x002311C1 File Offset: 0x0022F3C1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O._o.;
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x002311CC File Offset: 0x0022F3CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOoo.00o_0.);
			C1Button o_O._o. = this.O_O._o.;
			if (o_O._o. != null)
			{
				o_O._o..Click -= value;
			}
			this.O_O._o. = A_0;
			o_O._o. = this.O_O._o.;
			if (o_O._o. != null)
			{
				o_O._o..Click += value;
			}
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x0023120F File Offset: 0x0022F40F
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x00231218 File Offset: 0x0022F418
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.oo.oO_O.);
			C1ComboBox oo.oO__oO0. = this.Oo.oO__oO0.;
			if (oo.oO__oO0. != null)
			{
				oo.oO__oO0..SelectedIndexChanged -= value;
			}
			this.Oo.oO__oO0. = A_0;
			oo.oO__oO0. = this.Oo.oO__oO0.;
			if (oo.oO__oO0. != null)
			{
				oo.oO__oO0..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x0023125B File Offset: 0x0022F45B
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004DBE RID: 19902 RVA: 0x00231264 File Offset: 0x0022F464
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.O_.___0_.);
			ListBox oo.oO__oO0. = this.Oo.oO__oO0.;
			if (oo.oO__oO0. != null)
			{
				oo.oO__oO0..MouseDoubleClick -= value;
			}
			this.Oo.oO__oO0. = A_0;
			oo.oO__oO0. = this.Oo.oO__oO0.;
			if (oo.oO__oO0. != null)
			{
				oo.oO__oO0..MouseDoubleClick += value;
			}
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x002312A7 File Offset: 0x0022F4A7
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x002312AF File Offset: 0x0022F4AF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x002312B8 File Offset: 0x0022F4B8
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O.oooo0.;
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x002312C0 File Offset: 0x0022F4C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.OO_o.0o0_0O0.);
			Timer o.oooo0. = this.O.oooo0.;
			if (o.oooo0. != null)
			{
				o.oooo0..Tick -= value;
			}
			this.O.oooo0. = A_0;
			o.oooo0. = this.O.oooo0.;
			if (o.oooo0. != null)
			{
				o.oooo0..Tick += value;
			}
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x00231303 File Offset: 0x0022F503
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x0023130B File Offset: 0x0022F50B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x00231314 File Offset: 0x0022F514
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0OO._oooO.;
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x0023131C File Offset: 0x0022F51C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_O0.0O.);
			C1Button oo0OO._oooO. = this.Oo0OO._oooO.;
			if (oo0OO._oooO. != null)
			{
				oo0OO._oooO..Click -= value;
			}
			this.Oo0OO._oooO. = A_0;
			oo0OO._oooO. = this.Oo0OO._oooO.;
			if (oo0OO._oooO. != null)
			{
				oo0OO._oooO..Click += value;
			}
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x0023135F File Offset: 0x0022F55F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo_o.O0.;
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x00231367 File Offset: 0x0022F567
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo_o.O0. = A_0;
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x00231370 File Offset: 0x0022F570
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x00231378 File Offset: 0x0022F578
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x00231381 File Offset: 0x0022F581
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_o.O0.;
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x00231389 File Offset: 0x0022F589
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_o.O0. = A_0;
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x00231392 File Offset: 0x0022F592
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO0oO.O00o_ooO.;
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x0023139A File Offset: 0x0022F59A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO0oO.O00o_ooO. = A_0;
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x002313A3 File Offset: 0x0022F5A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOoo00Oo._O.;
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x002313AC File Offset: 0x0022F5AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button oooo00Oo._O. = this.OOoo00Oo._O.;
			if (oooo00Oo._O. != null)
			{
				oooo00Oo._O..Click -= value;
			}
			this.OOoo00Oo._O. = A_0;
			oooo00Oo._O. = this.OOoo00Oo._O.;
			if (oooo00Oo._O. != null)
			{
				oooo00Oo._O..Click += value;
			}
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x002313EF File Offset: 0x0022F5EF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_.0ooO_O_.;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x002313F8 File Offset: 0x0022F5F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button o0_.0ooO_O_. = this.O0_.0ooO_O_.;
			if (o0_.0ooO_O_. != null)
			{
				o0_.0ooO_O_..Click -= value;
			}
			this.O0_.0ooO_O_. = A_0;
			o0_.0ooO_O_. = this.O0_.0ooO_O_.;
			if (o0_.0ooO_O_. != null)
			{
				o0_.0ooO_O_..Click += value;
			}
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x0023143B File Offset: 0x0022F63B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo__oO.0oO_.;
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x00231444 File Offset: 0x0022F644
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button oo__oO.0oO_. = this.Oo__oO.0oO_.;
			if (oo__oO.0oO_. != null)
			{
				oo__oO.0oO_..Click -= value;
			}
			this.Oo__oO.0oO_. = A_0;
			oo__oO.0oO_. = this.Oo__oO.0oO_.;
			if (oo__oO.0oO_. != null)
			{
				oo__oO.0oO_..Click += value;
			}
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x00231487 File Offset: 0x0022F687
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.000o_O___0.;
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x00231490 File Offset: 0x0022F690
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button o.000o_O___0. = this.O.000o_O___0.;
			if (o.000o_O___0. != null)
			{
				o.000o_O___0..Click -= value;
			}
			this.O.000o_O___0. = A_0;
			o.000o_O___0. = this.O.000o_O___0.;
			if (o.000o_O___0. != null)
			{
				o.000o_O___0..Click += value;
			}
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x002314D3 File Offset: 0x0022F6D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OO0_o__0Oo.O.;
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x002314DC File Offset: 0x0022F6DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button o_OO0_o__0Oo.O. = this.O_OO0_o__0Oo.O.;
			if (o_OO0_o__0Oo.O. != null)
			{
				o_OO0_o__0Oo.O..Click -= value;
			}
			this.O_OO0_o__0Oo.O. = A_0;
			o_OO0_o__0Oo.O. = this.O_OO0_o__0Oo.O.;
			if (o_OO0_o__0Oo.O. != null)
			{
				o_OO0_o__0Oo.O..Click += value;
			}
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x0023151F File Offset: 0x0022F71F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o_O00oOO.oo_.;
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x00231528 File Offset: 0x0022F728
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button o_o_O00oOO.oo_. = this.O_o_O00oOO.oo_.;
			if (o_o_O00oOO.oo_. != null)
			{
				o_o_O00oOO.oo_..Click -= value;
			}
			this.O_o_O00oOO.oo_. = A_0;
			o_o_O00oOO.oo_. = this.O_o_O00oOO.oo_.;
			if (o_o_O00oOO.oo_. != null)
			{
				o_o_O00oOO.oo_..Click += value;
			}
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x0023156B File Offset: 0x0022F76B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0.o0OO_.;
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x00231574 File Offset: 0x0022F774
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button c1Button = this.oO_0.o0OO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_0.o0OO_. = A_0;
			c1Button = this.oO_0.o0OO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x002315B7 File Offset: 0x0022F7B7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.OOO0_o__Ooo.;
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x002315C0 File Offset: 0x0022F7C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button oo.OOO0_o__Ooo. = this.Oo.OOO0_o__Ooo.;
			if (oo.OOO0_o__Ooo. != null)
			{
				oo.OOO0_o__Ooo..Click -= value;
			}
			this.Oo.OOO0_o__Ooo. = A_0;
			oo.OOO0_o__Ooo. = this.Oo.OOO0_o__Ooo.;
			if (oo.OOO0_o__Ooo. != null)
			{
				oo.OOO0_o__Ooo..Click += value;
			}
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x00231603 File Offset: 0x0022F803
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0o.000o_.;
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x0023160C File Offset: 0x0022F80C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button c1Button = this.o_0o.000o_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0o.000o_. = A_0;
			c1Button = this.o_0o.000o_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x0023164F File Offset: 0x0022F84F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_.00_.;
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x00231658 File Offset: 0x0022F858
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoOOO.o_.);
			C1Button o0_.00_. = this.O0_.00_.;
			if (o0_.00_. != null)
			{
				o0_.00_..Click -= value;
			}
			this.O0_.00_. = A_0;
			o0_.00_. = this.O0_.00_.;
			if (o0_.00_. != null)
			{
				o0_.00_..Click += value;
			}
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x0023169B File Offset: 0x0022F89B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0Oo.o_Oo_oO0.;
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x002316A4 File Offset: 0x0022F8A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o_o_0O._.);
			C1Button c1Button = this.o0Oo.o_Oo_oO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0Oo.o_Oo_oO0. = A_0;
			c1Button = this.o0Oo.o_Oo_oO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x002316E7 File Offset: 0x0022F8E7
		[CompilerGenerated]
		private static Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>()
		{
			return o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_.oO0oo.;
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x002316F0 File Offset: 0x0022F8F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private static void <<EMPTY_NAME>>(Microsoft.Office.Interop.Word.Application A_0)
		{
			ApplicationEvents4_QuitEventHandler applicationEvents4_QuitEventHandler = new ApplicationEvents4_QuitEventHandler(null, (UIntPtr)ldftn(OoOoO.O0OOO0o0.));
			Microsoft.Office.Interop.Word.Application application = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_.oO0oo.;
			if (application != null)
			{
				application.Quit -= applicationEvents4_QuitEventHandler;
			}
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_.oO0oo. = A_0;
			application = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_.oO0oo.;
			if (application != null)
			{
				application.Quit += applicationEvents4_QuitEventHandler;
			}
		}

		// Token: 0x06004DE7 RID: 19943
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetForegroundWindow(int A_0);

		// Token: 0x06004DE8 RID: 19944
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetActiveWindow(int A_0);

		// Token: 0x06004DE9 RID: 19945 RVA: 0x00231730 File Offset: 0x0022F930
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			try
			{
				if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.() != null && (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible || !o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible))
				{
					try
					{
						foreach (object obj in o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents)
						{
							((Document)obj).Save();
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					object objectValue;
					object objectValue2;
					object objectValue3;
					if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents.Count > 0)
					{
						Documents documents = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents;
						objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
						objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
						documents.Close(ref objectValue, ref objectValue2, ref objectValue3);
					}
					_Application application = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.();
					objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
					objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
					objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					application.Quit(ref objectValue3, ref objectValue2, ref objectValue);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x0023184C File Offset: 0x0022FA4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			object objectValue;
			object objectValue2;
			object objectValue3;
			try
			{
				if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.() != null && (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible || !o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible))
				{
					try
					{
						foreach (object obj in o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents)
						{
							((Document)obj).Saved = true;
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents.Count > 0)
					{
						Documents documents = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents;
						objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
						objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
						documents.Close(ref objectValue, ref objectValue2, ref objectValue3);
					}
					_Application application = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.();
					objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
					objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
					objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					application.Quit(ref objectValue3, ref objectValue2, ref objectValue);
					System.Windows.Forms.Application.DoEvents();
					System.Windows.Forms.Application.DoEvents();
					System.Windows.Forms.Application.DoEvents();
					o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.O_.___0_.(null);
					GC.Collect();
					GC.Collect();
					GC.Collect();
					GC.Collect();
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			this.O.oooo0. = OO_00oOO.MainTable;
			base.TopMost = true;
			base.Location = new System.Drawing.Point((int)(SysInfo.ScreenWidth - (long)base.Width - 30L), 60);
			this.OooO__0O.oOOo0.().Items.Add(OO_00oOO.MainTable.Name);
			this.OooO__0O.oOOo0.().SelectedIndex = 0;
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.O_.___0_.(new ApplicationClass());
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().WindowState = WdWindowState.wdWindowStateMaximize;
			Documents documents2 = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents;
			objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
			objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue4 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue5 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue6 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue7 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue8 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue9 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue10 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue11 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue12 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue13 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue14 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue15 = RuntimeHelpers.GetObjectValue(Missing.Value);
			documents2.Open(ref this.O.oooo0., ref objectValue, ref objectValue2, ref objectValue3, ref objectValue4, ref objectValue5, ref objectValue6, ref objectValue7, ref objectValue8, ref objectValue9, ref objectValue10, ref objectValue11, ref objectValue12, ref objectValue13, ref objectValue14, ref objectValue15);
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible = true;
			System.Windows.Forms.Application.DoEvents();
			try
			{
				foreach (object obj2 in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj2;
					if (Operators.CompareString(dataRelation.ParentTable.TableName, OO_00oOO.MainTable.Name, true) == 0)
					{
						if (!this.OooO__0O.oOOo0.().Items.Contains(dataRelation.ChildTable.TableName))
						{
							this.OooO__0O.oOOo0.().Items.Add(dataRelation.ChildTable.TableName);
							this.O.oooo0..Add(dataRelation.ChildTable.TableName);
						}
					}
					else if (Operators.CompareString(dataRelation.ChildTable.TableName, OO_00oOO.MainTable.Name, true) == 0 && !this.OooO__0O.oOOo0.().Items.Contains(dataRelation.ParentTable.TableName))
					{
						this.OooO__0O.oOOo0.().Items.Add(dataRelation.ParentTable.TableName);
						this.OO000O0.OO..Add(dataRelation.ParentTable.TableName);
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			if (this.OooO__0O.oOOo0.().SelectedIndex == -1)
			{
				this.OooO__0O.oOOo0.().SelectedIndex = 0;
			}
			if (this.O.oooo0..Count == 0)
			{
				this.O_O0.0O.().Enabled = false;
			}
			this.Oo0OO._oooO.();
			this.O_.___0_.().Enabled = true;
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x00231CA0 File Offset: 0x0022FEA0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				if (!o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Visible)
				{
					base.Close();
					this.O_.___0_.().Enabled = false;
				}
			}
			catch (Exception ex)
			{
				base.Close();
				this.O_.___0_.().Enabled = false;
			}
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x00231D00 File Offset: 0x0022FF00
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = OO_00oOO.ProjectPath + "Reports\\";
			if (!OO_00oOO.FileSys.DirectoryExists(text))
			{
				OO_00oOO.FileSys.CreateDirectory(text);
			}
			string text2 = text + OO_00oOO.FileSys.GetName(this.O.oooo0..ToString());
			object obj2;
			if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents.Count > 1)
			{
				try
				{
					foreach (object obj in o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents)
					{
						Document document = (Document)obj;
						if (Operators.CompareString(document.FullName, text2, true) == 0)
						{
							_Document document2 = document;
							object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
							object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
							obj2 = RuntimeHelpers.GetObjectValue(Missing.Value);
							document2.Close(ref objectValue, ref objectValue2, ref obj2);
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			if (OO_00oOO.FileSys.FileExists(text2) && OO_00oOO.FileIsOpened(text2))
			{
				MessageBox.Show("目标报表文件已经被其它进程打开，生成的报表将存为一个临时文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				text2 = Path.GetTempFileName();
			}
			this.Oo_O0_0o0_.00.().Enabled = false;
			Documents documents = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents;
			obj2 = 1;
			documents[ref obj2].Save();
			WordReport wordReport = new WordReport(OO_00oOO.MainTable, RuntimeHelpers.GetObjectValue(this.O.oooo0.), text2);
			wordReport.Build();
			wordReport.Quit();
			object obj3 = text2;
			if (o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.() != null)
			{
				Documents documents2 = o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Documents;
				obj2 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue4 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue5 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue6 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue7 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue8 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue9 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue10 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue11 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue12 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue13 = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue14 = RuntimeHelpers.GetObjectValue(Missing.Value);
				documents2.Open(ref obj3, ref obj2, ref objectValue2, ref objectValue, ref objectValue3, ref objectValue4, ref objectValue5, ref objectValue6, ref objectValue7, ref objectValue8, ref objectValue9, ref objectValue10, ref objectValue11, ref objectValue12, ref objectValue13, ref objectValue14);
				this.Oo_O0_0o0_.00.().Enabled = true;
				return;
			}
			base.Close();
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x00231F70 File Offset: 0x00230170
		public o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o(string A_0)
		{
			base.FormClosing += this.o_o_o_0O._.;
			base.Load += this.o_o0O0o00.o.;
			base.FormClosed += this.o_o_o_0O._.;
			this.O.oooo0. = new List<string>();
			this.OO000O0.OO. = new List<string>();
			this.o_._00_.();
			this.O.oooo0. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "Office2016White");
			Main.O0.oOO00..O_00_ooO_o_.O.("MacBlue", new object[]
			{
				this.Oo_O0_0o0_.00.()
			});
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x00232010 File Offset: 0x00230210
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OooO__0O.oOOo0.().Items.Clear();
			try
			{
				foreach (DataCol dataCol in OO_00oOO.DataTables[this.OooO__0O.oOOo0.().SelectedItem.ToString()].DataCols)
				{
					this.OooO__0O.oOOo0.().Items.Add(dataCol.Name);
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.OooO__0O.oOOo0.().SelectedIndex = 0;
			if (Operators.CompareString(this.OooO__0O.oOOo0.().Text, this.O.oooo0..Name, true) == 0)
			{
				this.OooO__0O.oOOo0.().Items.Add("<Index>");
			}
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x002320D8 File Offset: 0x002302D8
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (this.OooO__0O.oOOo0.().SelectedItem != null)
			{
				string text = "";
				if (this.OooO__0O.oOOo0.().Checked)
				{
					text = this.OooO__0O.oOOo0.().SelectedItem.ToString() + ": ";
				}
				if (Operators.CompareString(this.OooO__0O.oOOo0.().Text, this.O.oooo0..Name, true) == 0)
				{
					if (Control.ModifierKeys == Keys.Control)
					{
						MessageBox.Show("只有子表才能插入统计标记!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (Control.ModifierKeys == Keys.Shift)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = "[&" + this.OooO__0O.oOOo0.().SelectedItem.ToString() + ",48,48]";
					}
					else if (!this.oOOOo__0.oO__.().Checked)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = this.OooO__0O.oOOo0.().SelectedItem.ToString();
					}
					else
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = text + "[" + this.OooO__0O.oOOo0.().SelectedItem.ToString() + "]";
					}
				}
				else if (this.O.oooo0..Contains(this.OooO__0O.oOOo0.().Text))
				{
					if (Control.ModifierKeys == Keys.Control)
					{
						if (OO_00oOO.Tables[this.OooO__0O.oOOo0.().Text].Cols[this.OooO__0O.oOOo0.().SelectedItem.ToString()].IsNumeric())
						{
							o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
							{
								"[%",
								this.OooO__0O.oOOo0.().Text,
								",Sum(",
								this.OooO__0O.oOOo0.().SelectedItem.ToString(),
								")]"
							});
						}
						else
						{
							o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
							{
								"[%",
								this.OooO__0O.oOOo0.().Text,
								",Count(",
								this.OooO__0O.oOOo0.().SelectedItem.ToString(),
								")]"
							});
						}
					}
					else if (Control.ModifierKeys == Keys.Shift)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
						{
							text,
							"[@&",
							this.OooO__0O.oOOo0.().Text,
							",",
							this.OooO__0O.oOOo0.().SelectedItem.ToString(),
							",",
							Conversions.ToString(Conversions.ToInteger(this.OooO__0O.oOOo0.().Value)),
							",48,48]"
						});
					}
					else if (!this.oOOOo__0.oO__.().Checked)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = this.OooO__0O.oOOo0.().SelectedItem.ToString();
					}
					else
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
						{
							text,
							"[@",
							this.OooO__0O.oOOo0.().Text,
							",",
							this.OooO__0O.oOOo0.().SelectedItem.ToString(),
							",",
							Conversions.ToString(Conversions.ToInteger(this.OooO__0O.oOOo0.().Value)),
							"]"
						});
					}
				}
				else if (this.OO000O0.OO..Contains(this.OooO__0O.oOOo0.().Text))
				{
					if (Control.ModifierKeys == Keys.Control)
					{
						MessageBox.Show("只有子表才能插入统计标记!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (Control.ModifierKeys == Keys.Shift)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
						{
							text,
							"[@&",
							this.OooO__0O.oOOo0.().Text,
							",",
							this.OooO__0O.oOOo0.().SelectedItem.ToString(),
							",48,48]"
						});
					}
					else if (!this.oOOOo__0.oO__.().Checked)
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = this.OooO__0O.oOOo0.().SelectedItem.ToString();
					}
					else
					{
						o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = string.Concat(new string[]
						{
							text,
							"[@",
							this.OooO__0O.oOOo0.().Text,
							",",
							this.OooO__0O.oOOo0.().SelectedItem.ToString(),
							"]"
						});
					}
				}
				this.Oo0OO._oooO.();
			}
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x00232584 File Offset: 0x00230784
		private void <<EMPTY_NAME>>()
		{
			int num = OO_00oOO.FindAppWindow(OO_00oOO.FileSys.GetName(this.O.oooo0..ToString()));
			if (num > 0)
			{
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.SetForegroundWindow(num);
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.SetActiveWindow(num);
			}
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x002325BE File Offset: 0x002307BE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new o\u3002\u3000\u3002(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.(), this.O.oooo0.).ShowDialog();
		}

		// Token: 0x06004DF2 RID: 19954 RVA: 0x002325D6 File Offset: 0x002307D6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = ((Button)A_0).Text;
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x002325F2 File Offset: 0x002307F2
		private static void <<EMPTY_NAME>>()
		{
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.O_.___0_.(null);
		}

		// Token: 0x06004DF4 RID: 19956 RVA: 0x002325FC File Offset: 0x002307FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text, "", true) > 0)
			{
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = Strings.StrConv(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text, VbStrConv.Narrow, 0);
			}
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x0023264B File Offset: 0x0023084B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001FBA RID: 8122
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001FBB RID: 8123
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FBC RID: 8124
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001FBD RID: 8125
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001FBE RID: 8126
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001FBF RID: 8127
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04001FC0 RID: 8128
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001FC1 RID: 8129
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FC2 RID: 8130
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001FC3 RID: 8131
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FC4 RID: 8132
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FC5 RID: 8133
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FC6 RID: 8134
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FC7 RID: 8135
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FC8 RID: 8136
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FC9 RID: 8137
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCA RID: 8138
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCB RID: 8139
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCC RID: 8140
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCD RID: 8141
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCE RID: 8142
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FCF RID: 8143
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FD0 RID: 8144
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FD1 RID: 8145
		[CompilerGenerated]
		private static Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>;

		// Token: 0x04001FD2 RID: 8146
		private object <<EMPTY_NAME>>;

		// Token: 0x04001FD3 RID: 8147
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001FD4 RID: 8148
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001FD5 RID: 8149
		private List<string> <<EMPTY_NAME>>;
	}
}
