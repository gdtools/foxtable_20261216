using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.My;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004CC RID: 1228
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x060050FE RID: 20734 RVA: 0x0023E940 File Offset: 0x0023CB40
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

		// Token: 0x060050FF RID: 20735 RVA: 0x0023E980 File Offset: 0x0023CB80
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

		// Token: 0x06005100 RID: 20736 RVA: 0x0023F668 File Offset: 0x0023D868
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x0023F670 File Offset: 0x0023D870
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x0023F679 File Offset: 0x0023D879
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x0023F684 File Offset: 0x0023D884
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0__o0.0Oo.);
			C1Button o.0ooO_O0o0. = this.O.0ooO_O0o0.;
			if (o.0ooO_O0o0. != null)
			{
				o.0ooO_O0o0..Click -= value;
			}
			this.O.0ooO_O0o0. = A_0;
			o.0ooO_O0o0. = this.O.0ooO_O0o0.;
			if (o.0ooO_O0o0. != null)
			{
				o.0ooO_O0o0..Click += value;
			}
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x0023F6C7 File Offset: 0x0023D8C7
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x0023F6CF File Offset: 0x0023D8CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x0023F6D8 File Offset: 0x0023D8D8
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x0023F6E0 File Offset: 0x0023D8E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.o0O0o.oo0O0Oo_.);
			TreeView treeView = this.o.o_0o0o__Oo.;
			if (treeView != null)
			{
				treeView.AfterSelect -= value;
			}
			this.o.o_0o0o__Oo. = A_0;
			treeView = this.o.o_0o0o__Oo.;
			if (treeView != null)
			{
				treeView.AfterSelect += value;
			}
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x0023F723 File Offset: 0x0023D923
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o0_oo0._.;
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x0023F72C File Offset: 0x0023D92C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0o0_._0.);
			C1Button c1Button = this.o_o0_oo0._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_o0_oo0._. = A_0;
			c1Button = this.o_o0_oo0._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x0023F76F File Offset: 0x0023D96F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO.O_O0_O_.;
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x0023F778 File Offset: 0x0023D978
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_.O00O.);
			C1Button c1Button = this.oOO.O_O0_O_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOO.O_O0_O_. = A_0;
			c1Button = this.oOO.O_O0_O_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x0023F7BB File Offset: 0x0023D9BB
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x0023F7C3 File Offset: 0x0023D9C3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x0600510E RID: 20750 RVA: 0x0023F7CC File Offset: 0x0023D9CC
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x0600510F RID: 20751 RVA: 0x0023F7D4 File Offset: 0x0023D9D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x06005110 RID: 20752 RVA: 0x0023F7DD File Offset: 0x0023D9DD
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06005111 RID: 20753 RVA: 0x0023F7E8 File Offset: 0x0023D9E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.ooO_o.o0O0.);
			PropertyGrid propertyGrid = this.oO0_0.oO_0_0_.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.oO0_0.oO_0_0_. = A_0;
			propertyGrid = this.oO0_0.oO_0_0_.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x0023F82B File Offset: 0x0023DA2B
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x0023F833 File Offset: 0x0023DA33
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O.0ooO_O0o0. = A_0;
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x0023F83C File Offset: 0x0023DA3C
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.O0.0__O_O0.;
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x0023F844 File Offset: 0x0023DA44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.O0.0__O_O0. = A_0;
		}

		// Token: 0x06005116 RID: 20758 RVA: 0x0023F84D File Offset: 0x0023DA4D
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.O.0ooO_O0o0.;
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x0023F858 File Offset: 0x0023DA58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.ooO_o.o0O0.);
			SelectedGridItemChangedEventHandler value2 = new SelectedGridItemChangedEventHandler(this.ooO_o.o0O0.);
			EventHandler value3 = new EventHandler(this.O.O0oOO0o0ooO.);
			PropertyGrid o.0ooO_O0o0. = this.O.0ooO_O0o0.;
			if (o.0ooO_O0o0. != null)
			{
				o.0ooO_O0o0..PropertyValueChanged -= value;
				o.0ooO_O0o0..SelectedGridItemChanged -= value2;
				o.0ooO_O0o0..SelectedObjectsChanged -= value3;
			}
			this.O.0ooO_O0o0. = A_0;
			o.0ooO_O0o0. = this.O.0ooO_O0o0.;
			if (o.0ooO_O0o0. != null)
			{
				o.0ooO_O0o0..PropertyValueChanged += value;
				o.0ooO_O0o0..SelectedGridItemChanged += value2;
				o.0ooO_O0o0..SelectedObjectsChanged += value3;
			}
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x0023F8D1 File Offset: 0x0023DAD1
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oO0_0.oO_0_0_.;
		}

		// Token: 0x06005119 RID: 20761 RVA: 0x0023F8D9 File Offset: 0x0023DAD9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oO0_0.oO_0_0_. = A_0;
		}

		// Token: 0x0600511A RID: 20762 RVA: 0x0023F8E4 File Offset: 0x0023DAE4
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x0023F8F8 File Offset: 0x0023DAF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO_00_0_O.oO0.);
				ToolStripMenuItem toolStripMenuItem = this.o.o_0o0o__Oo.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click -= value;
						num = 5;
						continue;
					case 1:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						goto IL_62;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 5:
						goto IL_62;
					}
					break;
					IL_62:
					this.o.o_0o0o__Oo. = A_0;
					toolStripMenuItem = this.o.o_0o0o__Oo.;
					num = 2;
				}
			}
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x0023F9A4 File Offset: 0x0023DBA4
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0.0__O_O0.;
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x0023F9B8 File Offset: 0x0023DBB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O.O___O0_0.);
				ToolStripMenuItem o0.0__O_O0. = this.O0.0__O_O0.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (o0.0__O_O0. != null)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_62;
					case 2:
						o0.0__O_O0..Click -= value;
						num = 3;
						continue;
					case 3:
						goto IL_62;
					case 4:
						if (o0.0__O_O0. != null)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						o0.0__O_O0..Click += value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.O0.0__O_O0. = A_0;
					o0.0__O_O0. = this.O0.0__O_O0.;
					num = 4;
				}
			}
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x0023FA61 File Offset: 0x0023DC61
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o.o_0o0o__Oo.;
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x0023FA69 File Offset: 0x0023DC69
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o.o_0o0o__Oo. = A_0;
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0023FA72 File Offset: 0x0023DC72
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O0o__0O.O0_o.;
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x0023FA7C File Offset: 0x0023DC7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__.O000OO_00.);
			C1Button o_O0o__0O.O0_o. = this.O_O0o__0O.O0_o.;
			if (o_O0o__0O.O0_o. != null)
			{
				o_O0o__0O.O0_o..Click -= value;
			}
			this.O_O0o__0O.O0_o. = A_0;
			o_O0o__0O.O0_o. = this.O_O0o__0O.O0_o.;
			if (o_O0o__0O.O0_o. != null)
			{
				o_O0o__0O.O0_o..Click += value;
			}
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x0023FABF File Offset: 0x0023DCBF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_o0.0o.;
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x0023FAC8 File Offset: 0x0023DCC8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.0OOOooo.);
			C1Button oo_o0.0o. = this.Oo_o0.0o.;
			if (oo_o0.0o. != null)
			{
				oo_o0.0o..Click -= value;
			}
			this.Oo_o0.0o. = A_0;
			oo_o0.0o. = this.Oo_o0.0o.;
			if (oo_o0.0o. != null)
			{
				oo_o0.0o..Click += value;
			}
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x0023FB0C File Offset: 0x0023DD0C
		internal O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000()
		{
			base.Activated += this.OO0O.O_OOO0O.;
			base.FormClosed += this.oo.0OOOooo.;
			base.FormClosing += this.oo.0OOOooo.;
			this.oOo0O.OO. = false;
			this.Oo_0O.OO_.();
			O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000.o.o_0o0o__Oo. = this;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oOo_O._.()
			});
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x0023FB9B File Offset: 0x0023DD9B
		internal void <<EMPTY_NAME>>(Ribbon A_0)
		{
			this.oOo0O.OO. = A_0;
			this.O_O0oOO0_OO.0.().Nodes[0].Expand();
			this.O_O0oOO0_OO.0.().SelectedNode = this.O_O0oOO0_OO.0.().Nodes[0];
		}

		// Token: 0x06005126 RID: 20774 RVA: 0x0023FBD6 File Offset: 0x0023DDD6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O.o.)
			{
				this.O_O.o. = false;
				if (this.oOo0O.OO. != null)
				{
					O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)this.oOo0O.OO.;
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO_O__o.O. = true;
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.ShowDialog();
				}
			}
		}

		// Token: 0x06005127 RID: 20775 RVA: 0x0023FC09 File Offset: 0x0023DE09
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			if (!this.o_oO__o_.o00O_.)
			{
				this.oOo0O.OO. = null;
			}
			this.o_oO__o_.o00O_. = false;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06005128 RID: 20776 RVA: 0x0023FC31 File Offset: 0x0023DE31
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (A_1.CloseReason == CloseReason.UserClosing && !this.o_oO__o_.o00O_.)
			{
				this.oOo_O._.().PerformClick();
			}
		}

		// Token: 0x06005129 RID: 20777 RVA: 0x0023FC50 File Offset: 0x0023DE50
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			string left = A_1.Node.Tag.ToString();
			if (Operators.CompareString(left, "Ribbon", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "ApplicationMenu", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "QAT", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..Oo__0OoO_oO.0_., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..Oo__0OoO_oO.0_., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "ConfigToolBar", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "TopToolBar", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..Oo__0OoO_oO.0_., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..Oo__0OoO_oO.0_., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "BottomToolBar", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, false);
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO..o_O.O_0_., new string[0], false, true);
				return;
			}
			if (Operators.CompareString(left, "ContextMenu", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = this.oOo0O.OO..Oo__0OoO_oO.0_.;
				this.O.0Oo_.().SelectedObject = null;
				return;
			}
			if (Operators.CompareString(left, "Tab", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = this.oOo0O.OO..Oo__0OoO_oO.0_.;
				this.O.0Oo_.().SelectedObject = null;
				return;
			}
			if (Operators.CompareString(left, "TabGroups", true) == 0)
			{
				this.O_O0oOO0_OO.0.().SelectedObject = this.oOo0O.OO..Oo__0OoO_oO.0_.;
				this.O.0Oo_.().SelectedObject = null;
			}
		}

		// Token: 0x0600512A RID: 20778 RVA: 0x0023FEF4 File Offset: 0x0023E0F4
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				this.ooO_o.o0O0.(RuntimeHelpers.GetObjectValue(A_0), new SelectedGridItemChangedEventArgs(null, this.O.0Oo_.().SelectedGridItem));
				IL_1F:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_26:
				num = 3;
				if (this.O_O0oOO0_OO.0.().SelectedObject == this.oOo0O.OO..Oo__0OoO_oO.0_. || this.O_O0oOO0_OO.0.().SelectedObject == this.oOo0O.OO..Oo__0OoO_oO.0_. || this.O_O0oOO0_OO.0.().SelectedObject == this.oOo0O.OO..Oo__0OoO_oO.0_.)
				{
					goto IL_146;
				}
				IL_79:
				num = 5;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Developer", true) != 0 || OO_00oOO.User.Type == UserTypeEnum.Developer)
				{
					goto IL_11E;
				}
				IL_A7:
				num = 6;
				if (A_1.OldValue != null)
				{
					goto IL_D9;
				}
				IL_B1:
				num = 7;
				((Ribbon)((Oo0000O_oO0)this.O_O0oOO0_OO.0.().SelectedObject).oOo0.0_O_oo_.()).Developer = "";
				goto IL_106;
				IL_D9:
				num = 9;
				((Ribbon)((Oo0000O_oO0)this.O_O0oOO0_OO.0.().SelectedObject).oOo0.0_O_oo_.()).Developer = A_1.OldValue.ToString();
				IL_106:
				num = 10;
				MessageBox.Show("非开发者不能更改设计者属性!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_146;
				IL_11E:
				num = 12;
				this.oOo0O.OO..O.0_o__o.(RuntimeHelpers.GetObjectValue(((Oo0000O_oO0)this.O_O0oOO0_OO.0.().SelectedObject).oOo0.0_O_oo_.()));
				IL_146:
				goto IL_1CC;
				IL_14B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_18D:
				goto IL_1C1;
				IL_18F:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_19F:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_18F;
			}
			IL_1C1:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1CC:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x002400F4 File Offset: 0x0023E2F4
		private void <<EMPTY_NAME>>(object A_0, SelectedGridItemChangedEventArgs A_1)
		{
			if (A_1.NewSelection == null || A_1.NewSelection.Value == null)
			{
				this.O_O0oOO0_OO.0.().Text = "";
				return;
			}
			EventString eventString = (EventString)A_1.NewSelection.Value;
			if (eventString.Count > 0)
			{
				this.O_O0oOO0_OO.0.().Text = eventString[0];
				return;
			}
			this.O_O0oOO0_OO.0.().Text = "";
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x00240164 File Offset: 0x0023E364
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num3;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				goto IL_5E;
				IL_09:
				int num2 = num3 + 1;
				num3 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_1F:
				goto IL_53;
				IL_21:
				int num4;
				num3 = num4;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_31:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num3 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_21;
			}
			IL_53:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5E:
			if (num3 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x002401E8 File Offset: 0x0023E3E8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOo0O.OO..DataTable.GetChanges() == null || MessageBox.Show(Main.O0.oOO00., "确定要放弃修改吗", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.No)
			{
				base.DialogResult = DialogResult.Cancel;
				if (this.O0_oOO0.Oo_0O0.)
				{
					Project.OpenSystemMenu();
				}
			}
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x0024023A File Offset: 0x0023E43A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOO._OoOoOo.();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x0024024C File Offset: 0x0023E44C
		internal void <<EMPTY_NAME>>()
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
				if (base.Visible || !this.o_oO__o_.o00O_.)
				{
					goto IL_2B;
				}
				IL_19:
				num2 = 3;
				this.oOo0O.OO. = null;
				IL_22:
				num2 = 4;
				this.o_oO__o_.o00O_. = false;
				IL_2B:
				num2 = 5;
				if (this.oOo0O.OO..DataTable.GetChanges() == null)
				{
					goto IL_48;
				}
				IL_3F:
				num2 = 6;
				this.oOo0O.OO. = true;
				IL_48:
				num2 = 7;
				OooOOoOOo.OoO_0_OoO_._.(this.oOo0O.OO..DataTable, true);
				IL_5B:
				num2 = 8;
				if (this.oOo0O.OO..DataTable != O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()])
				{
					goto IL_F4;
				}
				IL_7E:
				num2 = 9;
				string file = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Ribbon.dll";
				IL_A0:
				num2 = 10;
				if (!OO_00oOO.FileSys.FileExists(file))
				{
					goto IL_BE;
				}
				IL_B0:
				num2 = 11;
				OO_00oOO.FileSys.DeleteFile(file);
				IL_BE:
				num2 = 12;
				Main.O0.oOO00..SuspendLayout();
				IL_CB:
				num2 = 13;
				Main.O0.oOO00..o0_O._oO00_0O.(false);
				IL_DA:
				num2 = 14;
				Main.O0.oOO00..O00O.O.();
				IL_E7:
				num2 = 15;
				Main.O0.oOO00..ResumeLayout();
				IL_F4:
				num2 = 16;
				Main.O0_.O0__000_O.();
				IL_FC:
				num2 = 17;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Rows.Count > 6 || O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Rows.Count <= 4)
				{
					goto IL_157;
				}
				IL_141:
				num2 = 18;
				MessageBox.Show("自定义菜单需要有3个以上的组件才会生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_157:
				num2 = 19;
				this.oOo0O.OO. = null;
				IL_161:
				goto IL_203;
				IL_166:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1C4:
				goto IL_1F8;
				IL_1C6:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1D6:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1C6;
			}
			IL_1F8:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_203:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x00240480 File Offset: 0x0023E680
		internal void <<EMPTY_NAME>>()
		{
			this.o_oO__o_.o00O_. = true;
			base.Close();
			new O\u3000\u3002\u3002\u3002(this)
			{
				Owner = Main.O0.oOO00.,
				Location = new Point(388, 300)
			}.Show();
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x002404BC File Offset: 0x0023E6BC
		private void <<EMPTY_NAME>>()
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
				if (!O00O0_oo_.O__o00o0.Ooo..o0oo.oo.)
				{
					goto IL_38;
				}
				IL_15:
				num2 = 3;
				if (Project.o_O0._oo.())
				{
					goto IL_38;
				}
				IL_1E:
				num2 = 4;
				MessageBox.Show(O00O0_oo_.o.O000_0_.(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_473;
				IL_38:
				num2 = 6;
				Information.Err().Clear();
				IL_44:
				num2 = 7;
				Catalog catalog = new CatalogClass();
				IL_4C:
				num2 = 8;
				ADOX.Table table = new TableClass();
				IL_55:
				num2 = 9;
				Index index = new IndexClass();
				IL_5F:
				num2 = 10;
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				IL_69:
				num2 = 11;
				saveFileDialog.Filter = "菜单文件(*" + o0oO0O0_0__.O_00_.0_0o_.() + ")|*" + o0oO0O0_0__.O_00_.0_0o_.();
				IL_8C:
				num2 = 12;
				saveFileDialog.OverwritePrompt = true;
				IL_97:
				num2 = 13;
				saveFileDialog.AddExtension = true;
				IL_A2:
				num2 = 14;
				saveFileDialog.CheckPathExists = true;
				IL_AD:
				num2 = 15;
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					goto IL_473;
				}
				IL_BD:
				num2 = 16;
				string fileName = saveFileDialog.FileName;
				IL_C9:
				num2 = 19;
				if (!c.oo0o__o00O._.().FileSystem.FileExists(fileName))
				{
					goto IL_F3;
				}
				IL_DF:
				num2 = 20;
				c.oo0o__o00O._.().FileSystem.DeleteFile(fileName);
				IL_F3:
				num2 = 21;
				catalog.Create(OooOOoOOo.oo0OOooO0_o0._.(fileName));
				IL_104:
				num2 = 22;
				table = new TableClass();
				IL_10E:
				num2 = 23;
				index = new IndexClass();
				IL_118:
				num2 = 24;
				table.Name = o0oO0O0_0__.o0o0o._O0OoO.();
				IL_127:
				num2 = 25;
				table.Columns.Append("Key", ADOX.DataTypeEnum.adVarWChar, 8);
				IL_141:
				num2 = 26;
				table.Columns.Append("ParentKey", ADOX.DataTypeEnum.adVarWChar, 8);
				IL_15B:
				num2 = 27;
				table.Columns.Append("Name", ADOX.DataTypeEnum.adVarWChar, 32);
				IL_176:
				num2 = 28;
				table.Columns.Append("Index", ADOX.DataTypeEnum.adInteger, 0);
				IL_18C:
				num2 = 29;
				table.Columns.Append("Type", ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				IL_1A3:
				num2 = 30;
				table.Columns.Append("Pane", ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				IL_1BA:
				num2 = 31;
				table.Columns.Append("Property", ADOX.DataTypeEnum.adLongVarWChar, 0);
				IL_1D4:
				num2 = 32;
				table.Columns.Append("Code", ADOX.DataTypeEnum.adLongVarWChar, 0);
				IL_1EE:
				num2 = 33;
				table.Columns["ParentKey"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_208:
				num2 = 34;
				table.Columns["Name"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_222:
				num2 = 35;
				table.Columns["Index"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_23C:
				num2 = 36;
				table.Columns["Pane"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_256:
				num2 = 37;
				table.Columns["Property"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_270:
				num2 = 38;
				table.Columns["Code"].Attributes = ColumnAttributesEnum.adColNullable;
				IL_28A:
				num2 = 39;
				index.Name = "PrimaryKey";
				IL_299:
				num2 = 40;
				index.Columns.Append("Key", ADOX.DataTypeEnum.adVarWChar, 0);
				IL_2B3:
				num2 = 41;
				index.PrimaryKey = true;
				IL_2BE:
				num2 = 42;
				index.Unique = true;
				IL_2C9:
				num2 = 43;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				IL_2E4:
				num2 = 44;
				catalog.Tables.Append(table);
				IL_2F4:
				num2 = 45;
				((Connection)catalog.ActiveConnection).Close();
				IL_307:
				num2 = 46;
				catalog = null;
				IL_30C:
				num2 = 47;
				OleDbConnection oleDbConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(fileName));
				IL_31D:
				num2 = 48;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From [" + o0oO0O0_0__.o0o0o._O0OoO.() + "]", oleDbConnection);
				IL_33D:
				num2 = 49;
				DataTable dataTable = this.oOo0O.OO..DataTable.Copy();
				IL_352:
				num2 = 50;
				dataTable.AcceptChanges();
				IL_35C:
				num2 = 51;
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				IL_366:
				num2 = 52;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_387:
					num2 = 53;
					dataRow.SetAdded();
					IL_391:
					num2 = 54;
				}
				IL_39D:
				num2 = 55;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_3B5:
				num2 = 56;
				DataRow dataRow2 = dataTable.NewRow();
				IL_3C1:
				num2 = 57;
				dataRow2["Name"] = "_Identify_";
				IL_3D5:
				num2 = 58;
				dataRow2["Type"] = RibbonItemTypeEnum.Identify;
				IL_3EE:
				num2 = 59;
				dataRow2["key"] = o00O_O.oo0.0o0_0.(8);
				IL_403:
				num2 = 60;
				dataRow2["Property"] = O00O0_oo_.O.oO__o.();
				IL_417:
				num2 = 61;
				dataTable.Rows.Add(dataRow2);
				IL_428:
				num2 = 62;
				oleDbConnection.Open();
				IL_432:
				num2 = 63;
				oleDbDataAdapter.Update(dataTable);
				IL_43F:
				num2 = 64;
				oleDbConnection.Close();
				IL_449:
				num2 = 65;
				if (Information.Err().Number == 0)
				{
					goto IL_473;
				}
				IL_458:
				num2 = 66;
				MessageBox.Show(Information.Err().Description, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_473:
				goto IL_5D5;
				IL_478:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_596:
				goto IL_5CA;
				IL_598:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5A8:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_598;
			}
			IL_5CA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5D5:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x00240AC4 File Offset: 0x0023ECC4
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Information.Err().Clear();
				IL_13:
				num2 = 3;
				OpenFileDialog openFileDialog = new OpenFileDialog();
				IL_1B:
				num2 = 4;
				string text = "";
				IL_24:
				num2 = 5;
				openFileDialog.CheckFileExists = true;
				IL_2D:
				num2 = 6;
				openFileDialog.Filter = "菜单文件(*" + o0oO0O0_0__.O_00_.0_0o_.() + ")|*" + o0oO0O0_0__.O_00_.0_0o_.();
				IL_4E:
				num2 = 7;
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					goto IL_401;
				}
				IL_5C:
				num2 = 8;
				string fileName = openFileDialog.FileName;
				IL_66:
				num2 = 11;
				if (MessageBox.Show("如果应用模板，当前的菜单设计将全部丢失，且不可恢复，确定要应用模板吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					goto IL_401;
				}
				IL_81:
				num2 = 13;
				OleDbConnection oleDbConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(fileName));
				IL_92:
				num2 = 14;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From [" + o0oO0O0_0__.o0o0o._O0OoO.() + "]", oleDbConnection);
				IL_B2:
				num2 = 15;
				oleDbConnection.Open();
				IL_BC:
				num2 = 16;
				this.oOo0O.OO..DataTable.BeginLoadData();
				IL_CF:
				num2 = 17;
				this.oOo0O.OO..DataTable.RejectChanges();
				IL_E2:
				num2 = 18;
				int num3 = this.oOo0O.OO..DataTable.Rows.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_103:
					num2 = 19;
					this.oOo0O.OO..DataTable.Rows[i].Delete();
					IL_122:
					num2 = 20;
				}
				IL_131:
				num2 = 21;
				OooOOoOOo.OoO_0_OoO_._.(this.oOo0O.OO..DataTable, true);
				IL_145:
				num2 = 22;
				oleDbDataAdapter.Fill(this.oOo0O.OO..DataTable);
				IL_15B:
				num2 = 23;
				DataTable dataTable = this.oOo0O.OO..DataTable;
				IL_16B:
				num2 = 24;
				if (dataTable.Rows.Count <= 0)
				{
					goto IL_1E7;
				}
				IL_17D:
				num2 = 25;
				DataRow dataRow = dataTable.Rows[dataTable.Rows.Count - 1];
				IL_19C:
				num2 = 26;
				if (Conversions.ToInteger(dataRow["Type"]) != 250)
				{
					goto IL_1E7;
				}
				IL_1B7:
				num2 = 27;
				text = dataRow["Property"].ToString();
				IL_1CD:
				num2 = 28;
				text = o_0_oOO__.oO._0o_O0oOo.(text);
				IL_1D9:
				num2 = 29;
				text = text.Substring(0, 6);
				IL_1E7:
				dataTable = null;
				IL_1EA:
				num2 = 31;
				IEnumerator enumerator = this.oOo0O.OO..DataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow2 = (DataRow)obj;
					IL_217:
					num2 = 32;
					dataRow2.SetAdded();
					IL_221:
					num2 = 33;
					if (Operators.CompareString(text, "", true) > 0 && !dataRow2.IsNull("Code"))
					{
						IL_248:
						num2 = 34;
						string text2 = dataRow2["code"].ToString();
						IL_25E:
						num2 = 35;
						if (text2.StartsWith("{") && text2.EndsWith("}"))
						{
							IL_27D:
							num2 = 36;
							text2 = text2.TrimStart(new char[]
							{
								'{'
							}).TrimEnd(new char[]
							{
								'}'
							});
							IL_2A4:
							num2 = 37;
							text2 = o__Oo__OOO0_.oo00__O0_._oO.(text2, o0oO0O0_0__.o0.oO_oo_o.(), text);
							IL_2B7:
							num2 = 38;
							text2 = "{" + o__Oo__OOO0_.o__0__.o0o0O_.(text2, o0oO0O0_0__.o0.oO_oo_o.(), OooOOoOOo.OoO___._O0.()) + "}";
							IL_2DC:
							num2 = 39;
							dataRow2["code"] = text2;
						}
					}
					IL_2ED:
					num2 = 40;
				}
				IL_2FC:
				num2 = 41;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_314:
				num2 = 42;
				this.oOo0O.OO..DataTable.EndLoadData();
				IL_327:
				num2 = 43;
				this.oOo0O.OO..O.0_o__o.();
				IL_335:
				num2 = 44;
				if (this.O_O0oOO0_OO.0.().SelectedNode == this.O_O0oOO0_OO.0.().Nodes[0])
				{
					goto IL_377;
				}
				IL_356:
				num2 = 45;
				this.O_O0oOO0_OO.0.().SelectedNode = this.O_O0oOO0_OO.0.().Nodes[0];
				goto IL_3B9;
				IL_377:
				num2 = 47;
				this.O_O0oOO0_OO.0.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO., new string[0], false, false);
				IL_398:
				num2 = 48;
				this.O.0Oo_.().SelectedObject = new Oo0000O_oO0(this.oOo0O.OO., new string[0], false, true);
				IL_3B9:
				num2 = 49;
				oleDbConnection.Close();
				IL_3C3:
				num2 = 50;
				OooOOoOOo.OoO_0_OoO_._.(this.oOo0O.OO..DataTable, true);
				IL_3D7:
				num2 = 51;
				if (Information.Err().Number == 0)
				{
					goto IL_401;
				}
				IL_3E6:
				num2 = 52;
				MessageBox.Show(Information.Err().Description, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_401:
				goto IL_52B;
				IL_406:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_4EC:
				goto IL_520;
				IL_4EE:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4FE:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_4EE;
			}
			IL_520:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_52B:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x00241020 File Offset: 0x0023F220
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooO_o.o0O0.();
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x00241028 File Offset: 0x0023F228
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_o.OO0OOO.();
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x00241030 File Offset: 0x0023F230
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo_O._.().Show(this.oo0O.0.(), new Point(0, this.oo0O.0.().Height));
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x00241054 File Offset: 0x0023F254
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_O0oOO0_OO.0.().Text = "";
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x00241066 File Offset: 0x0023F266
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OO_00oOO.o__.OO0o.(OO_00oOO.OOO0O__OOO.OOoOOOoo0O._., "");
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x00241074 File Offset: 0x0023F274
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOo0O.OO. = null;
			bool a_ = OO_00oOO.SystemReady;
			OO_00oOO.SystemReady = false;
			new ooo00_OoO_O_().oo000Oo.o_.(Main.O0.oOO00..oOo_Oo.0Oooo.(), O00O0_oo_.Ooo_Oo.O0ooO.(), Main.O0.oOO00..oOo_Oo.0Oooo.(), this.oOo0O.OO.);
			Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow = !Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow;
			Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow = !Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow;
			O00O0_oo_.OO_0.0o. = Ooo_.O._00o.(this.oOo0O.OO..DataTable, "", "", new string[]
			{
				"Key"
			}, "Ribbon", null, null, null);
			OO_00oOO.SystemReady = a_;
			Main.O0.oOO00..O0O_oO_.o0Oo0_. = false;
			O00O0_oo_.Oo.O_. = true;
			string a_2 = "Load_" + Conversions.ToString(Main.O0.oOO00..oOo_Oo.0Oooo.().Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, new object[0], true, "菜单", false);
			if (Conversions.ToInteger(Interaction.IIf(this.oOo0O.OO..Minimized, 2, 1)) != 2)
			{
				Main.O0.oOO00..O00O.O.();
			}
			this.oO_00_0_O.oO0.();
			this.O0_oOO0.Oo_0O0. = true;
		}

		// Token: 0x04002158 RID: 8536
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002159 RID: 8537
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400215A RID: 8538
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400215B RID: 8539
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400215C RID: 8540
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400215D RID: 8541
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400215E RID: 8542
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400215F RID: 8543
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04002160 RID: 8544
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04002161 RID: 8545
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04002162 RID: 8546
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04002163 RID: 8547
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04002164 RID: 8548
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04002165 RID: 8549
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04002166 RID: 8550
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04002167 RID: 8551
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04002168 RID: 8552
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x04002169 RID: 8553
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400216A RID: 8554
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400216B RID: 8555
		internal Ribbon <<EMPTY_NAME>>;

		// Token: 0x0400216C RID: 8556
		internal static O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;

		// Token: 0x0400216D RID: 8557
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400216E RID: 8558
		internal Form <<EMPTY_NAME>>;

		// Token: 0x0400216F RID: 8559
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04002170 RID: 8560
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04002171 RID: 8561
		internal bool <<EMPTY_NAME>>;
	}
}
