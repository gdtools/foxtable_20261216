using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004CA RID: 1226
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 : Form
	{
		// Token: 0x060050B4 RID: 20660 RVA: 0x0023A9B8 File Offset: 0x00238BB8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_00O.O. != null)
				{
					this.o_00O.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x0023A9F8 File Offset: 0x00238BF8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_00O.O. = new Container();
			this.o.oO0.(new SplitContainer());
			this.o.0OoO0.(new C1Button());
			this.o0oOo.000oo_o.(new C1Button());
			this.o0.O0o.(new C1Button());
			this.oO.0_o00.(new C1Button());
			this.oo.0o.(new C1Button());
			this.o_0.o__.(new C1Button());
			this.oO0O0._0_.(new ListBox());
			this.oO0O0._0_.(new C1DockingTab());
			this.OoO_.00_.(new C1DockingTabPage());
			this.oO0O0._0_.(new PropertyGrid());
			this.oO0O0._0_.(new C1DockingTabPage());
			this.o_oo_o0.O0.(new SplitContainer());
			this.OoO_.00_.(new PropertyGrid());
			this.o_oo_o0.O0.(new RichTextBox());
			this.O_.OOO00oOooo.(new C1Button());
			this.oO0O0._0_.(new ContextMenuStrip(this.o_00O.O.));
			this.oo0_O_o0._.(new C1Button());
			this.o0._0__0oO0.(new C1Button());
			this.OoO_.00_.(new ContextMenuStrip(this.o_00O.O.));
			this.oO_o0oOo_oOO._.(new C1Button());
			this.O_._oOOo_o.().Panel1.SuspendLayout();
			this.O_._oOOo_o.().Panel2.SuspendLayout();
			this.O_._oOOo_o.().SuspendLayout();
			((ISupportInitialize)this.O0o00OO_.__.()).BeginInit();
			this.O0o00OO_.__.().SuspendLayout();
			this.oO000.o0O0.().SuspendLayout();
			this.O0o00OO_.__.().SuspendLayout();
			this.o_00_.O__O.().Panel1.SuspendLayout();
			this.o_00_.O__O.().Panel2.SuspendLayout();
			this.o_00_.O__O.().SuspendLayout();
			base.SuspendLayout();
			this.O_._oOOo_o.().Location = new Point(12, 12);
			this.O_._oOOo_o.().Name = "SplitContainer1";
			this.O_._oOOo_o.().Panel1.Controls.Add(this.o0_O0._.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.O0.00_oO.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.oo0o_O._o00o__.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.o.o0__.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.O0o00OO_.__.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.oooO_OoO0._.());
			this.O_._oOOo_o.().Panel1.Controls.Add(this.O_._oOOo_o.());
			this.O_._oOOo_o.().Panel2.Controls.Add(this.O0o00OO_.__.());
			this.O_._oOOo_o.().Size = new Size(564, 351);
			this.O_._oOOo_o.().SplitterDistance = 220;
			this.O_._oOOo_o.().TabIndex = 0;
			this.o0_O0._.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.o0_O0._.().Location = new Point(171, 138);
			this.o0_O0._.().Name = "btnCopy";
			this.o0_O0._.().Size = new Size(44, 23);
			this.o0_O0._.().TabIndex = 6;
			this.o0_O0._.().Text = "复制";
			this.o0_O0._.().UseVisualStyleBackColor = true;
			this.O0.00_oO.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.O0.00_oO.().Location = new Point(171, 110);
			this.O0.00_oO.().Name = "btnMove";
			this.O0.00_oO.().Size = new Size(44, 23);
			this.O0.00_oO.().TabIndex = 5;
			this.O0.00_oO.().Text = "转移";
			this.O0.00_oO.().UseVisualStyleBackColor = true;
			this.oo0o_O._o00o__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oo0o_O._o00o__.().Location = new Point(171, 29);
			this.oo0o_O._o00o__.().Name = "btnDelete";
			this.oo0o_O._o00o__.().Size = new Size(44, 22);
			this.oo0o_O._o00o__.().TabIndex = 4;
			this.oo0o_O._o00o__.().Text = "删除";
			this.oo0o_O._o00o__.().UseVisualStyleBackColor = true;
			this.o.o0__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.o.o0__.().Location = new Point(171, 0);
			this.o.o0__.().Name = "btnAddItem";
			this.o.o0__.().Size = new Size(44, 24);
			this.o.o0__.().TabIndex = 3;
			this.o.o0__.().Text = "增加";
			this.o.o0__.().UseVisualStyleBackColor = true;
			this.O0o00OO_.__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.O0o00OO_.__.().Location = new Point(171, 83);
			this.O0o00OO_.__.().Name = "btnMoveDown";
			this.O0o00OO_.__.().Size = new Size(44, 22);
			this.O0o00OO_.__.().TabIndex = 2;
			this.O0o00OO_.__.().UseVisualStyleBackColor = true;
			this.oooO_OoO0._.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oooO_OoO0._.().Location = new Point(171, 56);
			this.oooO_OoO0._.().Name = "btnMoveUp";
			this.oooO_OoO0._.().Size = new Size(44, 22);
			this.oooO_OoO0._.().TabIndex = 1;
			this.oooO_OoO0._.().UseVisualStyleBackColor = true;
			this.O_._oOOo_o.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O_._oOOo_o.().FormattingEnabled = true;
			this.O_._oOOo_o.().IntegralHeight = false;
			this.O_._oOOo_o.().ItemHeight = 12;
			this.O_._oOOo_o.().Location = new Point(0, 0);
			this.O_._oOOo_o.().Name = "ItemList";
			this.O_._oOOo_o.().Size = new Size(169, 351);
			this.O_._oOOo_o.().TabIndex = 0;
			this.O0o00OO_.__.().BorderStyle = BorderStyle.None;
			this.O0o00OO_.__.().Controls.Add(this.oO000.o0O0.());
			this.O0o00OO_.__.().Controls.Add(this.O0o00OO_.__.());
			this.O0o00OO_.__.().Dock = DockStyle.Fill;
			this.O0o00OO_.__.().Location = new Point(0, 0);
			this.O0o00OO_.__.().Name = "C1DockingTab1";
			this.O0o00OO_.__.().Size = new Size(340, 351);
			this.O0o00OO_.__.().TabIndex = 0;
			this.O0o00OO_.__.().TabsSpacing = 0;
			this.O0o00OO_.__.().TabStyle = TabStyleEnum.WindowsXP;
			this.O0o00OO_.__.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.O0o00OO_.__.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oO000.o0O0.().Controls.Add(this.O_._oOOo_o.());
			this.oO000.o0O0.().Location = new Point(0, 25);
			this.oO000.o0O0.().Name = "C1DockingTabPage1";
			this.oO000.o0O0.().Size = new Size(340, 326);
			this.oO000.o0O0.().TabIndex = 0;
			this.oO000.o0O0.().Text = "属性";
			this.O_._oOOo_o.().Dock = DockStyle.Fill;
			this.O_._oOOo_o.().Location = new Point(0, 0);
			this.O_._oOOo_o.().Name = "PropertyGrid1";
			this.O_._oOOo_o.().Size = new Size(340, 326);
			this.O_._oOOo_o.().TabIndex = 0;
			this.O_._oOOo_o.().ToolbarVisible = false;
			this.O0o00OO_.__.().Controls.Add(this.o_00_.O__O.());
			this.O0o00OO_.__.().Location = new Point(0, 25);
			this.O0o00OO_.__.().Name = "C1DockingTabPage2";
			this.O0o00OO_.__.().Size = new Size(340, 326);
			this.O0o00OO_.__.().TabIndex = 1;
			this.O0o00OO_.__.().Text = "事件";
			this.o_00_.O__O.().Dock = DockStyle.Fill;
			this.o_00_.O__O.().Location = new Point(0, 0);
			this.o_00_.O__O.().Name = "SplitContainer2";
			this.o_00_.O__O.().Orientation = Orientation.Horizontal;
			this.o_00_.O__O.().Panel1.Controls.Add(this.o_00_.O__O.());
			this.o_00_.O__O.().Panel2.Controls.Add(this.O_._oOOo_o.());
			this.o_00_.O__O.().Size = new Size(340, 326);
			this.o_00_.O__O.().SplitterDistance = 209;
			this.o_00_.O__O.().TabIndex = 1;
			this.o_00_.O__O.().Dock = DockStyle.Fill;
			this.o_00_.O__O.().Location = new Point(0, 0);
			this.o_00_.O__O.().Name = "PropertyGrid2";
			this.o_00_.O__O.().Size = new Size(340, 209);
			this.o_00_.O__O.().TabIndex = 1;
			this.o_00_.O__O.().ToolbarVisible = false;
			this.O_._oOOo_o.().BorderStyle = BorderStyle.FixedSingle;
			this.O_._oOOo_o.().Dock = DockStyle.Fill;
			this.O_._oOOo_o.().Location = new Point(0, 0);
			this.O_._oOOo_o.().Name = "txtCode";
			this.O_._oOOo_o.().ReadOnly = true;
			this.O_._oOOo_o.().Size = new Size(340, 113);
			this.O_._oOOo_o.().TabIndex = 0;
			this.O_._oOOo_o.().Text = "";
			this.O_._oOOo_o.().WordWrap = false;
			this.oo.00Oo0ooO.().Location = new Point(12, 383);
			this.oo.00Oo0ooO.().Name = "btnPreview";
			this.oo.00Oo0ooO.().Size = new Size(75, 23);
			this.oo.00Oo0ooO.().TabIndex = 3;
			this.oo.00Oo0ooO.().Text = "预览";
			this.oo.00Oo0ooO.().UseVisualStyleBackColor = true;
			this.O0o00OO_.__.().Name = "ContextMenuStrip1";
			this.O0o00OO_.__.().Size = new Size(61, 4);
			this.o.oO__O0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o.oO__O0.().Location = new Point(501, 383);
			this.o.oO__O0.().Name = "btnClose";
			this.o.oO__O0.().Size = new Size(75, 23);
			this.o.oO__O0.().TabIndex = 17;
			this.o.oO__O0.().Tag = "pF5mMoKwO0QA4YUf9VDPmQ==";
			this.o.oO__O0.().Text = "取消";
			this.o.oO__O0.().UseVisualStyleBackColor = true;
			this.Ooo.o0_OOo_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Ooo.o0_OOo_.().Location = new Point(420, 383);
			this.Ooo.o0_OOo_.().Name = "btnOK";
			this.Ooo.o0_OOo_.().Size = new Size(75, 23);
			this.Ooo.o0_OOo_.().TabIndex = 16;
			this.Ooo.o0_OOo_.().Text = "确定";
			this.Ooo.o0_OOo_.().UseVisualStyleBackColor = true;
			this.oO000.o0O0.().Name = "ContextMenuStrip2";
			this.oO000.o0O0.().Size = new Size(61, 4);
			this.O0.o_O_0oo_o0_.().Location = new Point(94, 383);
			this.O0.o_O_0oo_o0_.().Name = "btnApply";
			this.O0.o_O_0oo_o0_.().Size = new Size(75, 23);
			this.O0.o_O_0oo_o0_.().TabIndex = 18;
			this.O0.o_O_0oo_o0_.().Text = "应用";
			this.O0.o_O_0oo_o0_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(588, 418);
			base.Controls.Add(this.O0.o_O_0oo_o0_.());
			base.Controls.Add(this.o.oO__O0.());
			base.Controls.Add(this.Ooo.o0_OOo_.());
			base.Controls.Add(this.O_._oOOo_o.());
			base.Controls.Add(this.oo.00Oo0ooO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0_O.0O.0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.Tag = "fUHg6lDLPWmmLJJ7+Cy6fsEib2L104N4STXJohiFow0SHiC7Tlg7tA==";
			this.Text = "RibbonMenu项目设计器";
			this.O_._oOOo_o.().Panel1.ResumeLayout(false);
			this.O_._oOOo_o.().Panel2.ResumeLayout(false);
			this.O_._oOOo_o.().ResumeLayout(false);
			((ISupportInitialize)this.O0o00OO_.__.()).EndInit();
			this.O0o00OO_.__.().ResumeLayout(false);
			this.oO000.o0O0.().ResumeLayout(false);
			this.O0o00OO_.__.().ResumeLayout(false);
			this.o_00_.O__O.().Panel1.ResumeLayout(false);
			this.o_00_.O__O.().Panel2.ResumeLayout(false);
			this.o_00_.O__O.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x0023B6A1 File Offset: 0x002398A1
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x0023B6A9 File Offset: 0x002398A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x0023B6B2 File Offset: 0x002398B2
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x060050B9 RID: 20665 RVA: 0x0023B6BA File Offset: 0x002398BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x060050BA RID: 20666 RVA: 0x0023B6C3 File Offset: 0x002398C3
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x0023B6CB File Offset: 0x002398CB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x0023B6D4 File Offset: 0x002398D4
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x0023B6DC File Offset: 0x002398DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x060050BE RID: 20670 RVA: 0x0023B6E5 File Offset: 0x002398E5
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x060050BF RID: 20671 RVA: 0x0023B6F0 File Offset: 0x002398F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.O_._oOOo_o.);
			PropertyGrid propertyGrid = this.o_00O.O.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o_00O.O. = A_0;
			propertyGrid = this.o_00O.O.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x060050C0 RID: 20672 RVA: 0x0023B733 File Offset: 0x00239933
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oOO_0000.0.;
		}

		// Token: 0x060050C1 RID: 20673 RVA: 0x0023B73B File Offset: 0x0023993B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oOO_0000.0. = A_0;
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x0023B744 File Offset: 0x00239944
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x060050C3 RID: 20675 RVA: 0x0023B74C File Offset: 0x0023994C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.OO_oO.0o00_oO0. = A_0;
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x0023B755 File Offset: 0x00239955
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x0023B760 File Offset: 0x00239960
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.O_._oOOo_o.);
			SelectedGridItemChangedEventHandler value2 = new SelectedGridItemChangedEventHandler(this.O_._oOOo_o.);
			PropertyGrid oo_oO.0o00_oO0. = this.OO_oO.0o00_oO0.;
			if (oo_oO.0o00_oO0. != null)
			{
				oo_oO.0o00_oO0..PropertyValueChanged -= value;
				oo_oO.0o00_oO0..SelectedGridItemChanged -= value2;
			}
			this.OO_oO.0o00_oO0. = A_0;
			oo_oO.0o00_oO0. = this.OO_oO.0o00_oO0.;
			if (oo_oO.0o00_oO0. != null)
			{
				oo_oO.0o00_oO0..PropertyValueChanged += value;
				oo_oO.0o00_oO0..SelectedGridItemChanged += value2;
			}
		}

		// Token: 0x060050C6 RID: 20678 RVA: 0x0023B7BE File Offset: 0x002399BE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x0023B7C8 File Offset: 0x002399C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.OOo00O_o.);
			C1Button o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..Click -= value;
			}
			this.O.0OOOo. = A_0;
			o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..Click += value;
			}
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x0023B80B File Offset: 0x00239A0B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.oO0.;
		}

		// Token: 0x060050C9 RID: 20681 RVA: 0x0023B814 File Offset: 0x00239A14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0oo.O_.);
			C1Button c1Button = this.o.oO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.oO0. = A_0;
			c1Button = this.o.oO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060050CA RID: 20682 RVA: 0x0023B857 File Offset: 0x00239A57
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__o.Oo00oo0o.;
		}

		// Token: 0x060050CB RID: 20683 RVA: 0x0023B860 File Offset: 0x00239A60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__O__.oO0_0.);
			C1Button c1Button = this.o__o.Oo00oo0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__o.Oo00oo0o. = A_0;
			c1Button = this.o__o.Oo00oo0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060050CC RID: 20684 RVA: 0x0023B8A3 File Offset: 0x00239AA3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__OO00.Ooo_O_.;
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x0023B8AC File Offset: 0x00239AAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0o0.0000.);
			C1Button o__OO00.Ooo_O_. = this.O__OO00.Ooo_O_.;
			if (o__OO00.Ooo_O_. != null)
			{
				o__OO00.Ooo_O_..Click -= value;
			}
			this.O__OO00.Ooo_O_. = A_0;
			o__OO00.Ooo_O_. = this.O__OO00.Ooo_O_.;
			if (o__OO00.Ooo_O_. != null)
			{
				o__OO00.Ooo_O_..Click += value;
			}
		}

		// Token: 0x060050CE RID: 20686 RVA: 0x0023B8EF File Offset: 0x00239AEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_o__.O_OO0_.;
		}

		// Token: 0x060050CF RID: 20687 RVA: 0x0023B8F8 File Offset: 0x00239AF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOo_0_.__oo.);
			C1Button c1Button = this.oO_o__.O_OO0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_o__.O_OO0_. = A_0;
			c1Button = this.oO_o__.O_OO0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060050D0 RID: 20688 RVA: 0x0023B93B File Offset: 0x00239B3B
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x060050D1 RID: 20689 RVA: 0x0023B944 File Offset: 0x00239B44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			ToolStripItemClickedEventHandler value = new ToolStripItemClickedEventHandler(this.oOO000Oo.0Oo_.);
			ContextMenuStrip o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..ItemClicked -= value;
			}
			this.O.0OOOo. = A_0;
			o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..ItemClicked += value;
			}
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x0023B987 File Offset: 0x00239B87
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._o0O.;
		}

		// Token: 0x060050D3 RID: 20691 RVA: 0x0023B990 File Offset: 0x00239B90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.oOooO_Oo0o.);
			C1Button c1Button = this.o._o0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._o0O. = A_0;
			c1Button = this.o._o0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060050D4 RID: 20692 RVA: 0x0023B9D3 File Offset: 0x00239BD3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oO0.__OooO.;
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x0023B9DC File Offset: 0x00239BDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.O0.);
			C1Button o0oO0.__OooO. = this.O0oO0.__OooO.;
			if (o0oO0.__OooO. != null)
			{
				o0oO0.__OooO..Click -= value;
			}
			this.O0oO0.__OooO. = A_0;
			o0oO0.__OooO. = this.O0oO0.__OooO.;
			if (o0oO0.__OooO. != null)
			{
				o0oO0.__OooO..Click += value;
			}
		}

		// Token: 0x060050D6 RID: 20694 RVA: 0x0023BA1F File Offset: 0x00239C1F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_Oo0Oo.O.;
		}

		// Token: 0x060050D7 RID: 20695 RVA: 0x0023BA28 File Offset: 0x00239C28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Ooo._O0o0.);
			C1Button o0_Oo0Oo.O. = this.O0_Oo0Oo.O.;
			if (o0_Oo0Oo.O. != null)
			{
				o0_Oo0Oo.O..Click -= value;
			}
			this.O0_Oo0Oo.O. = A_0;
			o0_Oo0Oo.O. = this.O0_Oo0Oo.O.;
			if (o0_Oo0Oo.O. != null)
			{
				o0_Oo0Oo.O..Click += value;
			}
		}

		// Token: 0x060050D8 RID: 20696 RVA: 0x0023BA6B File Offset: 0x00239C6B
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x060050D9 RID: 20697 RVA: 0x0023BA74 File Offset: 0x00239C74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			ToolStripItemClickedEventHandler value = new ToolStripItemClickedEventHandler(this.OOo._0.);
			ContextMenuStrip oo_oO.0o00_oO0. = this.OO_oO.0o00_oO0.;
			if (oo_oO.0o00_oO0. != null)
			{
				oo_oO.0o00_oO0..ItemClicked -= value;
			}
			this.OO_oO.0o00_oO0. = A_0;
			oo_oO.0o00_oO0. = this.OO_oO.0o00_oO0.;
			if (oo_oO.0o00_oO0. != null)
			{
				oo_oO.0o00_oO0..ItemClicked += value;
			}
		}

		// Token: 0x060050DA RID: 20698 RVA: 0x0023BAB7 File Offset: 0x00239CB7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_00ooO.o_.;
		}

		// Token: 0x060050DB RID: 20699 RVA: 0x0023BAC0 File Offset: 0x00239CC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_._o.);
			C1Button oo_00ooO.o_. = this.Oo_00ooO.o_.;
			if (oo_00ooO.o_. != null)
			{
				oo_00ooO.o_..Click -= value;
			}
			this.Oo_00ooO.o_. = A_0;
			oo_00ooO.o_. = this.Oo_00ooO.o_.;
			if (oo_00ooO.o_. != null)
			{
				oo_00ooO.o_..Click += value;
			}
		}

		// Token: 0x060050DC RID: 20700 RVA: 0x0023BB03 File Offset: 0x00239D03
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x060050DD RID: 20701 RVA: 0x0023BB0B File Offset: 0x00239D0B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x060050DE RID: 20702 RVA: 0x0023BB14 File Offset: 0x00239D14
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOO0_O0O0.o_o.;
		}

		// Token: 0x060050DF RID: 20703 RVA: 0x0023BB1C File Offset: 0x00239D1C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.oO_OOO.);
			C1Button c1Button = this.oOOO0_O0O0.o_o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOOO0_O0O0.o_o. = A_0;
			c1Button = this.oOOO0_O0O0.o_o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060050E0 RID: 20704 RVA: 0x0023BB5F File Offset: 0x00239D5F
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x060050E1 RID: 20705 RVA: 0x0023BB68 File Offset: 0x00239D68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.O_.Oo_o.);
			CurrencyManager o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..CurrentChanged -= value;
			}
			this.O.0OOOo. = A_0;
			o.0OOOo. = this.O.0OOOo.;
			if (o.0OOOo. != null)
			{
				o.0OOOo..CurrentChanged += value;
			}
		}

		// Token: 0x060050E2 RID: 20706 RVA: 0x0023BBAC File Offset: 0x00239DAC
		public O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(DataRow A_0, RibbonPaneEnum A_1, Form A_2)
		{
			base.Activated += this.oo0.O.;
			base.FormClosed += this.OOo0O._.;
			base.FormClosing += this.OOo0O._.;
			base.Load += this.OO0Oo_.0O.;
			this.o_00O.O. = new DataSet();
			this.OO_O__o.O. = RibbonPaneEnum.Left;
			int num2;
			int num4;
			object obj;
			try
			{
				IL_60:
				int num = 1;
				this.o0O__0_.O.();
				IL_68:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_7F:
				num = 3;
				Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
				{
					this.O0o00OO_.__.()
				});
				IL_9F:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_A6:
				num = 5;
				this.OO.ooOoOO0O0. = A_2;
				IL_AF:
				num = 6;
				this.OO_O__o.O. = A_0;
				IL_B8:
				num = 7;
				this.OO_O__o.O. = A_1;
				IL_C1:
				num = 8;
				if (A_0 != null)
				{
					goto IL_195;
				}
				IL_C9:
				num = 9;
				this.OO_O__o.O. = O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000.o.o_0o0o__Oo..oOo0O.OO..DataTable.DefaultView.ToTable();
				IL_EB:
				num = 10;
				if (A_1 != RibbonPaneEnum.Left)
				{
					goto IL_11E;
				}
				IL_F1:
				num = 11;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(5), "Index", DataViewRowState.CurrentRows);
				goto IL_189;
				IL_11E:
				num = 13;
				if (A_1 != RibbonPaneEnum.Right)
				{
					goto IL_156;
				}
				IL_125:
				num = 14;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(128), "Index", DataViewRowState.CurrentRows);
				goto IL_189;
				IL_156:
				num = 16;
				if (A_1 != RibbonPaneEnum.Bottom)
				{
					goto IL_189;
				}
				IL_15D:
				num = 17;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(37), "Index", DataViewRowState.CurrentRows);
				IL_189:
				num = 18;
				this.OO_O__o.O. = RibbonItemTypeEnum.Ribbon;
				goto IL_20C;
				IL_195:
				num = 20;
				this.OO_O__o.O. = A_0.Table.DefaultView.ToTable();
				IL_1AE:
				num = 21;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[ParentKey] = '" + this.OO_O__o.O.["Key"].ToString() + "' And [Pane] = " + Conversions.ToString((int)A_1), "Index", DataViewRowState.CurrentRows);
				IL_1F3:
				num = 22;
				this.OO_O__o.O. = (RibbonItemTypeEnum)Conversions.ToInteger(A_0["Type"]);
				IL_20C:
				num = 23;
				Thread thread = new Thread(new ThreadStart(OooOOo.o0Oo0_0_O.o0O.));
				IL_221:
				num = 24;
				thread.Start();
				IL_22A:
				num = 25;
				this.OO_O__o.O..PrimaryKey = new DataColumn[]
				{
					this.OO_O__o.O..Columns["Key"]
				};
				IL_256:
				num = 26;
				this.o_00O.O..Tables.Add(this.OO_O__o.O.);
				IL_26F:
				num = 27;
				this.o_00O.O..Relations.Add("Ribbon", this.OO_O__o.O..Columns["Key"], this.OO_O__o.O..Columns["ParentKey"]);
				IL_2B2:
				num = 28;
				this.O_._oOOo_o.().DataSource = this.OO_O__o.O.;
				IL_2C6:
				num = 29;
				this.O_._oOOo_o.().DisplayMember = "Name";
				IL_2D9:
				num = 30;
				this.oO0O0._0_.((CurrencyManager)this.BindingContext[this.OO_O__o.O.]);
				IL_2F8:
				num = 31;
				this.OO_O__o.O..AcceptChanges();
				IL_306:
				num = 32;
				if (this.OO_O__o.O. != null)
				{
					goto IL_32F;
				}
				IL_311:
				num = 33;
				this.O0.00_oO.().Visible = false;
				IL_320:
				num = 34;
				this.o0_O0._.().Visible = false;
				IL_32F:
				goto IL_40D;
				IL_334:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_3CE:
				goto IL_402;
				IL_3D0:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_3E0:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3D0;
			}
			IL_402:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_40D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060050E3 RID: 20707 RVA: 0x0023BFEC File Offset: 0x0023A1EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO_O__o.O.)
			{
				this.OO_O__o.O. = false;
				if (this.OO_O__o.O. != null)
				{
					O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)this.OO_O__o.O.;
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO_O__o.O. = true;
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.ShowDialog();
				}
			}
		}

		// Token: 0x060050E4 RID: 20708 RVA: 0x0023C020 File Offset: 0x0023A220
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			int num2;
			int num5;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (this.OO_oO.0o00_oO0.)
				{
					goto IL_1D1;
				}
				IL_0D:
				num = 3;
				Main.O0.oOO00..O.O_____00.(base.Controls);
				IL_1F:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_26:
				num = 5;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					o__Oo__OOO0_.oo00__O0_._oO.(base.Tag.ToString(), "Ribbon", "Ribbon"),
					oooOo.oO_OOo._O0o.
				});
				IL_74:
				num = 6;
				if (dataRow == null)
				{
					goto IL_1D1;
				}
				IL_7C:
				num = 7;
				string s = dataRow["Config"].ToString();
				IL_90:
				num = 8;
				int num3;
				int.TryParse(s, out num3);
				IL_9C:
				num = 9;
				int length = MethodBase.GetCurrentMethod().Name.Length;
				IL_B0:
				num = 10;
				if (num3 <= length / 4 - 10)
				{
					goto IL_1D1;
				}
				IL_C1:
				num = 11;
				MethodInfo method = typeof(Table).GetMethod(o__Oo__OOO0_.oo00__O0_._oO.(this.o.oO__O0.().Tag.ToString(), "Ribbon", "Ribbon"), BindingFlags.Static | BindingFlags.NonPublic);
				IL_F6:
				num = 12;
				if (Conversions.ToBoolean(method.Invoke(null, null)))
				{
					goto IL_1D1;
				}
				IL_10C:
				num = 13;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()];
				IL_125:
				num = 14;
				dataTable.DataSet.EnforceConstraints = false;
				IL_135:
				num = 15;
				DataRow[] array = dataTable.Select("[Type] = " + Conversions.ToString(229));
				IL_155:
				num = 16;
				foreach (DataRow dataRow2 in array)
				{
					IL_168:
					num = 17;
					dataRow2["Type"] = byte.MaxValue;
					IL_181:
					num = 18;
				}
				IL_192:
				num = 19;
				dataRow["Config"] = num3 - 5;
				IL_1A9:
				num = 20;
				OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
				IL_1B4:
				num = 21;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_1D1:
				goto IL_27B;
				IL_1D6:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_23C:
				goto IL_270;
				IL_23E:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_24E:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_23E;
			}
			IL_270:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_27B:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060050E5 RID: 20709 RVA: 0x0023C2CC File Offset: 0x0023A4CC
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (A_1.CloseReason == CloseReason.UserClosing && !this.OO_oO.0o00_oO0.)
			{
				this.Ooo.o0_OOo_.().PerformClick();
			}
		}

		// Token: 0x060050E6 RID: 20710 RVA: 0x0023C2EC File Offset: 0x0023A4EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.OO_oO.0o00_oO0.)
			{
				this.oooO_OoO0._.().Image = a.OOO_0._.().ToBitmap();
				this.O0o00OO_.__.().Image = a.O._0___.().ToBitmap();
				this.O_.Oo_o.(null, null);
				this.OO_O__o.O..AcceptChanges();
				return;
			}
			this.OO_oO.0o00_oO0. = false;
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x0023C348 File Offset: 0x0023A548
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ContextMenuStrip contextMenuStrip = this.O0o00OO_.__.();
			contextMenuStrip.Items.Clear();
			RibbonItemTypeEnum oo_O__o.O. = this.OO_O__o.O.;
			if (oo_O__o.O. <= RibbonItemTypeEnum.Gallery)
			{
				switch (oo_O__o.O.)
				{
				case RibbonItemTypeEnum.Ribbon:
					if (this.OO_O__o.O. == RibbonPaneEnum.Left)
					{
						this.O.oO_OOO.(RibbonItemTypeEnum.Tab);
						return;
					}
					if (this.OO_O__o.O. == RibbonPaneEnum.Right)
					{
						this.O.oO_OOO.(RibbonItemTypeEnum.ContextMenu);
						return;
					}
					if (this.OO_O__o.O. == RibbonPaneEnum.Bottom)
					{
						this.O.oO_OOO.(RibbonItemTypeEnum.TopTab);
						return;
					}
					return;
				case RibbonItemTypeEnum.ApplicationMenu:
					switch (this.OO_O__o.O.)
					{
					case RibbonPaneEnum.Left:
						contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
						contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
						contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
						contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
						contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
						contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
						this.oOO000Oo.0Oo_.();
						this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
						return;
					case RibbonPaneEnum.Right:
						contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
						contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
						contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
						this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
						return;
					case RibbonPaneEnum.Bottom:
						this.O.oO_OOO.(RibbonItemTypeEnum.Button);
						return;
					default:
						return;
					}
					break;
				case RibbonItemTypeEnum.QAT:
					contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
					contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
					contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
					contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
					contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
					contextMenuStrip.Items.Add("组合框").Tag = RibbonItemTypeEnum.ComboBox;
					contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
					contextMenuStrip.Items.Add("字体选择框").Tag = RibbonItemTypeEnum.FontComboBox;
					contextMenuStrip.Items.Add("检查框").Tag = RibbonItemTypeEnum.CheckBox;
					this.oOO000Oo.0Oo_.();
					this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
					return;
				case RibbonItemTypeEnum.ConfigBar:
				case RibbonItemTypeEnum.Group:
				case RibbonItemTypeEnum.ToolBar:
					break;
				case RibbonItemTypeEnum.PaperList:
				case RibbonItemTypeEnum.WindowList:
				case RibbonItemTypeEnum.Button:
				case RibbonItemTypeEnum.CheckBox:
				case RibbonItemTypeEnum.ColorPicker:
				case RibbonItemTypeEnum.TextBox:
				case RibbonItemTypeEnum.Label:
				case RibbonItemTypeEnum.Separator:
					return;
				case RibbonItemTypeEnum.Tab:
					this.O.oO_OOO.(RibbonItemTypeEnum.Group);
					return;
				case RibbonItemTypeEnum.ToggleGroup:
					this.O.oO_OOO.(RibbonItemTypeEnum.ToggleButton);
					return;
				case RibbonItemTypeEnum.ComboBox:
				{
					RibbonPaneEnum oo_O__o.O.2 = this.OO_O__o.O.;
					if (oo_O__o.O.2 == RibbonPaneEnum.Left)
					{
						contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
						contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
						this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
						return;
					}
					if (oo_O__o.O.2 != RibbonPaneEnum.Right)
					{
						return;
					}
					contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
					contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
					contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
					contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
					contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
					contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
					contextMenuStrip.Items.Add("组合框").Tag = RibbonItemTypeEnum.ComboBox;
					contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
					this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
					return;
				}
				case RibbonItemTypeEnum.FontComboBox:
					contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
					contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
					contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
					contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
					contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
					contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
					contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
					this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
					return;
				case RibbonItemTypeEnum.MenuButton:
				case RibbonItemTypeEnum.SplitButton:
					contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
					contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
					contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
					contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
					contextMenuStrip.Items.Add("Gallery").Tag = RibbonItemTypeEnum.Gallery;
					contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
					contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
					contextMenuStrip.Items.Add("组合框").Tag = RibbonItemTypeEnum.ComboBox;
					contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
					this.oOO000Oo.0Oo_.();
					this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
					return;
				default:
				{
					if (oo_O__o.O. != RibbonItemTypeEnum.Gallery)
					{
						return;
					}
					RibbonPaneEnum oo_O__o.O.3 = this.OO_O__o.O.;
					if (oo_O__o.O.3 == RibbonPaneEnum.Left)
					{
						contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
						contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
						contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
						contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
						contextMenuStrip.Items.Add("Gallery").Tag = RibbonItemTypeEnum.Gallery;
						contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
						contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
						contextMenuStrip.Items.Add("组合框").Tag = RibbonItemTypeEnum.ComboBox;
						contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
						this.oOO000Oo.0Oo_.();
						this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
						return;
					}
					if (oo_O__o.O.3 == RibbonPaneEnum.Right)
					{
						this.O.oO_OOO.(RibbonItemTypeEnum.GalleryItem);
						return;
					}
					return;
				}
				}
			}
			else if (oo_O__o.O. - RibbonItemTypeEnum.TopToolBar > 1)
			{
				switch (oo_O__o.O.)
				{
				case RibbonItemTypeEnum.ContextMenu:
				case RibbonItemTypeEnum.ContextCommandMenu:
					contextMenuStrip.Items.Add("标准项目").Tag = RibbonItemTypeEnum.ContextCommand;
					contextMenuStrip.Items.Add("子菜单").Tag = RibbonItemTypeEnum.ContextCommandMenu;
					this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
					return;
				case RibbonItemTypeEnum.ContextCommand:
					this.O.oO_OOO.(RibbonItemTypeEnum.ContextCommand);
					return;
				default:
					return;
				}
			}
			contextMenuStrip.Items.Add("标准按钮").Tag = RibbonItemTypeEnum.Button;
			contextMenuStrip.Items.Add("组合按钮").Tag = RibbonItemTypeEnum.SplitButton;
			contextMenuStrip.Items.Add("状态按钮").Tag = RibbonItemTypeEnum.ToggleButton;
			contextMenuStrip.Items.Add("菜单按钮").Tag = RibbonItemTypeEnum.MenuButton;
			contextMenuStrip.Items.Add("分割条").Tag = RibbonItemTypeEnum.Separator;
			contextMenuStrip.Items.Add("标签").Tag = RibbonItemTypeEnum.Label;
			contextMenuStrip.Items.Add("组合框").Tag = RibbonItemTypeEnum.ComboBox;
			contextMenuStrip.Items.Add("检查框").Tag = RibbonItemTypeEnum.CheckBox;
			contextMenuStrip.Items.Add("文本框").Tag = RibbonItemTypeEnum.TextBox;
			contextMenuStrip.Items.Add("日期输入框").Tag = RibbonItemTypeEnum.DatePicker;
			contextMenuStrip.Items.Add("数值输入框").Tag = RibbonItemTypeEnum.NumericBox;
			contextMenuStrip.Items.Add("时间输入框").Tag = RibbonItemTypeEnum.TimePicker;
			contextMenuStrip.Items.Add("字体选择框").Tag = RibbonItemTypeEnum.FontComboBox;
			contextMenuStrip.Items.Add("颜色选取按钮").Tag = RibbonItemTypeEnum.ColorPicker;
			contextMenuStrip.Items.Add("滑动条").Tag = RibbonItemTypeEnum.TrackBar;
			contextMenuStrip.Items.Add("进度条").Tag = RibbonItemTypeEnum.ProgressBar;
			if (this.OO_O__o.O. == RibbonItemTypeEnum.Group)
			{
				contextMenuStrip.Items.Add("工具栏").Tag = RibbonItemTypeEnum.ToolBar;
			}
			contextMenuStrip.Items.Add("Gallery").Tag = RibbonItemTypeEnum.Gallery;
			this.oOO000Oo.0Oo_.();
			this.O0o00OO_.__.().Show(this.o.o0__.(), new Point(0, this.o.o0__.().Height));
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x0023CE74 File Offset: 0x0023B074
		private void <<EMPTY_NAME>>()
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("自动列表");
			ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("窗口列表");
			toolStripMenuItem2.Tag = RibbonItemTypeEnum.WindowList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
			ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem("纸张类型");
			toolStripMenuItem3.Tag = RibbonItemTypeEnum.PaperList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem3);
			ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem("视图列表");
			toolStripMenuItem4.Tag = RibbonItemTypeEnum.TableViewList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem4);
			ToolStripMenuItem toolStripMenuItem5 = new ToolStripMenuItem("分组统计列历史表");
			toolStripMenuItem5.Tag = RibbonItemTypeEnum.GroupTableList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem5);
			ToolStripMenuItem toolStripMenuItem6 = new ToolStripMenuItem("交叉统计历史列表");
			toolStripMenuItem6.Tag = RibbonItemTypeEnum.CrossTableList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem6);
			ToolStripMenuItem toolStripMenuItem7 = new ToolStripMenuItem("汇总模式历史列表");
			toolStripMenuItem7.Tag = RibbonItemTypeEnum.SubtotalModeList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem7);
			ToolStripMenuItem toolStripMenuItem8 = new ToolStripMenuItem("Excel报表列表");
			toolStripMenuItem8.Tag = RibbonItemTypeEnum.ExcelReportList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem8);
			ToolStripMenuItem toolStripMenuItem9 = new ToolStripMenuItem("word文章列表");
			toolStripMenuItem9.Tag = RibbonItemTypeEnum.WordReportList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem9);
			ToolStripMenuItem toolStripMenuItem10 = new ToolStripMenuItem("专业报表列表");
			toolStripMenuItem10.Tag = RibbonItemTypeEnum.CodeReportList;
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem10);
			toolStripMenuItem2.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem3.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem4.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem5.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem6.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem7.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem8.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem10.Click += this.O_ooOO.Oo0.;
			toolStripMenuItem9.Click += this.O_ooOO.Oo0.;
			this.O0o00OO_.__.().Items.Add(toolStripMenuItem);
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x0023D0A4 File Offset: 0x0023B2A4
		private void <<EMPTY_NAME>>(RibbonItemTypeEnum A_0)
		{
			DataRow dataRow = this.OO_O__o.O..NewRow();
			dataRow["Key"] = ShareLibriay.GetRandString(8);
			dataRow["Type"] = A_0;
			dataRow["Pane"] = this.OO_O__o.O.;
			dataRow["Code"] = "";
			object objectValue = RuntimeHelpers.GetObjectValue(this.OO_O__o.O..Compute("max(index)", ""));
			if (objectValue != DBNull.Value)
			{
				dataRow["Index"] = Conversions.ToInteger(objectValue) + 1;
			}
			else
			{
				dataRow["Index"] = 1;
			}
			dataRow["Name"] = O__OO0__O.o_o__0._Oo.(this.OO_O__o.O., this.OO_O__o.O..Columns["Name"], RibbonBase.OoO000o0O._O.(A_0));
			dataRow["Property"] = "Text\v" + dataRow["Name"].ToString();
			if (this.OO_O__o.O. != null)
			{
				dataRow["ParentKey"] = RuntimeHelpers.GetObjectValue(this.OO_O__o.O.["Key"]);
			}
			this.OO_O__o.O..Rows.Add(dataRow);
			this.O_._oOOo_o.().SelectedIndex = this.O_._oOOo_o.().Items.Count - 1;
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x0023D1FF File Offset: 0x0023B3FF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oO_OOO.((RibbonItemTypeEnum)Conversions.ToInteger(((ToolStripMenuItem)A_0).Tag));
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x0023D217 File Offset: 0x0023B417
		private void <<EMPTY_NAME>>(object A_0, ToolStripItemClickedEventArgs A_1)
		{
			if (A_1.ClickedItem.Tag != null)
			{
				this.O.oO_OOO.((RibbonItemTypeEnum)Conversions.ToInteger(A_1.ClickedItem.Tag));
			}
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x0023D23C File Offset: 0x0023B43C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0o00OO_.__.().Position < 0 || this.O0o00OO_.__.().Current == null)
			{
				this.O_._oOOo_o.().SelectedObject = null;
				this.o_00_.O__O.().SelectedObject = null;
				return;
			}
			object obj = null;
			DataRow row = ((DataRowView)this.O0o00OO_.__.().Current).Row;
			RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(row["Type"]);
			switch (ribbonItemTypeEnum)
			{
			case RibbonItemTypeEnum.PaperList:
				obj = new RibbonPaperList(row);
				break;
			case RibbonItemTypeEnum.Tab:
				obj = new RibbonTab(row);
				break;
			case RibbonItemTypeEnum.WindowList:
				obj = new RibbonWindowList(row);
				break;
			case RibbonItemTypeEnum.Group:
				obj = new RibbonGroup(row);
				break;
			case RibbonItemTypeEnum.ToggleGroup:
				obj = new RibbonToggleGroup(row);
				break;
			case RibbonItemTypeEnum.ToolBar:
				obj = new RibbonToolBar(row);
				break;
			case RibbonItemTypeEnum.Button:
				obj = new RibbonButton(row);
				break;
			case RibbonItemTypeEnum.CheckBox:
				obj = new RibbonCheckBox(row);
				break;
			case RibbonItemTypeEnum.ColorPicker:
				obj = new RibbonColorPicker(row);
				break;
			case RibbonItemTypeEnum.ComboBox:
				obj = new RibbonComboBox(row);
				break;
			case RibbonItemTypeEnum.TextBox:
				obj = new RibbonTextBox(row);
				break;
			case RibbonItemTypeEnum.FontComboBox:
				obj = new RibbonFontComboBox(row);
				break;
			case RibbonItemTypeEnum.Label:
				obj = new RibbonLabel(row);
				break;
			case RibbonItemTypeEnum.MenuButton:
				obj = new RibbonMenuButton(row);
				break;
			case RibbonItemTypeEnum.Separator:
				obj = new RibbonSeparator(row);
				break;
			case RibbonItemTypeEnum.SplitButton:
				obj = new RibbonSplitButton(row);
				break;
			case RibbonItemTypeEnum.ToggleButton:
				obj = new RibbonToggleButton(row);
				break;
			case RibbonItemTypeEnum.TableViewList:
				obj = new RibbonTableViewList(row);
				break;
			case RibbonItemTypeEnum.GroupTableList:
				obj = new RibbonGroupTableList(row);
				break;
			case RibbonItemTypeEnum.CrossTableList:
				obj = new RibbonCrossTableList(row);
				break;
			case RibbonItemTypeEnum.SubtotalModeList:
				obj = new RibbonSubtotalModeList(row);
				break;
			case RibbonItemTypeEnum.ExcelReportList:
				obj = new RibbonExcelReportList(row);
				break;
			case RibbonItemTypeEnum.CodeReportList:
				obj = new RibbonCodeReportList(row);
				break;
			case RibbonItemTypeEnum.DatePicker:
				obj = new RibbonDatePicker(row);
				break;
			case RibbonItemTypeEnum.NumericBox:
				obj = new RibbonNumericBox(row);
				break;
			case RibbonItemTypeEnum.ProgressBar:
				obj = new RibbonProgressBar(row);
				break;
			case RibbonItemTypeEnum.WordReportList:
				obj = new RibbonWordReportList(row);
				break;
			case RibbonItemTypeEnum.Gallery:
				obj = new RibbonGallery(row);
				break;
			case RibbonItemTypeEnum.GalleryItem:
				obj = new RibbonGalleryItem(row);
				break;
			case RibbonItemTypeEnum.TimePicker:
				obj = new RibbonTimePicker(row);
				break;
			case RibbonItemTypeEnum.TrackBar:
				obj = new RibbonTrackBar(row);
				break;
			case RibbonItemTypeEnum.TopToolBar:
			case RibbonItemTypeEnum.BottomToolBar:
				break;
			case RibbonItemTypeEnum.TopTab:
				obj = new RibbonTopTab(row);
				break;
			default:
				switch (ribbonItemTypeEnum)
				{
				case RibbonItemTypeEnum.ContextMenu:
					obj = new ContextMenu(row);
					break;
				case RibbonItemTypeEnum.ContextCommand:
					obj = new ContextCommand(row);
					break;
				case RibbonItemTypeEnum.ContextCommandMenu:
					obj = new ContextCommandMenu(row);
					break;
				}
				break;
			}
			try
			{
				if (obj != null)
				{
					this.O_._oOOo_o.().SelectedObject = new Oo0000O_oO0(RuntimeHelpers.GetObjectValue(obj), new string[0], false, false);
					this.o_00_.O__O.().SelectedObject = new Oo0000O_oO0(RuntimeHelpers.GetObjectValue(obj), new string[0], false, true);
				}
				else
				{
					this.O_._oOOo_o.().SelectedObject = null;
					this.o_00_.O__O.().SelectedObject = null;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x0023D544 File Offset: 0x0023B744
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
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
				if (A_0 != this.o_00_.O__O.())
				{
					goto IL_31;
				}
				IL_12:
				num2 = 3;
				this.O_._oOOo_o.(RuntimeHelpers.GetObjectValue(A_0), new SelectedGridItemChangedEventArgs(null, this.o_00_.O__O.().SelectedGridItem));
				IL_31:
				num2 = 4;
				DataRow row = ((DataRowView)this.O0o00OO_.__.().Current).Row;
				IL_49:
				num2 = 5;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "LargeImage", true) != 0 && Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "SmallImage", true) != 0)
				{
					goto IL_13D;
				}
				IL_88:
				num2 = 6;
				RibbonItem ribbonItem = (RibbonItem)((Oo0000O_oO0)this.O_._oOOo_o.().SelectedObject).oOo0.0_O_oo_.();
				IL_A6:
				num2 = 7;
				if (Operators.CompareString(ribbonItem.LargeImage, "", true) <= 0 || Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "LargeImage", true) != 0)
				{
					goto IL_E6;
				}
				IL_DA:
				num2 = 8;
				ribbonItem.TextImageRelation = TextImageRelationEnum.Automatic;
				goto IL_13A;
				IL_E6:
				num2 = 10;
				if (Operators.CompareString(ribbonItem.LargeImage, "", true) != 0 || Operators.CompareString(ribbonItem.SmallImage, "", true) <= 0 || Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "SmallImage", true) != 0)
				{
					goto IL_13A;
				}
				IL_12F:
				num2 = 11;
				ribbonItem.TextImageRelation = TextImageRelationEnum.ImageBeforeText;
				IL_13A:
				ribbonItem = null;
				IL_13D:
				num2 = 13;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Name", true) != 0)
				{
					goto IL_29F;
				}
				IL_160:
				num2 = 14;
				if (Operators.CompareString(A_1.OldValue.ToString(), A_1.ChangedItem.Value.ToString(), true) == 0)
				{
					goto IL_27C;
				}
				IL_189:
				num2 = 15;
				DataColumn[] a_ = new DataColumn[]
				{
					this.OO_O__o.O..Columns["ParentKey"],
					this.OO_O__o.O..Columns["Pane"],
					this.OO_O__o.O..Columns["Name"]
				};
				IL_1DC:
				num2 = 16;
				string[] a_2 = new string[]
				{
					row["ParentKey"].ToString(),
					row["Pane"].ToString(),
					A_1.ChangedItem.Value.ToString()
				};
				IL_220:
				num2 = 17;
				if (!O__OO0__O.o_o__0._Oo.(this.OO_O__o.O., a_, a_2))
				{
					goto IL_27C;
				}
				IL_234:
				num2 = 18;
				MessageBox.Show("重命名无效，相同名称的项目已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				IL_24A:
				num2 = 19;
				((RibbonBase)((Oo0000O_oO0)this.O_._oOOo_o.().SelectedObject).oOo0.0_O_oo_.()).Name = A_1.OldValue.ToString();
				goto IL_386;
				IL_27C:
				num2 = 21;
				row["Name"] = RuntimeHelpers.GetObjectValue(A_1.ChangedItem.Value);
				goto IL_386;
				IL_29F:
				num2 = 23;
				row["Property"] = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(((Oo0000O_oO0)this.O_._oOOo_o.().SelectedObject).oOo0.0_O_oo_.()), false, '\v', false);
				IL_2D0:
				num2 = 24;
				string text = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(((Oo0000O_oO0)this.O_._oOOo_o.().SelectedObject).oOo0.0_O_oo_.()), true, '\v', false);
				IL_2F8:
				num2 = 25;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_36E;
				}
				IL_30B:
				num2 = 26;
				string a_3 = o0oO0O0_0__.o0.oO_oo_o.();
				IL_315:
				num2 = 27;
				string str = "";
				IL_31F:
				num2 = 28;
				string str2 = "";
				IL_329:
				num2 = 29;
				str = "{";
				IL_333:
				num2 = 30;
				str2 = "}";
				IL_33D:
				num2 = 31;
				a_3 = OooOOoOOo.OoO___._O0.();
				IL_347:
				num2 = 32;
				row["Code"] = str + o__Oo__OOO0_.o__0__.o0o0O_.(text, o0oO0O0_0__.o0.oO_oo_o.(), a_3) + str2;
				goto IL_37D;
				IL_36E:
				num2 = 34;
				row["Code"] = null;
				IL_37D:
				num2 = 35;
				row.EndEdit();
				IL_386:
				goto IL_468;
				IL_38B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_429:
				goto IL_45D;
				IL_42B:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_43B:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_42B;
			}
			IL_45D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_468:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060050EE RID: 20718 RVA: 0x0023D9E0 File Offset: 0x0023BBE0
		private void <<EMPTY_NAME>>(object A_0, SelectedGridItemChangedEventArgs A_1)
		{
			if (A_1.NewSelection == null || A_1.NewSelection.Value == null)
			{
				this.O_._oOOo_o.().Text = "";
				return;
			}
			EventString eventString = (EventString)A_1.NewSelection.Value;
			if (eventString.Count > 0)
			{
				this.O_._oOOo_o.().Text = eventString[0];
				return;
			}
			this.O_._oOOo_o.().Text = "";
		}

		// Token: 0x060050EF RID: 20719 RVA: 0x0023DA50 File Offset: 0x0023BC50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0o00OO_.__.().Position >= 0)
			{
				((DataRowView)this.O0o00OO_.__.().Current).Delete();
			}
		}

		// Token: 0x060050F0 RID: 20720 RVA: 0x0023DA78 File Offset: 0x0023BC78
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0o00OO_.__.().Position > 0)
			{
				DataRow row = this.OO_O__o.O.[this.O0o00OO_.__.().Position - 1].Row;
				DataRow row2 = this.OO_O__o.O.[this.O0o00OO_.__.().Position].Row;
				int num = Conversions.ToInteger(row["Index"]);
				int num2 = Conversions.ToInteger(row2["Index"]);
				row["Index"] = num2;
				row2["Index"] = num;
				row.EndEdit();
			}
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x0023DB18 File Offset: 0x0023BD18
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0o00OO_.__.().Position < this.O0o00OO_.__.().Count - 1)
			{
				DataRow row = this.OO_O__o.O.[this.O0o00OO_.__.().Position + 1].Row;
				DataRow row2 = this.OO_O__o.O.[this.O0o00OO_.__.().Position].Row;
				int num = Conversions.ToInteger(row["Index"]);
				int num2 = Conversions.ToInteger(row2["Index"]);
				row["Index"] = num2;
				row2["Index"] = num;
				row.EndEdit();
			}
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x0023DBC4 File Offset: 0x0023BDC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_O__o.O. = null;
			bool a_ = OO_00oOO.SystemReady;
			OO_00oOO.SystemReady = false;
			ooo00_OoO_O_ ooo00_OoO_O_ = new ooo00_OoO_O_();
			Ribbon ribbon = new Ribbon(this.OO_O__o.O.);
			ooo00_OoO_O_.oo000Oo.o_.(Main.O0.oOO00..oOo_Oo.0Oooo.(), O00O0_oo_.Ooo_Oo.O0ooO.(), Main.O0.oOO00..oOo_Oo.0Oooo.(), ribbon);
			Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow = !Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow;
			Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow = !Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow;
			O00O0_oo_.OO_0.0o. = Ooo_.O._00o.(this.OO_O__o.O., "", "", new string[]
			{
				"Key"
			}, "Ribbon", null, null, null);
			OO_00oOO.SystemReady = a_;
			Main.O0.oOO00..O0O_oO_.o0Oo0_. = false;
			O00O0_oo_.Oo.O_. = true;
			string a_2 = "Load_" + Conversions.ToString(Main.O0.oOO00..oOo_Oo.0Oooo.().Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, new object[0], true, "菜单", false);
			if (Conversions.ToInteger(Interaction.IIf(ribbon.Minimized, 2, 1)) != 2)
			{
				Main.O0.oOO00..O00O.O.();
			}
			this.oO_o__.O_OO0_.();
			for (Form oo.ooOoOO0O0. = this.OO.ooOoOO0O0.; oo.ooOoOO0O0. != null; oo.ooOoOO0O0. = ((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)oo.ooOoOO0O0.).OO.ooOoOO0O0.)
			{
				if (oo.ooOoOO0O0. is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)
				{
					((O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)oo.ooOoOO0O0.).O0_oOO0.Oo_0O0. = true;
					return;
				}
			}
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x0023DD34 File Offset: 0x0023BF34
		internal void <<EMPTY_NAME>>()
		{
			this.OO_oO.0o00_oO0. = true;
			base.Close();
			if (this.OO.ooOoOO0O0. != null)
			{
				if (this.OO.ooOoOO0O0. is O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)
				{
					((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)this.OO.ooOoOO0O0.).oO_o__.O_OO0_.();
				}
				if (this.OO.ooOoOO0O0. is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)
				{
					((O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)this.OO.ooOoOO0O0.).oO_00_0_O.oO0.();
				}
			}
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x0023DD90 File Offset: 0x0023BF90
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO_O__o.O..GetChanges() == null || MessageBox.Show(Main.O0.oOO00., "确定要放弃修改吗", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.No)
			{
				base.DialogResult = DialogResult.Cancel;
			}
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x0023DDC5 File Offset: 0x0023BFC5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooo.oO.();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x0023DDD4 File Offset: 0x0023BFD4
		internal void <<EMPTY_NAME>>()
		{
			this.OO_oO.0o00_oO0. = false;
			DataTable dataTable;
			if (this.OO_O__o.O. == null)
			{
				dataTable = O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000.o.o_0o0o__Oo..oOo0O.OO..DataTable;
			}
			else
			{
				dataTable = this.OO_O__o.O..Table;
			}
			DataTable dataTable2 = dataTable;
			dataTable.BeginLoadData();
			try
			{
				foreach (object obj in this.OO_O__o.O..Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow.RowState == DataRowState.Added)
					{
						dataTable2.LoadDataRow(dataRow.ItemArray, false);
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
			dataTable.EndLoadData();
			foreach (DataRow dataRow2 in this.OO_O__o.O..Select("", "", DataViewRowState.ModifiedCurrent))
			{
				DataRow dataRow3 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(dataRow2["Key"]));
				if (dataRow3 != null)
				{
					dataRow3["Name"] = RuntimeHelpers.GetObjectValue(dataRow2["Name"]);
					dataRow3["Index"] = RuntimeHelpers.GetObjectValue(dataRow2["Index"]);
					dataRow3["Property"] = RuntimeHelpers.GetObjectValue(dataRow2["Property"]);
					dataRow3["Code"] = RuntimeHelpers.GetObjectValue(dataRow2["Code"]);
					dataRow3["ParentKey"] = RuntimeHelpers.GetObjectValue(dataRow2["ParentKey"]);
					dataRow3["Pane"] = RuntimeHelpers.GetObjectValue(dataRow2["Pane"]);
				}
			}
			foreach (DataRow dataRow4 in this.OO_O__o.O..Select("", "", DataViewRowState.Deleted))
			{
				DataRow dataRow5 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(dataRow4["Key", DataRowVersion.Original]));
				if (dataRow5 != null && dataRow5.RowState != DataRowState.Deleted)
				{
					dataRow5.Delete();
				}
			}
			if (this.OO.ooOoOO0O0. != null)
			{
				if (this.OO.ooOoOO0O0. is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)
				{
					((O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)this.OO.ooOoOO0O0.).oOo0O.OO. = null;
				}
				if (this.OO.ooOoOO0O0. is O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)
				{
					((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)this.OO.ooOoOO0O0.).OO_O__o.O. = null;
				}
			}
			this.OO.ooOoOO0O0. = null;
			this.OO_O__o.O. = null;
			dataTable2 = null;
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x0023E050 File Offset: 0x0023C250
		private void <<EMPTY_NAME>>()
		{
			if (this.OO_O__o.O. != null && this.O0o00OO_.__.().Position >= 0)
			{
				DataRow row = this.OO_O__o.O.[this.O0o00OO_.__.().Position].Row;
				this.oO000.o0O0.().Items.Clear();
				try
				{
					foreach (object obj in this.OO_O__o.O..Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow.RowState != DataRowState.Deleted)
						{
							RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(dataRow["Type"]);
							if (ribbonItemTypeEnum == RibbonItemTypeEnum.ApplicationMenu)
							{
								if (this.OOo._0.(dataRow, row, RibbonPaneEnum.Left))
								{
									O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 tag = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0(dataRow, RibbonPaneEnum.Left);
									string text = "开始菜单";
									this.oO000.o0O0.().Items.Add(text).Tag = tag;
								}
								if (this.OOo._0.(dataRow, row, RibbonPaneEnum.Right))
								{
									O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 tag = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0(dataRow, RibbonPaneEnum.Right);
									string text = "开始菜单(右侧项目)";
									this.oO000.o0O0.().Items.Add(text).Tag = tag;
								}
								if (this.OOo._0.(dataRow, row, RibbonPaneEnum.Bottom))
								{
									O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 tag = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0(dataRow, RibbonPaneEnum.Bottom);
									string text = "开始菜单(底部项目)";
									this.oO000.o0O0.().Items.Add(text).Tag = tag;
								}
							}
							else if (this.OOo._0.(dataRow, row, RibbonPaneEnum.Left))
							{
								O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 tag = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0(dataRow, RibbonPaneEnum.Left);
								string text;
								if (ribbonItemTypeEnum == RibbonItemTypeEnum.QAT)
								{
									text = "快速访问栏";
								}
								else if (ribbonItemTypeEnum == RibbonItemTypeEnum.ConfigBar)
								{
									text = "配置栏";
								}
								else if (ribbonItemTypeEnum == RibbonItemTypeEnum.TopToolBar)
								{
									text = "上工具栏";
								}
								else if (ribbonItemTypeEnum == RibbonItemTypeEnum.BottomToolBar)
								{
									text = "下工具栏";
								}
								else
								{
									text = dataRow["Name"].ToString();
								}
								this.oO000.o0O0.().Items.Add(text).Tag = tag;
							}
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
				if (this.oO000.o0O0.().Items.Count > 0)
				{
					this.oO000.o0O0.().Show(this.O0.00_oO.(), new Point(0, this.O0.00_oO.().Height));
				}
			}
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x0023E280 File Offset: 0x0023C480
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO000.o0O0.().Tag = "Move";
			this.o_oo_o0.O0.();
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x0023E298 File Offset: 0x0023C498
		private void <<EMPTY_NAME>>(object A_0, ToolStripItemClickedEventArgs A_1)
		{
			DataRow row = this.OO_O__o.O.[this.O0o00OO_.__.().Position].Row;
			DataColumn[] a_ = new DataColumn[]
			{
				this.OO_O__o.O..Columns["ParentKey"],
				this.OO_O__o.O..Columns["Pane"],
				this.OO_O__o.O..Columns["Name"]
			};
			O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 o000__o_ = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0)A_1.ClickedItem.Tag;
			string[] a_2 = new string[]
			{
				o000__o_.OO_O__o.O.["Key"].ToString(),
				o000__o_.OO_O__o.O.["Pane"].ToString(),
				row["Name"].ToString()
			};
			if (O__OO0__O.o_o__0._Oo.(this.OO_O__o.O., a_, a_2))
			{
				MessageBox.Show("复制失败，目标区已经存在相同名称的项目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (Operators.CompareString(this.oO000.o0O0.().Tag.ToString(), "Move", true) == 0)
			{
				O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0 o000__o_2 = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0)A_1.ClickedItem.Tag;
				row["ParentKey"] = RuntimeHelpers.GetObjectValue(o000__o_2.OO_O__o.O.["Key"]);
				row["Pane"] = o000__o_2.OO_O__o.O.;
				return;
			}
			DataRow dataRow = this.OO_O__o.O..NewRow();
			dataRow["Name"] = O__OO0__O.o_o__0._Oo.(this.OO_O__o.O., this.OO_O__o.O..Columns["Name"], row["Name"].ToString());
			dataRow["Key"] = ShareLibriay.GetRandString(8);
			dataRow["ParentKey"] = RuntimeHelpers.GetObjectValue(((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0)A_1.ClickedItem.Tag).OO_O__o.O.["Key"]);
			dataRow["Type"] = RuntimeHelpers.GetObjectValue(row["Type"]);
			dataRow["Pane"] = ((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000.o000__o_0)A_1.ClickedItem.Tag).OO_O__o.O.;
			dataRow["Code"] = RuntimeHelpers.GetObjectValue(row["Code"]);
			dataRow["Property"] = RuntimeHelpers.GetObjectValue(row["Property"]);
			object objectValue = RuntimeHelpers.GetObjectValue(this.OO_O__o.O..Compute("max(index)", ""));
			if (objectValue != DBNull.Value)
			{
				dataRow["Index"] = Conversions.ToInteger(objectValue) + 1;
			}
			else
			{
				dataRow["Index"] = 1;
			}
			this.OO_O__o.O..Rows.Add(dataRow);
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x0023E568 File Offset: 0x0023C768
		private bool <<EMPTY_NAME>>(DataRow A_0, DataRow A_1, RibbonPaneEnum A_2)
		{
			RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(A_0["Type"]);
			RibbonItemTypeEnum ribbonItemTypeEnum2 = (RibbonItemTypeEnum)Conversions.ToInteger(A_1["Type"]);
			bool result;
			if (A_0 == A_1.GetParentRow("Ribbon") && A_2 == this.OO_O__o.O.)
			{
				result = false;
			}
			else
			{
				while (A_0 != A_0.GetParentRow("Ribbon"))
				{
					A_0 = A_0.GetParentRow("Ribbon");
					if (A_0 == A_1)
					{
						return false;
					}
					if (A_0 == null)
					{
						if (ribbonItemTypeEnum <= RibbonItemTypeEnum.SplitButton)
						{
							switch (ribbonItemTypeEnum)
							{
							case RibbonItemTypeEnum.ApplicationMenu:
								switch (A_2)
								{
								case RibbonPaneEnum.Left:
									switch (ribbonItemTypeEnum2)
									{
									case RibbonItemTypeEnum.WindowList:
									case RibbonItemTypeEnum.Button:
									case RibbonItemTypeEnum.Label:
									case RibbonItemTypeEnum.MenuButton:
									case RibbonItemTypeEnum.Separator:
									case RibbonItemTypeEnum.SplitButton:
									case RibbonItemTypeEnum.ToggleButton:
									case RibbonItemTypeEnum.TableViewList:
									case RibbonItemTypeEnum.GroupTableList:
									case RibbonItemTypeEnum.CrossTableList:
									case RibbonItemTypeEnum.SubtotalModeList:
									case RibbonItemTypeEnum.ExcelReportList:
									case RibbonItemTypeEnum.CodeReportList:
										return true;
									case RibbonItemTypeEnum.Group:
									case RibbonItemTypeEnum.ToggleGroup:
									case RibbonItemTypeEnum.ToolBar:
									case RibbonItemTypeEnum.CheckBox:
									case RibbonItemTypeEnum.ColorPicker:
									case RibbonItemTypeEnum.ComboBox:
									case RibbonItemTypeEnum.TextBox:
									case RibbonItemTypeEnum.FontComboBox:
										goto IL_346;
									default:
										goto IL_346;
									}
									break;
								case RibbonPaneEnum.Right:
									if (ribbonItemTypeEnum2 == RibbonItemTypeEnum.Button || ribbonItemTypeEnum2 == RibbonItemTypeEnum.Label || ribbonItemTypeEnum2 == RibbonItemTypeEnum.Separator)
									{
										return true;
									}
									goto IL_346;
								case RibbonPaneEnum.Bottom:
									if (ribbonItemTypeEnum2 == RibbonItemTypeEnum.Button)
									{
										return true;
									}
									goto IL_346;
								default:
									goto IL_346;
								}
								break;
							case RibbonItemTypeEnum.QAT:
								switch (ribbonItemTypeEnum2)
								{
								case RibbonItemTypeEnum.PaperList:
								case RibbonItemTypeEnum.WindowList:
								case RibbonItemTypeEnum.ToggleGroup:
								case RibbonItemTypeEnum.Button:
								case RibbonItemTypeEnum.CheckBox:
								case RibbonItemTypeEnum.ColorPicker:
								case RibbonItemTypeEnum.ComboBox:
								case RibbonItemTypeEnum.FontComboBox:
								case RibbonItemTypeEnum.MenuButton:
								case RibbonItemTypeEnum.Separator:
								case RibbonItemTypeEnum.SplitButton:
								case RibbonItemTypeEnum.ToggleButton:
								case RibbonItemTypeEnum.TableViewList:
								case RibbonItemTypeEnum.GroupTableList:
								case RibbonItemTypeEnum.CrossTableList:
								case RibbonItemTypeEnum.SubtotalModeList:
								case RibbonItemTypeEnum.ExcelReportList:
								case RibbonItemTypeEnum.CodeReportList:
									return true;
								case RibbonItemTypeEnum.Tab:
								case RibbonItemTypeEnum.Group:
								case RibbonItemTypeEnum.ToolBar:
								case RibbonItemTypeEnum.TextBox:
								case RibbonItemTypeEnum.Label:
									goto IL_346;
								default:
									goto IL_346;
								}
								break;
							case RibbonItemTypeEnum.ConfigBar:
							case RibbonItemTypeEnum.Group:
							case RibbonItemTypeEnum.ToolBar:
								break;
							case RibbonItemTypeEnum.PaperList:
							case RibbonItemTypeEnum.WindowList:
								goto IL_346;
							case RibbonItemTypeEnum.Tab:
								if (ribbonItemTypeEnum2 == RibbonItemTypeEnum.Group)
								{
									return true;
								}
								goto IL_346;
							case RibbonItemTypeEnum.ToggleGroup:
								if (ribbonItemTypeEnum2 == RibbonItemTypeEnum.ToggleButton)
								{
									return true;
								}
								goto IL_346;
							default:
								if (ribbonItemTypeEnum != RibbonItemTypeEnum.MenuButton && ribbonItemTypeEnum != RibbonItemTypeEnum.SplitButton)
								{
									goto IL_346;
								}
								goto IL_21F;
							}
						}
						else if (ribbonItemTypeEnum <= RibbonItemTypeEnum.BottomToolBar)
						{
							if (ribbonItemTypeEnum == RibbonItemTypeEnum.Gallery)
							{
								goto IL_21F;
							}
							if (ribbonItemTypeEnum - RibbonItemTypeEnum.TopToolBar > 1)
							{
								goto IL_346;
							}
						}
						else
						{
							if (ribbonItemTypeEnum != RibbonItemTypeEnum.ContextMenu && ribbonItemTypeEnum != RibbonItemTypeEnum.ContextCommandMenu)
							{
								goto IL_346;
							}
							if (ribbonItemTypeEnum2 - RibbonItemTypeEnum.ContextCommand <= 1)
							{
								return true;
							}
							goto IL_346;
						}
						switch (ribbonItemTypeEnum2)
						{
						case RibbonItemTypeEnum.PaperList:
						case RibbonItemTypeEnum.WindowList:
						case RibbonItemTypeEnum.ToggleGroup:
						case RibbonItemTypeEnum.Button:
						case RibbonItemTypeEnum.CheckBox:
						case RibbonItemTypeEnum.ColorPicker:
						case RibbonItemTypeEnum.ComboBox:
						case RibbonItemTypeEnum.TextBox:
						case RibbonItemTypeEnum.FontComboBox:
						case RibbonItemTypeEnum.Label:
						case RibbonItemTypeEnum.MenuButton:
						case RibbonItemTypeEnum.Separator:
						case RibbonItemTypeEnum.SplitButton:
						case RibbonItemTypeEnum.ToggleButton:
						case RibbonItemTypeEnum.TableViewList:
						case RibbonItemTypeEnum.GroupTableList:
						case RibbonItemTypeEnum.CrossTableList:
						case RibbonItemTypeEnum.SubtotalModeList:
						case RibbonItemTypeEnum.ExcelReportList:
						case RibbonItemTypeEnum.CodeReportList:
						case RibbonItemTypeEnum.DatePicker:
						case RibbonItemTypeEnum.NumericBox:
						case RibbonItemTypeEnum.ProgressBar:
						case RibbonItemTypeEnum.TimePicker:
						case RibbonItemTypeEnum.TrackBar:
							return true;
						case RibbonItemTypeEnum.Tab:
						case RibbonItemTypeEnum.Group:
						case RibbonItemTypeEnum.WordReportList:
						case RibbonItemTypeEnum.GalleryItem:
							goto IL_346;
						case RibbonItemTypeEnum.ToolBar:
						case RibbonItemTypeEnum.Gallery:
							return ribbonItemTypeEnum == RibbonItemTypeEnum.Group;
						default:
							goto IL_346;
						}
						IL_21F:
						switch (ribbonItemTypeEnum2)
						{
						case RibbonItemTypeEnum.PaperList:
						case RibbonItemTypeEnum.WindowList:
						case RibbonItemTypeEnum.ToggleGroup:
						case RibbonItemTypeEnum.Button:
						case RibbonItemTypeEnum.ColorPicker:
						case RibbonItemTypeEnum.ComboBox:
						case RibbonItemTypeEnum.Label:
						case RibbonItemTypeEnum.MenuButton:
						case RibbonItemTypeEnum.Separator:
						case RibbonItemTypeEnum.SplitButton:
						case RibbonItemTypeEnum.ToggleButton:
						case RibbonItemTypeEnum.TableViewList:
						case RibbonItemTypeEnum.GroupTableList:
						case RibbonItemTypeEnum.CrossTableList:
						case RibbonItemTypeEnum.SubtotalModeList:
						case RibbonItemTypeEnum.ExcelReportList:
						case RibbonItemTypeEnum.CodeReportList:
						case RibbonItemTypeEnum.Gallery:
							return true;
						case RibbonItemTypeEnum.GalleryItem:
							return ribbonItemTypeEnum == RibbonItemTypeEnum.Gallery;
						}
						IL_346:
						return false;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x0023E8BE File Offset: 0x0023CABE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO000.o0O0.().Tag = "Copy";
			this.o_oo_o0.O0.();
		}

		// Token: 0x060050FC RID: 20732 RVA: 0x0023E8D8 File Offset: 0x0023CAD8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Form oo.ooOoOO0O0. = this.OO.ooOoOO0O0.;
			this.Ooo.o0_OOo_.().PerformClick();
			if (oo.ooOoOO0O0. != null)
			{
				if (oo.ooOoOO0O0. is O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)
				{
					((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)oo.ooOoOO0O0.).O0.o_O_0oo_o0_.().PerformClick();
				}
				if (oo.ooOoOO0O0. is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)
				{
					((O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)oo.ooOoOO0O0.).oOo_O._.().PerformClick();
				}
			}
		}

		// Token: 0x04002135 RID: 8501
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002136 RID: 8502
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04002137 RID: 8503
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04002138 RID: 8504
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04002139 RID: 8505
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400213A RID: 8506
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400213B RID: 8507
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400213C RID: 8508
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400213D RID: 8509
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400213E RID: 8510
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400213F RID: 8511
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002140 RID: 8512
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002141 RID: 8513
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002142 RID: 8514
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002143 RID: 8515
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002144 RID: 8516
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002145 RID: 8517
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002146 RID: 8518
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002147 RID: 8519
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002148 RID: 8520
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002149 RID: 8521
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x0400214A RID: 8522
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400214B RID: 8523
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x0400214C RID: 8524
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400214D RID: 8525
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x0400214E RID: 8526
		private DataView <<EMPTY_NAME>>;

		// Token: 0x0400214F RID: 8527
		private RibbonItemTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04002150 RID: 8528
		private RibbonPaneEnum <<EMPTY_NAME>>;

		// Token: 0x04002151 RID: 8529
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04002152 RID: 8530
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04002153 RID: 8531
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04002154 RID: 8532
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04002155 RID: 8533
		internal bool <<EMPTY_NAME>>;

		// Token: 0x020004CB RID: 1227
		private class o000__o_0
		{
			// Token: 0x060050FD RID: 20733 RVA: 0x0023E92A File Offset: 0x0023CB2A
			internal o000__o_0(DataRow A_0, RibbonPaneEnum A_1)
			{
				this.OO_O__o.O. = A_0;
				this.OO_O__o.O. = A_1;
			}

			// Token: 0x04002156 RID: 8534
			internal readonly DataRow <<EMPTY_NAME>>;

			// Token: 0x04002157 RID: 8535
			internal readonly RibbonPaneEnum <<EMPTY_NAME>>;
		}
	}
}
