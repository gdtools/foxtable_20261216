using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004B9 RID: 1209
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x06004E27 RID: 20007 RVA: 0x00204AB0 File Offset: 0x00202CB0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.o_0o0o__Oo. != null)
				{
					this.o.o_0o0o__Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004E28 RID: 20008 RVA: 0x00204AF0 File Offset: 0x00202CF0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.o_0o0o__Oo. = new Container();
			TreeNode treeNode = new TreeNode("功能区");
			TreeNode treeNode2 = new TreeNode("程序菜单");
			TreeNode treeNode3 = new TreeNode("快速访问栏");
			TreeNode treeNode4 = new TreeNode("配置栏");
			TreeNode treeNode5 = new TreeNode("上工具栏");
			TreeNode treeNode6 = new TreeNode("下工具栏");
			TreeNode treeNode7 = new TreeNode("功能区组");
			TreeNode treeNode8 = new TreeNode("主菜单", new TreeNode[]
			{
				treeNode,
				treeNode2,
				treeNode3,
				treeNode4,
				treeNode5,
				treeNode6,
				treeNode7
			});
			TreeNode treeNode9 = new TreeNode("快捷菜单");
			this.O0o0O.__.(new C1Button());
			this.oO_o.OO0OOO.(new C1Button());
			this.o_00.O0O_0OoO.(new SplitContainer());
			this.o0O0o.oo0O0Oo_.(new TreeView());
			this.O0.OO0_oO.(new C1DockingTab());
			this.o_00.O0O_0OoO.(new C1DockingTabPage());
			this.O0.OO0_oO.(new PropertyGrid());
			this.O0.OO0_oO.(new C1DockingTabPage());
			this.O0.OO0_oO.(new SplitContainer());
			this.o_00.O0O_0OoO.(new PropertyGrid());
			this.o0O0o.oo0O0Oo_.(new RichTextBox());
			this.ooO_o.o0O0.(new C1Button());
			this.OOoo__0.0O0.(new C1Button());
			this.O0.OO0_oO.(new ContextMenuStrip(this.o.o_0o0o__Oo.));
			this.oOooo_0.0o.(new ToolStripMenuItem());
			this.o0O0o.oo0O0Oo_.(new ToolStripMenuItem());
			this.OoOoo_00_Oo.O.(new C1Button());
			this.OOO._OoOoOo.(new C1Button());
			this.O_O0oOO0_OO.0.().Panel1.SuspendLayout();
			this.O_O0oOO0_OO.0.().Panel2.SuspendLayout();
			this.O_O0oOO0_OO.0.().SuspendLayout();
			((ISupportInitialize)this.oOo_O._.()).BeginInit();
			this.oOo_O._.().SuspendLayout();
			this.oo0O.0.().SuspendLayout();
			this.oOo_O._.().SuspendLayout();
			this.O.0Oo_.().Panel1.SuspendLayout();
			this.O.0Oo_.().Panel2.SuspendLayout();
			this.O.0Oo_.().SuspendLayout();
			this.oOo_O._.().SuspendLayout();
			base.SuspendLayout();
			this.Oo_____O_.0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Oo_____O_.0.().Location = new Point(616, 359);
			this.Oo_____O_.0.().Name = "cmdCancel";
			this.Oo_____O_.0.().Size = new Size(75, 23);
			this.Oo_____O_.0.().TabIndex = 7;
			this.Oo_____O_.0.().Text = "关闭";
			this.Oo_____O_.0.().UseVisualStyleBackColor = true;
			this.oo0O.0.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oo0O.0.().Location = new Point(12, 401);
			this.oo0O.0.().Name = "btnTemplate";
			this.oo0O.0.().Size = new Size(75, 23);
			this.oo0O.0.().TabIndex = 10;
			this.oo0O.0.().Text = "模板";
			this.oo0O.0.().UseVisualStyleBackColor = true;
			this.O_O0oOO0_OO.0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O_O0oOO0_OO.0.().Location = new Point(12, 12);
			this.O_O0oOO0_OO.0.().Name = "SplitContainer1";
			this.O_O0oOO0_OO.0.().Panel1.Controls.Add(this.O_O0oOO0_OO.0.());
			this.O_O0oOO0_OO.0.().Panel2.Controls.Add(this.oOo_O._.());
			this.O_O0oOO0_OO.0.().Size = new Size(579, 380);
			this.O_O0oOO0_OO.0.().SplitterDistance = 193;
			this.O_O0oOO0_OO.0.().TabIndex = 13;
			this.O_O0oOO0_OO.0.().Dock = DockStyle.Fill;
			this.O_O0oOO0_OO.0.().HideSelection = false;
			this.O_O0oOO0_OO.0.().Location = new Point(0, 0);
			this.O_O0oOO0_OO.0.().Name = "TreeView1";
			treeNode.Name = "节点0";
			treeNode.Tag = "Tab";
			treeNode.Text = "功能区";
			treeNode2.Name = "节点4";
			treeNode2.Tag = "ApplicationMenu";
			treeNode2.Text = "程序菜单";
			treeNode3.Name = "节点2";
			treeNode3.Tag = "QAT";
			treeNode3.Text = "快速访问栏";
			treeNode4.Name = "节点3";
			treeNode4.Tag = "ConfigToolBar";
			treeNode4.Text = "配置栏";
			treeNode5.Name = "TopToolBar";
			treeNode5.Tag = "TopToolBar";
			treeNode5.Text = "上工具栏";
			treeNode6.Name = "BottomToolBar";
			treeNode6.Tag = "BottomToolBar";
			treeNode6.Text = "下工具栏";
			treeNode7.Name = "TabGroups";
			treeNode7.Tag = "TabGroups";
			treeNode7.Text = "功能区组";
			treeNode8.Name = "节点0";
			treeNode8.Tag = "Ribbon";
			treeNode8.Text = "主菜单";
			treeNode9.Name = "节点1";
			treeNode9.Tag = "ContextMenu";
			treeNode9.Text = "快捷菜单";
			this.O_O0oOO0_OO.0.().Nodes.AddRange(new TreeNode[]
			{
				treeNode8,
				treeNode9
			});
			this.O_O0oOO0_OO.0.().Size = new Size(193, 380);
			this.O_O0oOO0_OO.0.().TabIndex = 0;
			this.oOo_O._.().BorderStyle = BorderStyle.None;
			this.oOo_O._.().Controls.Add(this.oo0O.0.());
			this.oOo_O._.().Controls.Add(this.oOo_O._.());
			this.oOo_O._.().Dock = DockStyle.Fill;
			this.oOo_O._.().Location = new Point(0, 0);
			this.oOo_O._.().Name = "C1DockingTab1";
			this.oOo_O._.().Size = new Size(382, 380);
			this.oOo_O._.().TabIndex = 0;
			this.oOo_O._.().TabsSpacing = 0;
			this.oOo_O._.().TabStyle = TabStyleEnum.WindowsXP;
			this.oOo_O._.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oOo_O._.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oo0O.0.().Controls.Add(this.O_O0oOO0_OO.0.());
			this.oo0O.0.().Location = new Point(0, 25);
			this.oo0O.0.().Name = "C1DockingTabPage1";
			this.oo0O.0.().Size = new Size(382, 355);
			this.oo0O.0.().TabIndex = 0;
			this.oo0O.0.().Text = "属性";
			this.O_O0oOO0_OO.0.().Dock = DockStyle.Fill;
			this.O_O0oOO0_OO.0.().Location = new Point(0, 0);
			this.O_O0oOO0_OO.0.().Name = "PropertyGrid1";
			this.O_O0oOO0_OO.0.().Size = new Size(382, 355);
			this.O_O0oOO0_OO.0.().TabIndex = 3;
			this.O_O0oOO0_OO.0.().ToolbarVisible = false;
			this.oOo_O._.().Controls.Add(this.O.0Oo_.());
			this.oOo_O._.().Location = new Point(0, 25);
			this.oOo_O._.().Name = "C1DockingTabPage2";
			this.oOo_O._.().Size = new Size(382, 355);
			this.oOo_O._.().TabIndex = 1;
			this.oOo_O._.().Text = "事件";
			this.O.0Oo_.().Dock = DockStyle.Fill;
			this.O.0Oo_.().Location = new Point(0, 0);
			this.O.0Oo_.().Name = "SplitContainer2";
			this.O.0Oo_.().Orientation = Orientation.Horizontal;
			this.O.0Oo_.().Panel1.Controls.Add(this.O.0Oo_.());
			this.O.0Oo_.().Panel1.RightToLeft = RightToLeft.No;
			this.O.0Oo_.().Panel2.Controls.Add(this.O_O0oOO0_OO.0.());
			this.O.0Oo_.().Panel2.RightToLeft = RightToLeft.No;
			this.O.0Oo_.().Size = new Size(382, 355);
			this.O.0Oo_.().SplitterDistance = 227;
			this.O.0Oo_.().TabIndex = 0;
			this.O.0Oo_.().Dock = DockStyle.Fill;
			this.O.0Oo_.().Location = new Point(0, 0);
			this.O.0Oo_.().Name = "PropertyGrid2";
			this.O.0Oo_.().Size = new Size(382, 227);
			this.O.0Oo_.().TabIndex = 1;
			this.O.0Oo_.().ToolbarVisible = false;
			this.O_O0oOO0_OO.0.().BorderStyle = BorderStyle.FixedSingle;
			this.O_O0oOO0_OO.0.().Dock = DockStyle.Fill;
			this.O_O0oOO0_OO.0.().Location = new Point(0, 0);
			this.O_O0oOO0_OO.0.().Name = "txtCode";
			this.O_O0oOO0_OO.0.().ReadOnly = true;
			this.O_O0oOO0_OO.0.().Size = new Size(382, 124);
			this.O_O0oOO0_OO.0.().TabIndex = 0;
			this.O_O0oOO0_OO.0.().Text = "";
			this.O_O0oOO0_OO.0.().WordWrap = false;
			this.oOo_O._.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oOo_O._.().Location = new Point(435, 401);
			this.oOo_O._.().Name = "btnOK";
			this.oOo_O._.().Size = new Size(75, 23);
			this.oOo_O._.().TabIndex = 14;
			this.oOo_O._.().Text = "确定";
			this.oOo_O._.().UseVisualStyleBackColor = true;
			this.o._O_Oo0o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o._O_Oo0o_.().Location = new Point(516, 401);
			this.o._O_Oo0o_.().Name = "btnClose";
			this.o._O_Oo0o_.().Size = new Size(75, 23);
			this.o._O_Oo0o_.().TabIndex = 15;
			this.o._O_Oo0o_.().Text = "取消";
			this.o._O_Oo0o_.().UseVisualStyleBackColor = true;
			this.oOo_O._.().Items.AddRange(new ToolStripItem[]
			{
				this.O.0Oo_.(),
				this.O_O0oOO0_OO.0.()
			});
			this.oOo_O._.().Name = "ContextMenuStrip1";
			this.oOo_O._.().Size = new Size(146, 48);
			this.O.0Oo_.().Name = "ToolStripMenuItemSave";
			this.O.0Oo_.().Size = new Size(145, 22);
			this.O.0Oo_.().Text = "保存为模板...";
			this.O_O0oOO0_OO.0.().Name = "ToolStripMenuItemOpen";
			this.O_O0oOO0_OO.0.().Size = new Size(145, 22);
			this.O_O0oOO0_OO.0.().Text = "从模板生成...";
			this.O_Ooo_.Oo__oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O_Ooo_.Oo__oo.().Location = new Point(94, 401);
			this.O_Ooo_.Oo__oo.().Name = "Button1";
			this.O_Ooo_.Oo__oo.().Size = new Size(75, 23);
			this.O_Ooo_.Oo__oo.().TabIndex = 16;
			this.O_Ooo_.Oo__oo.().Text = "输出代码";
			this.O_Ooo_.Oo__oo.().UseVisualStyleBackColor = true;
			this.o_0O.O__.().Location = new Point(176, 401);
			this.o_0O.O__.().Name = "btnPreview";
			this.o_0O.O__.().Size = new Size(75, 23);
			this.o_0O.O__.().TabIndex = 17;
			this.o_0O.O__.().Text = "预览";
			this.o_0O.O__.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(605, 436);
			base.Controls.Add(this.o_0O.O__.());
			base.Controls.Add(this.O_O0oOO0_OO.0.());
			base.Controls.Add(this.o._O_Oo0o_.());
			base.Controls.Add(this.O_Ooo_.Oo__oo.());
			base.Controls.Add(this.oOo_O._.());
			base.Controls.Add(this.Oo_____O_.0.());
			base.Controls.Add(this.oo0O.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0.o...";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "RibbonMenu 设计器";
			this.O_O0oOO0_OO.0.().Panel1.ResumeLayout(false);
			this.O_O0oOO0_OO.0.().Panel2.ResumeLayout(false);
			this.O_O0oOO0_OO.0.().ResumeLayout(false);
			((ISupportInitialize)this.oOo_O._.()).EndInit();
			this.oOo_O._.().ResumeLayout(false);
			this.oo0O.0.().ResumeLayout(false);
			this.oOo_O._.().ResumeLayout(false);
			this.O.0Oo_.().Panel1.ResumeLayout(false);
			this.O.0Oo_.().Panel2.ResumeLayout(false);
			this.O.0Oo_.().ResumeLayout(false);
			this.oOo_O._.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06004E29 RID: 20009 RVA: 0x002057D8 File Offset: 0x002039D8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06004E2A RID: 20010 RVA: 0x002057E0 File Offset: 0x002039E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06004E2B RID: 20011 RVA: 0x002057E9 File Offset: 0x002039E9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06004E2C RID: 20012 RVA: 0x002057F1 File Offset: 0x002039F1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O.0ooO_O0o0. = A_0;
		}

		// Token: 0x06004E2D RID: 20013 RVA: 0x002057FA File Offset: 0x002039FA
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06004E2E RID: 20014 RVA: 0x00205802 File Offset: 0x00203A02
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06004E2F RID: 20015 RVA: 0x0020580B File Offset: 0x00203A0B
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06004E30 RID: 20016 RVA: 0x00205813 File Offset: 0x00203A13
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06004E31 RID: 20017 RVA: 0x0020581C File Offset: 0x00203A1C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o0_oo0._.;
		}

		// Token: 0x06004E32 RID: 20018 RVA: 0x00205824 File Offset: 0x00203A24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_o0_oo0._. = A_0;
		}

		// Token: 0x06004E33 RID: 20019 RVA: 0x0020582D File Offset: 0x00203A2D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO.O_O0_O_.;
		}

		// Token: 0x06004E34 RID: 20020 RVA: 0x00205835 File Offset: 0x00203A35
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOO.O_O0_O_. = A_0;
		}

		// Token: 0x06004E35 RID: 20021 RVA: 0x0020583E File Offset: 0x00203A3E
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06004E36 RID: 20022 RVA: 0x00205846 File Offset: 0x00203A46
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06004E37 RID: 20023 RVA: 0x0020584F File Offset: 0x00203A4F
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06004E38 RID: 20024 RVA: 0x00205857 File Offset: 0x00203A57
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06004E39 RID: 20025 RVA: 0x00205860 File Offset: 0x00203A60
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06004E3A RID: 20026 RVA: 0x00205868 File Offset: 0x00203A68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06004E3B RID: 20027 RVA: 0x00205871 File Offset: 0x00203A71
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06004E3C RID: 20028 RVA: 0x00205879 File Offset: 0x00203A79
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.0ooO_O0o0. = A_0;
		}

		// Token: 0x06004E3D RID: 20029 RVA: 0x00205882 File Offset: 0x00203A82
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.O0.0__O_O0.;
		}

		// Token: 0x06004E3E RID: 20030 RVA: 0x0020588A File Offset: 0x00203A8A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.O0.0__O_O0. = A_0;
		}

		// Token: 0x06004E3F RID: 20031 RVA: 0x00205893 File Offset: 0x00203A93
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06004E40 RID: 20032 RVA: 0x0020589B File Offset: 0x00203A9B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			this.O.0ooO_O0o0. = A_0;
		}

		// Token: 0x06004E41 RID: 20033 RVA: 0x002058A4 File Offset: 0x00203AA4
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06004E42 RID: 20034 RVA: 0x002058AC File Offset: 0x00203AAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06004E43 RID: 20035 RVA: 0x002058B8 File Offset: 0x00203AB8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x002058CC File Offset: 0x00203ACC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x002058E0 File Offset: 0x00203AE0
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0.0__O_O0.;
		}

		// Token: 0x06004E46 RID: 20038 RVA: 0x002058F4 File Offset: 0x00203AF4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			this.O0.0__O_O0. = A_0;
		}

		// Token: 0x06004E47 RID: 20039 RVA: 0x00205908 File Offset: 0x00203B08
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06004E48 RID: 20040 RVA: 0x00205910 File Offset: 0x00203B10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06004E49 RID: 20041 RVA: 0x00205919 File Offset: 0x00203B19
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O0o__0O.O0_o.;
		}

		// Token: 0x06004E4A RID: 20042 RVA: 0x00205921 File Offset: 0x00203B21
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_O0o__0O.O0_o. = A_0;
		}

		// Token: 0x06004E4B RID: 20043 RVA: 0x0020592A File Offset: 0x00203B2A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_o0.0o.;
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x00205932 File Offset: 0x00203B32
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo_o0.0o. = A_0;
		}

		// Token: 0x06004E4D RID: 20045 RVA: 0x0020593C File Offset: 0x00203B3C
		internal O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000()
		{
			this.oOo0O.OO. = false;
			this.Oo_0O.OO_.();
			O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000.o.o_0o0o__Oo. = this;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oOo_O._.()
			});
		}

		// Token: 0x06004E4E RID: 20046 RVA: 0x00205995 File Offset: 0x00203B95
		internal void <<EMPTY_NAME>>(Ribbon A_0)
		{
			this.oOo0O.OO. = A_0;
			this.O_O0oOO0_OO.0.().Nodes[0].Expand();
			this.O_O0oOO0_OO.0.().SelectedNode = this.O_O0oOO0_OO.0.().Nodes[0];
		}

		// Token: 0x04002066 RID: 8294
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002067 RID: 8295
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002068 RID: 8296
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002069 RID: 8297
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400206A RID: 8298
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400206B RID: 8299
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400206C RID: 8300
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400206D RID: 8301
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x0400206E RID: 8302
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400206F RID: 8303
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04002070 RID: 8304
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04002071 RID: 8305
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04002072 RID: 8306
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04002073 RID: 8307
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002074 RID: 8308
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04002075 RID: 8309
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04002076 RID: 8310
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x04002077 RID: 8311
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002078 RID: 8312
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002079 RID: 8313
		internal Ribbon <<EMPTY_NAME>>;

		// Token: 0x0400207A RID: 8314
		internal static O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;

		// Token: 0x0400207B RID: 8315
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400207C RID: 8316
		internal Form <<EMPTY_NAME>>;

		// Token: 0x0400207D RID: 8317
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400207E RID: 8318
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400207F RID: 8319
		internal bool <<EMPTY_NAME>>;
	}
}
