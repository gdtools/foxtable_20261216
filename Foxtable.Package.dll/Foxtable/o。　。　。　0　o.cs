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
	// Token: 0x02000463 RID: 1123
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o : Form
	{
		// Token: 0x06004AFE RID: 19198 RVA: 0x001F9308 File Offset: 0x001F7508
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

		// Token: 0x06004AFF RID: 19199 RVA: 0x001F9348 File Offset: 0x001F7548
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

		// Token: 0x06004B00 RID: 19200 RVA: 0x001FA1F9 File Offset: 0x001F83F9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O._o.;
		}

		// Token: 0x06004B01 RID: 19201 RVA: 0x001FA204 File Offset: 0x001F8404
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

		// Token: 0x06004B02 RID: 19202 RVA: 0x001FA247 File Offset: 0x001F8447
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x001FA250 File Offset: 0x001F8450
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

		// Token: 0x06004B04 RID: 19204 RVA: 0x001FA293 File Offset: 0x001F8493
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x001FA29C File Offset: 0x001F849C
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

		// Token: 0x06004B06 RID: 19206 RVA: 0x001FA2DF File Offset: 0x001F84DF
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x001FA2E7 File Offset: 0x001F84E7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004B08 RID: 19208 RVA: 0x001FA2F0 File Offset: 0x001F84F0
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O.oooo0.;
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x001FA2F8 File Offset: 0x001F84F8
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

		// Token: 0x06004B0A RID: 19210 RVA: 0x001FA33B File Offset: 0x001F853B
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x001FA343 File Offset: 0x001F8543
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004B0C RID: 19212 RVA: 0x001FA34C File Offset: 0x001F854C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0OO._oooO.;
		}

		// Token: 0x06004B0D RID: 19213 RVA: 0x001FA354 File Offset: 0x001F8554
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

		// Token: 0x06004B0E RID: 19214 RVA: 0x001FA397 File Offset: 0x001F8597
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo_o.O0.;
		}

		// Token: 0x06004B0F RID: 19215 RVA: 0x001FA39F File Offset: 0x001F859F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo_o.O0. = A_0;
		}

		// Token: 0x06004B10 RID: 19216 RVA: 0x001FA3A8 File Offset: 0x001F85A8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo.oO__oO0.;
		}

		// Token: 0x06004B11 RID: 19217 RVA: 0x001FA3B0 File Offset: 0x001F85B0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo.oO__oO0. = A_0;
		}

		// Token: 0x06004B12 RID: 19218 RVA: 0x001FA3B9 File Offset: 0x001F85B9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_o.O0.;
		}

		// Token: 0x06004B13 RID: 19219 RVA: 0x001FA3C1 File Offset: 0x001F85C1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_o.O0. = A_0;
		}

		// Token: 0x06004B14 RID: 19220 RVA: 0x001FA3CA File Offset: 0x001F85CA
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO0oO.O00o_ooO.;
		}

		// Token: 0x06004B15 RID: 19221 RVA: 0x001FA3D2 File Offset: 0x001F85D2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO0oO.O00o_ooO. = A_0;
		}

		// Token: 0x06004B16 RID: 19222 RVA: 0x001FA3DB File Offset: 0x001F85DB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOoo00Oo._O.;
		}

		// Token: 0x06004B17 RID: 19223 RVA: 0x001FA3E4 File Offset: 0x001F85E4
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

		// Token: 0x06004B18 RID: 19224 RVA: 0x001FA427 File Offset: 0x001F8627
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_.0ooO_O_.;
		}

		// Token: 0x06004B19 RID: 19225 RVA: 0x001FA430 File Offset: 0x001F8630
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

		// Token: 0x06004B1A RID: 19226 RVA: 0x001FA473 File Offset: 0x001F8673
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo__oO.0oO_.;
		}

		// Token: 0x06004B1B RID: 19227 RVA: 0x001FA47C File Offset: 0x001F867C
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

		// Token: 0x06004B1C RID: 19228 RVA: 0x001FA4BF File Offset: 0x001F86BF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.000o_O___0.;
		}

		// Token: 0x06004B1D RID: 19229 RVA: 0x001FA4C8 File Offset: 0x001F86C8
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

		// Token: 0x06004B1E RID: 19230 RVA: 0x001FA50B File Offset: 0x001F870B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OO0_o__0Oo.O.;
		}

		// Token: 0x06004B1F RID: 19231 RVA: 0x001FA514 File Offset: 0x001F8714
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

		// Token: 0x06004B20 RID: 19232 RVA: 0x001FA557 File Offset: 0x001F8757
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o_O00oOO.oo_.;
		}

		// Token: 0x06004B21 RID: 19233 RVA: 0x001FA560 File Offset: 0x001F8760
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

		// Token: 0x06004B22 RID: 19234 RVA: 0x001FA5A3 File Offset: 0x001F87A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_0.o0OO_.;
		}

		// Token: 0x06004B23 RID: 19235 RVA: 0x001FA5AC File Offset: 0x001F87AC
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

		// Token: 0x06004B24 RID: 19236 RVA: 0x001FA5EF File Offset: 0x001F87EF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.OOO0_o__Ooo.;
		}

		// Token: 0x06004B25 RID: 19237 RVA: 0x001FA5F8 File Offset: 0x001F87F8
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

		// Token: 0x06004B26 RID: 19238 RVA: 0x001FA63B File Offset: 0x001F883B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0o.000o_.;
		}

		// Token: 0x06004B27 RID: 19239 RVA: 0x001FA644 File Offset: 0x001F8844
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

		// Token: 0x06004B28 RID: 19240 RVA: 0x001FA687 File Offset: 0x001F8887
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_.00_.;
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x001FA690 File Offset: 0x001F8890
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

		// Token: 0x06004B2A RID: 19242 RVA: 0x001FA6D3 File Offset: 0x001F88D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0Oo.o_Oo_oO0.;
		}

		// Token: 0x06004B2B RID: 19243 RVA: 0x001FA6DC File Offset: 0x001F88DC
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

		// Token: 0x06004B2C RID: 19244 RVA: 0x001FA71F File Offset: 0x001F891F
		[CompilerGenerated]
		private static Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>()
		{
			return o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_.oO0oo.;
		}

		// Token: 0x06004B2D RID: 19245 RVA: 0x001FA728 File Offset: 0x001F8928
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

		// Token: 0x06004B2E RID: 19246
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetForegroundWindow(int A_0);

		// Token: 0x06004B2F RID: 19247
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetActiveWindow(int A_0);

		// Token: 0x06004B30 RID: 19248 RVA: 0x001FA768 File Offset: 0x001F8968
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

		// Token: 0x06004B31 RID: 19249 RVA: 0x001FA884 File Offset: 0x001F8A84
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

		// Token: 0x06004B32 RID: 19250 RVA: 0x001FACD8 File Offset: 0x001F8ED8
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

		// Token: 0x06004B33 RID: 19251 RVA: 0x001FAD38 File Offset: 0x001F8F38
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

		// Token: 0x06004B34 RID: 19252 RVA: 0x001FAFA8 File Offset: 0x001F91A8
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

		// Token: 0x06004B35 RID: 19253 RVA: 0x001FB048 File Offset: 0x001F9248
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

		// Token: 0x06004B36 RID: 19254 RVA: 0x001FB110 File Offset: 0x001F9310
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

		// Token: 0x06004B37 RID: 19255 RVA: 0x001FB5BC File Offset: 0x001F97BC
		private void <<EMPTY_NAME>>()
		{
			int num = OO_00oOO.FindAppWindow(OO_00oOO.FileSys.GetName(this.O.oooo0..ToString()));
			if (num > 0)
			{
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.SetForegroundWindow(num);
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.SetActiveWindow(num);
			}
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x001FB5F6 File Offset: 0x001F97F6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new o\u3002\u3000\u3002(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.(), this.O.oooo0.).ShowDialog();
		}

		// Token: 0x06004B39 RID: 19257 RVA: 0x001FB60E File Offset: 0x001F980E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = ((Button)A_0).Text;
		}

		// Token: 0x06004B3A RID: 19258 RVA: 0x001FB62A File Offset: 0x001F982A
		private static void <<EMPTY_NAME>>()
		{
			o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.O_.___0_.(null);
		}

		// Token: 0x06004B3B RID: 19259 RVA: 0x001FB634 File Offset: 0x001F9834
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text, "", true) > 0)
			{
				o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text = Strings.StrConv(o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o.o_o_o_0O._.().Selection.Text, VbStrConv.Narrow, 0);
			}
		}

		// Token: 0x06004B3C RID: 19260 RVA: 0x001FB683 File Offset: 0x001F9883
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001ECA RID: 7882
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001ECB RID: 7883
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001ECC RID: 7884
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001ECD RID: 7885
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001ECE RID: 7886
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001ECF RID: 7887
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04001ED0 RID: 7888
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001ED1 RID: 7889
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001ED2 RID: 7890
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001ED3 RID: 7891
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001ED4 RID: 7892
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001ED5 RID: 7893
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001ED6 RID: 7894
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001ED7 RID: 7895
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001ED8 RID: 7896
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001ED9 RID: 7897
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDA RID: 7898
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDB RID: 7899
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDC RID: 7900
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDD RID: 7901
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDE RID: 7902
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EDF RID: 7903
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EE0 RID: 7904
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EE1 RID: 7905
		[CompilerGenerated]
		private static Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>;

		// Token: 0x04001EE2 RID: 7906
		private object <<EMPTY_NAME>>;

		// Token: 0x04001EE3 RID: 7907
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001EE4 RID: 7908
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001EE5 RID: 7909
		private List<string> <<EMPTY_NAME>>;
	}
}
