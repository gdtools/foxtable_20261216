using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004B8 RID: 1208
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 : Form
	{
		// Token: 0x06004DF7 RID: 19959 RVA: 0x002037C8 File Offset: 0x002019C8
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

		// Token: 0x06004DF8 RID: 19960 RVA: 0x00203808 File Offset: 0x00201A08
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

		// Token: 0x06004DF9 RID: 19961 RVA: 0x002044B1 File Offset: 0x002026B1
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x002044B9 File Offset: 0x002026B9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x002044C2 File Offset: 0x002026C2
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x002044CA File Offset: 0x002026CA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x002044D3 File Offset: 0x002026D3
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x002044DB File Offset: 0x002026DB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x002044E4 File Offset: 0x002026E4
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x002044EC File Offset: 0x002026EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x002044F5 File Offset: 0x002026F5
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x002044FD File Offset: 0x002026FD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x00204506 File Offset: 0x00202706
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oOO_0000.0.;
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x0020450E File Offset: 0x0020270E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oOO_0000.0. = A_0;
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x00204517 File Offset: 0x00202717
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x0020451F File Offset: 0x0020271F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.OO_oO.0o00_oO0. = A_0;
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x00204528 File Offset: 0x00202728
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x00204530 File Offset: 0x00202730
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			this.OO_oO.0o00_oO0. = A_0;
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x00204539 File Offset: 0x00202739
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x06004E0A RID: 19978 RVA: 0x00204541 File Offset: 0x00202741
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x06004E0B RID: 19979 RVA: 0x0020454A File Offset: 0x0020274A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.oO0.;
		}

		// Token: 0x06004E0C RID: 19980 RVA: 0x00204552 File Offset: 0x00202752
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.oO0. = A_0;
		}

		// Token: 0x06004E0D RID: 19981 RVA: 0x0020455B File Offset: 0x0020275B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__o.Oo00oo0o.;
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x00204563 File Offset: 0x00202763
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o__o.Oo00oo0o. = A_0;
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x0020456C File Offset: 0x0020276C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__OO00.Ooo_O_.;
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x00204574 File Offset: 0x00202774
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O__OO00.Ooo_O_. = A_0;
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x0020457D File Offset: 0x0020277D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_o__.O_OO0_.;
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x00204585 File Offset: 0x00202785
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO_o__.O_OO0_. = A_0;
		}

		// Token: 0x06004E13 RID: 19987 RVA: 0x0020458E File Offset: 0x0020278E
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x06004E14 RID: 19988 RVA: 0x00204596 File Offset: 0x00202796
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x0020459F File Offset: 0x0020279F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._o0O.;
		}

		// Token: 0x06004E16 RID: 19990 RVA: 0x002045A7 File Offset: 0x002027A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o._o0O. = A_0;
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x002045B0 File Offset: 0x002027B0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oO0.__OooO.;
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x002045B8 File Offset: 0x002027B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0oO0.__OooO. = A_0;
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x002045C1 File Offset: 0x002027C1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_Oo0Oo.O.;
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x002045C9 File Offset: 0x002027C9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0_Oo0Oo.O. = A_0;
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x002045D2 File Offset: 0x002027D2
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OO_oO.0o00_oO0.;
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x002045DA File Offset: 0x002027DA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.OO_oO.0o00_oO0. = A_0;
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x002045E3 File Offset: 0x002027E3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_00ooO.o_.;
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x002045EB File Offset: 0x002027EB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo_00ooO.o_. = A_0;
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x002045F4 File Offset: 0x002027F4
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o_00O.O.;
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x002045FC File Offset: 0x002027FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o_00O.O. = A_0;
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x00204605 File Offset: 0x00202805
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOO0_O0O0.o_o.;
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x00204610 File Offset: 0x00202810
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

		// Token: 0x06004E23 RID: 20003 RVA: 0x00204653 File Offset: 0x00202853
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.O.0OOOo.;
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x0020465B File Offset: 0x0020285B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			this.O.0OOOo. = A_0;
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x00204664 File Offset: 0x00202864
		public O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(DataRow A_0, RibbonPaneEnum A_1, Form A_2)
		{
			this.o_00O.O. = new DataSet();
			this.OO_O__o.O. = RibbonPaneEnum.Left;
			int num2;
			int num4;
			object obj;
			try
			{
				IL_18:
				int num = 1;
				this.o0O__0_.O.();
				IL_20:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_37:
				num = 3;
				Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
				{
					this.O0o00OO_.__.()
				});
				IL_57:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_5E:
				num = 5;
				this.OO.ooOoOO0O0. = A_2;
				IL_67:
				num = 6;
				this.OO_O__o.O. = A_0;
				IL_70:
				num = 7;
				this.OO_O__o.O. = A_1;
				IL_79:
				num = 8;
				if (A_0 != null)
				{
					goto IL_14D;
				}
				IL_81:
				num = 9;
				this.OO_O__o.O. = O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000.o.o_0o0o__Oo..oOo0O.OO..DataTable.DefaultView.ToTable();
				IL_A3:
				num = 10;
				if (A_1 != RibbonPaneEnum.Left)
				{
					goto IL_D6;
				}
				IL_A9:
				num = 11;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(5), "Index", DataViewRowState.CurrentRows);
				goto IL_141;
				IL_D6:
				num = 13;
				if (A_1 != RibbonPaneEnum.Right)
				{
					goto IL_10E;
				}
				IL_DD:
				num = 14;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(128), "Index", DataViewRowState.CurrentRows);
				goto IL_141;
				IL_10E:
				num = 16;
				if (A_1 != RibbonPaneEnum.Bottom)
				{
					goto IL_141;
				}
				IL_115:
				num = 17;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[Type] = " + Conversions.ToString(37), "Index", DataViewRowState.CurrentRows);
				IL_141:
				num = 18;
				this.OO_O__o.O. = RibbonItemTypeEnum.Ribbon;
				goto IL_1C4;
				IL_14D:
				num = 20;
				this.OO_O__o.O. = A_0.Table.DefaultView.ToTable();
				IL_166:
				num = 21;
				this.OO_O__o.O. = new DataView(this.OO_O__o.O., "[ParentKey] = '" + this.OO_O__o.O.["Key"].ToString() + "' And [Pane] = " + Conversions.ToString((int)A_1), "Index", DataViewRowState.CurrentRows);
				IL_1AB:
				num = 22;
				this.OO_O__o.O. = (RibbonItemTypeEnum)Conversions.ToInteger(A_0["Type"]);
				IL_1C4:
				num = 23;
				Thread thread = new Thread(new ThreadStart(OooOOo.o0Oo0_0_O.o0O.));
				IL_1D9:
				num = 24;
				thread.Start();
				IL_1E2:
				num = 25;
				this.OO_O__o.O..PrimaryKey = new DataColumn[]
				{
					this.OO_O__o.O..Columns["Key"]
				};
				IL_20E:
				num = 26;
				this.o_00O.O..Tables.Add(this.OO_O__o.O.);
				IL_227:
				num = 27;
				this.o_00O.O..Relations.Add("Ribbon", this.OO_O__o.O..Columns["Key"], this.OO_O__o.O..Columns["ParentKey"]);
				IL_26A:
				num = 28;
				this.O_._oOOo_o.().DataSource = this.OO_O__o.O.;
				IL_27E:
				num = 29;
				this.O_._oOOo_o.().DisplayMember = "Name";
				IL_291:
				num = 30;
				this.oO0O0._0_.((CurrencyManager)this.BindingContext[this.OO_O__o.O.]);
				IL_2B0:
				num = 31;
				this.OO_O__o.O..AcceptChanges();
				IL_2BE:
				num = 32;
				if (this.OO_O__o.O. != null)
				{
					goto IL_2E7;
				}
				IL_2C9:
				num = 33;
				this.O0.00_oO.().Visible = false;
				IL_2D8:
				num = 34;
				this.o0_O0._.().Visible = false;
				IL_2E7:
				goto IL_3C5;
				IL_2EC:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_386:
				goto IL_3BA;
				IL_388:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_398:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_388;
			}
			IL_3BA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3C5:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x00204A5C File Offset: 0x00202C5C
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

		// Token: 0x04002045 RID: 8261
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002046 RID: 8262
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04002047 RID: 8263
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04002048 RID: 8264
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04002049 RID: 8265
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400204A RID: 8266
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400204B RID: 8267
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400204C RID: 8268
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400204D RID: 8269
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400204E RID: 8270
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400204F RID: 8271
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002050 RID: 8272
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002051 RID: 8273
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002052 RID: 8274
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002053 RID: 8275
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002054 RID: 8276
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002055 RID: 8277
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002056 RID: 8278
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002057 RID: 8279
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002058 RID: 8280
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002059 RID: 8281
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x0400205A RID: 8282
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400205B RID: 8283
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x0400205C RID: 8284
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400205D RID: 8285
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x0400205E RID: 8286
		private DataView <<EMPTY_NAME>>;

		// Token: 0x0400205F RID: 8287
		private RibbonItemTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04002060 RID: 8288
		private RibbonPaneEnum <<EMPTY_NAME>>;

		// Token: 0x04002061 RID: 8289
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04002062 RID: 8290
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04002063 RID: 8291
		internal Form <<EMPTY_NAME>>;

		// Token: 0x04002064 RID: 8292
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04002065 RID: 8293
		internal bool <<EMPTY_NAME>>;
	}
}
