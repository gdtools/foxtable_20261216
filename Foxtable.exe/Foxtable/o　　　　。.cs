using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000188 RID: 392
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 : Form
	{
		// Token: 0x0600127E RID: 4734 RVA: 0x00081970 File Offset: 0x0007FB70
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0_ooO0.o. != null)
				{
					this.O0_ooO0.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000819B0 File Offset: 0x0007FBB0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0_ooO0.o. = new Container();
			this.oO0.O.(new TreeView());
			this.o_O0.O0o.(new C1Button());
			this.o.o0O_0.(new C1Button());
			this.oO__.__o.(new C1Button());
			this.O_0_._Oo0.(new C1Button());
			this.ooO.Oo0.(new C1Button());
			this.O_oO_0.O0o_o0o.(new C1Button());
			this.O_.O___0O_o_.(new C1Button());
			this.O__.___0.(new C1Button());
			this.oO0.O.(new PropertyGrid());
			this.O0_.0o00o.(new C1Button());
			this.OOo_0.O0O00_.(new C1Button());
			this.oO0.O.(new ContextMenuStrip(this.O0_ooO0.o.));
			this.O_0o0o_Oo_.0.(new ToolStripMenuItem());
			this.oo__O_.O_00O__.(new ToolStripMenuItem());
			this.oO0.O.(new ToolStripMenuItem());
			this.O.0oOOoO_o.(new ToolStripMenuItem());
			this.o__ooO0_oo0._0.(new C1Button());
			this.o0O0o.o.(new C1Button());
			this.OoO.oooo0_O.(new C1Button());
			this.O0__0._O_00.().SuspendLayout();
			base.SuspendLayout();
			this.O0__0._O_00.().HideSelection = false;
			this.O0__0._O_00.().Location = new Point(12, 15);
			this.O0__0._O_00.().Name = "TreeView1";
			this.O0__0._O_00.().Size = new Size(204, 472);
			this.O0__0._O_00.().TabIndex = 0;
			this.O_o__O_.OoO.().Location = new Point(223, 16);
			this.O_o__O_.OoO.().Name = "btnAddMenu";
			this.O_o__O_.OoO.().Size = new Size(84, 23);
			this.O_o__O_.OoO.().TabIndex = 1;
			this.O_o__O_.OoO.().Text = "增加菜单";
			this.O_o__O_.OoO.().UseVisualStyleBackColor = true;
			this.O.O_O_Oo0oO.().Location = new Point(223, 46);
			this.O.O_O_Oo0oO.().Name = "btnAddCommand";
			this.O.O_O_Oo0oO.().Size = new Size(84, 23);
			this.O.O_O_Oo0oO.().TabIndex = 2;
			this.O.O_O_Oo0oO.().Text = "增加项";
			this.O.O_O_Oo0oO.().UseVisualStyleBackColor = true;
			this.O0O0OOoo.O000.().Location = new Point(223, 76);
			this.O0O0OOoo.O000.().Name = "btnAddChild";
			this.O0O0OOoo.O000.().Size = new Size(84, 23);
			this.O0O0OOoo.O000.().TabIndex = 3;
			this.O0O0OOoo.O000.().Text = "增加子项";
			this.O0O0OOoo.O000.().UseVisualStyleBackColor = true;
			this.oooO0_O_o.0O.().Location = new Point(223, 106);
			this.oooO0_O_o.0O.().Name = "btnDelete";
			this.oooO0_O_o.0O.().Size = new Size(84, 23);
			this.oooO0_O_o.0O.().TabIndex = 4;
			this.oooO0_O_o.0O.().Text = "删除";
			this.oooO0_O_o.0O.().UseVisualStyleBackColor = true;
			this.o_.OO_0o__oO.().Location = new Point(223, 154);
			this.o_.OO_0o__oO.().Name = "btnMoveUP";
			this.o_.OO_0o__oO.().Size = new Size(84, 23);
			this.o_.OO_0o__oO.().TabIndex = 5;
			this.o_.OO_0o__oO.().Text = "上移";
			this.o_.OO_0o__oO.().UseVisualStyleBackColor = true;
			this.OO0._OO.().Location = new Point(223, 184);
			this.OO0._OO.().Name = "btnModeDown";
			this.OO0._OO.().Size = new Size(84, 23);
			this.OO0._OO.().TabIndex = 6;
			this.OO0._OO.().Text = "下移";
			this.OO0._OO.().UseVisualStyleBackColor = true;
			this.O00._0O0.().Location = new Point(223, 213);
			this.O00._0O0.().Name = "btnMoveLeft";
			this.O00._0O0.().Size = new Size(84, 23);
			this.O00._0O0.().TabIndex = 7;
			this.O00._0O0.().Text = "左移";
			this.O00._0O0.().UseVisualStyleBackColor = true;
			this.oOOO.00o_Oooo.().Location = new Point(223, 242);
			this.oOOO.00o_Oooo.().Name = "btnModeRight";
			this.oOOO.00o_Oooo.().Size = new Size(84, 23);
			this.oOOO.00o_Oooo.().TabIndex = 8;
			this.oOOO.00o_Oooo.().Text = "右移";
			this.oOOO.00o_Oooo.().UseVisualStyleBackColor = true;
			this.O0__0._O_00.().Location = new Point(313, 16);
			this.O0__0._O_00.().Name = "PropertyGrid1";
			this.O0__0._O_00.().PropertySort = PropertySort.NoSort;
			this.O0__0._O_00.().Size = new Size(392, 472);
			this.O0__0._O_00.().TabIndex = 9;
			this.O0__0._O_00.().ToolbarVisible = false;
			this.o0_._0oo.().DialogResult = DialogResult.OK;
			this.o0_._0oo.().Location = new Point(549, 501);
			this.o0_._0oo.().Name = "btnOK";
			this.o0_._0oo.().Size = new Size(75, 23);
			this.o0_._0oo.().TabIndex = 10;
			this.o0_._0oo.().Text = "确定";
			this.o0_._0oo.().UseVisualStyleBackColor = true;
			this.O0o0_.oo0O000.().Location = new Point(630, 501);
			this.O0o0_.oo0O000.().Name = "btnCancel";
			this.O0o0_.oo0O000.().Size = new Size(75, 23);
			this.O0o0_.oo0O000.().TabIndex = 11;
			this.O0o0_.oo0O000.().Text = "取消";
			this.O0o0_.oo0O000.().UseVisualStyleBackColor = true;
			this.O0__0._O_00.().Items.AddRange(new ToolStripItem[]
			{
				this.OO0O._.(),
				this.o_.O__.(),
				this.oO.o0OoO_.(),
				this.OO0._OO.()
			});
			this.O0__0._O_00.().Name = "mnuAddMenu";
			this.O0__0._O_00.().Size = new Size(149, 92);
			this.OO0O._.().Name = "mnuAddMainMenu";
			this.OO0O._.().Size = new Size(148, 22);
			this.OO0O._.().Text = "增加主菜单";
			this.o_.O__.().Name = "mnuAddToolBar";
			this.o_.O__.().Size = new Size(148, 22);
			this.o_.O__.().Text = "增加工具栏";
			this.oO.o0OoO_.().Name = "mnuAddStatusBar";
			this.oO.o0OoO_.().Size = new Size(148, 22);
			this.oO.o0OoO_.().Text = "增加状态栏";
			this.OO0._OO.().Name = "mnuAddContextMenu";
			this.OO0._OO.().Size = new Size(148, 22);
			this.OO0._OO.().Text = "增加快捷菜单";
			this.oO.0oooo0O_o0.().Location = new Point(12, 501);
			this.oO.0oooo0O_o0.().Name = "Button1";
			this.oO.0oooo0O_o0.().Size = new Size(75, 23);
			this.oO.0oooo0O_o0.().TabIndex = 12;
			this.oO.0oooo0O_o0.().Text = "存为模版";
			this.oO.0oooo0O_o0.().UseVisualStyleBackColor = true;
			this.O0Oo.OO0o0O.().Location = new Point(93, 501);
			this.O0Oo.OO0o0O.().Name = "Button2";
			this.O0Oo.OO0o0O.().Size = new Size(75, 23);
			this.O0Oo.OO0o0O.().TabIndex = 13;
			this.O0Oo.OO0o0O.().Text = "调用模版";
			this.O0Oo.OO0o0O.().UseVisualStyleBackColor = true;
			this.O0O_.OO0.().Location = new Point(175, 501);
			this.O0O_.OO0.().Name = "btnPreview";
			this.O0O_.OO0.().Size = new Size(75, 23);
			this.O0O_.OO0.().TabIndex = 14;
			this.O0O_.OO0.().Text = "预览";
			this.O0O_.OO0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(717, 534);
			base.Controls.Add(this.O0O_.OO0.());
			base.Controls.Add(this.O0Oo.OO0o0O.());
			base.Controls.Add(this.oO.0oooo0O_o0.());
			base.Controls.Add(this.O0o0_.oo0O000.());
			base.Controls.Add(this.o0_._0oo.());
			base.Controls.Add(this.O0__0._O_00.());
			base.Controls.Add(this.oOOO.00o_Oooo.());
			base.Controls.Add(this.O00._0O0.());
			base.Controls.Add(this.OO0._OO.());
			base.Controls.Add(this.o_.OO_0o__oO.());
			base.Controls.Add(this.oooO0_O_o.0O.());
			base.Controls.Add(this.O0O0OOoo.O000.());
			base.Controls.Add(this.O.O_O_Oo0oO.());
			base.Controls.Add(this.O_o__O_.OoO.());
			base.Controls.Add(this.O0__0._O_00.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "DataTables";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "菜单编辑器";
			this.O0__0._O_00.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0008235D File Offset: 0x0008055D
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.oo0000.OO_.;
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00082368 File Offset: 0x00080568
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.oO0.O.);
			TreeView treeView = this.oo0000.OO_.;
			if (treeView != null)
			{
				treeView.AfterSelect -= value;
			}
			this.oo0000.OO_. = A_0;
			treeView = this.oo0000.OO_.;
			if (treeView != null)
			{
				treeView.AfterSelect += value;
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000823AB File Offset: 0x000805AB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00o0oo_OO.oo_.;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000823B4 File Offset: 0x000805B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.oO0ooo.o_.);
			C1Button c1Button = this.o00o0oo_OO.oo_.;
			if (c1Button != null)
			{
				c1Button.MouseDown -= value;
			}
			this.o00o0oo_OO.oo_. = A_0;
			c1Button = this.o00o0oo_OO.oo_.;
			if (c1Button != null)
			{
				c1Button.MouseDown += value;
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000823F7 File Offset: 0x000805F7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_.o_o_o_O.;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00082400 File Offset: 0x00080600
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_Oo_._OO.);
			C1Button oo_.o_o_o_O. = this.Oo_.o_o_o_O.;
			if (oo_.o_o_o_O. != null)
			{
				oo_.o_o_o_O..Click -= value;
			}
			this.Oo_.o_o_o_O. = A_0;
			oo_.o_o_o_O. = this.Oo_.o_o_o_O.;
			if (oo_.o_o_o_O. != null)
			{
				oo_.o_o_o_O..Click += value;
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00082443 File Offset: 0x00080643
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_o_._.;
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x0008244C File Offset: 0x0008064C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOooo__0.__o_.);
			C1Button oo_o_._. = this.OO_o_._.;
			if (oo_o_._. != null)
			{
				oo_o_._..Click -= value;
			}
			this.OO_o_._. = A_0;
			oo_o_._. = this.OO_o_._.;
			if (oo_o_._. != null)
			{
				oo_o_._..Click += value;
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x0008248F File Offset: 0x0008068F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOo.oO.;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00082498 File Offset: 0x00080698
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0.0_o_.);
			C1Button c1Button = this.oOOo.oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOOo.oO. = A_0;
			c1Button = this.oOOo.oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000824DB File Offset: 0x000806DB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.____.;
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x000824E4 File Offset: 0x000806E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO_.0Oo00o.);
			C1Button c1Button = this.o.____.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.____. = A_0;
			c1Button = this.o.____.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00082527 File Offset: 0x00080727
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Ooo0oOoO._o.;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00082530 File Offset: 0x00080730
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0.0o0_O0oo0O.);
			C1Button ooo0oOoO._o. = this.Ooo0oOoO._o.;
			if (ooo0oOoO._o. != null)
			{
				ooo0oOoO._o..Click -= value;
			}
			this.Ooo0oOoO._o. = A_0;
			ooo0oOoO._o. = this.Ooo0oOoO._o.;
			if (ooo0oOoO._o. != null)
			{
				ooo0oOoO._o..Click += value;
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00082573 File Offset: 0x00080773
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_Ooo.Oo.;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x0008257C File Offset: 0x0008077C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0ooo.o0.);
			C1Button o_Ooo.Oo. = this.O_Ooo.Oo.;
			if (o_Ooo.Oo. != null)
			{
				o_Ooo.Oo..Click -= value;
			}
			this.O_Ooo.Oo. = A_0;
			o_Ooo.Oo. = this.O_Ooo.Oo.;
			if (o_Ooo.Oo. != null)
			{
				o_Ooo.Oo..Click += value;
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000825BF File Offset: 0x000807BF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_0_.0_.;
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000825C8 File Offset: 0x000807C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_O.OO_.);
			C1Button oo_0_.0_. = this.OO_0_.0_.;
			if (oo_0_.0_. != null)
			{
				oo_0_.0_..Click -= value;
			}
			this.OO_0_.0_. = A_0;
			oo_0_.0_. = this.OO_0_.0_.;
			if (oo_0_.0_. != null)
			{
				oo_0_.0_..Click += value;
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x0008260B File Offset: 0x0008080B
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.oo0000.OO_.;
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00082614 File Offset: 0x00080814
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.O.O00_o.);
			PropertyGrid propertyGrid = this.oo0000.OO_.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.oo0000.OO_. = A_0;
			propertyGrid = this.oo0000.OO_.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00082657 File Offset: 0x00080857
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0oOO0.O_o_.;
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00082660 File Offset: 0x00080860
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.Ooo_0_o0o_O.);
			C1Button o_0oOO0.O_o_. = this.O_0oOO0.O_o_.;
			if (o_0oOO0.O_o_. != null)
			{
				o_0oOO0.O_o_..Click -= value;
			}
			this.O_0oOO0.O_o_. = A_0;
			o_0oOO0.O_o_. = this.O_0oOO0.O_o_.;
			if (o_0oOO0.O_o_. != null)
			{
				o_0oOO0.O_o_..Click += value;
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000826A3 File Offset: 0x000808A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_O0O.o0_O_00.;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000826AC File Offset: 0x000808AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.o00_o0_ooo.);
			C1Button oo_O0O.o0_O_00. = this.Oo_O0O.o0_O_00.;
			if (oo_O0O.o0_O_00. != null)
			{
				oo_O0O.o0_O_00..Click -= value;
			}
			this.Oo_O0O.o0_O_00. = A_0;
			oo_O0O.o0_O_00. = this.Oo_O0O.o0_O_00.;
			if (oo_O0O.o0_O_00. != null)
			{
				oo_O0O.o0_O_00..Click += value;
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000826EF File Offset: 0x000808EF
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oo0000.OO_.;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000826F7 File Offset: 0x000808F7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oo0000.OO_. = A_0;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00082700 File Offset: 0x00080900
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo0000.OO_.;
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00082714 File Offset: 0x00080914
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO0oO.O_O00.);
				ToolStripMenuItem toolStripMenuItem = this.oo0000.OO_.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 3;
							continue;
						}
						goto IL_62;
					case 1:
						toolStripMenuItem.Click += value;
						num = 5;
						continue;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						toolStripMenuItem.Click -= value;
						num = 4;
						continue;
					case 4:
						goto IL_62;
					case 5:
						return;
					}
					break;
					IL_62:
					this.oo0000.OO_. = A_0;
					toolStripMenuItem = this.oo0000.OO_.;
					num = 2;
				}
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000827C0 File Offset: 0x000809C0
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O0.O__oo_0.;
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000827D4 File Offset: 0x000809D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o.o0O_0.);
				ToolStripMenuItem o0.O__oo_0. = this.O0.O__oo_0.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (o0.O__oo_0. != null)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (o0.O__oo_0. != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_62;
					case 2:
						o0.O__oo_0..Click += value;
						num = 5;
						continue;
					case 3:
						goto IL_62;
					case 4:
						o0.O__oo_0..Click -= value;
						num = 3;
						continue;
					case 5:
						return;
					}
					break;
					IL_62:
					this.O0.O__oo_0. = A_0;
					o0.O__oo_0. = this.O0.O__oo_0.;
					num = 0;
				}
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00082880 File Offset: 0x00080A80
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O00.o.;
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00082894 File Offset: 0x00080A94
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.OOO_0.o_O.);
				ToolStripMenuItem o00.o. = this.O00.o.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						o00.o..Click += value;
						num = 2;
						continue;
					case 1:
						if (o00.o. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						return;
					case 3:
						if (true)
						{
						}
						o00.o..Click -= value;
						num = 5;
						continue;
					case 4:
						if (o00.o. != null)
						{
							num = 3;
							continue;
						}
						goto IL_5A;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.O00.o. = A_0;
					o00.o. = this.O00.o.;
					num = 1;
				}
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0008293C File Offset: 0x00080B3C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.o0_.O0oO.;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00082950 File Offset: 0x00080B50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o_ooo0oOO.O0_o.);
				ToolStripMenuItem toolStripMenuItem = this.o0_.O0oO.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 3;
						continue;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						goto IL_5A;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						goto IL_5A;
					case 4:
						return;
					case 5:
						toolStripMenuItem.Click += value;
						num = 4;
						continue;
					}
					break;
					IL_5A:
					this.o0_.O0oO. = A_0;
					toolStripMenuItem = this.o0_.O0oO.;
					num = 2;
				}
			}
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000829F6 File Offset: 0x00080BF6
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_Ooo.OO.;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00082A00 File Offset: 0x00080C00
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0OoOOo.0O.);
			C1Button c1Button = this.o_Ooo.OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_Ooo.OO. = A_0;
			c1Button = this.o_Ooo.OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00082A43 File Offset: 0x00080C43
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.0O0o000O_.;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00082A4C File Offset: 0x00080C4C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_o__O_.OoO.);
			C1Button c1Button = this.o.0O0o000O_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.0O0o000O_. = A_0;
			c1Button = this.o.0O0o000O_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00082A8F File Offset: 0x00080C8F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.00o_OO0O_oo.;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00082A98 File Offset: 0x00080C98
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.o_oo0oo.);
			C1Button c1Button = this.o.00o_OO0O_oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.00o_OO0O_oo. = A_0;
			c1Button = this.o.00o_OO0O_oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00082ADC File Offset: 0x00080CDC
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			if (Operators.CompareString(A_1.ChangedItem.Label, "名称", true) == 0)
			{
				this.O0__0._O_00.().SelectedNode.Text = A_1.ChangedItem.Value.ToString();
				this.O0__0._O_00.().SelectedNode.Name = A_1.ChangedItem.Value.ToString();
			}
			if (Operators.CompareString(A_1.ChangedItem.Label, "类型", true) == 0 && this.O0__0._O_00.().SelectedNode.Tag is FormMenuItemProperty)
			{
				FormMenuItemProperty formMenuItemProperty = (FormMenuItemProperty)this.O0__0._O_00.().SelectedNode.Tag;
				if (formMenuItemProperty.Type != StripItemTypeEnum.Button && formMenuItemProperty.Type != StripItemTypeEnum.SplitButton)
				{
					formMenuItemProperty.DisplayText = true;
				}
				this.O0__0._O_00.().SelectedObject = new Oo0000O_oO0(RuntimeHelpers.GetObjectValue(this.O0__0._O_00.().SelectedNode.Tag), new string[0], false, false);
				this.oO0.O.(this.O0__0._O_00.().SelectedNode, ((FormMenuItemProperty)this.O0__0._O_00.().SelectedNode.Tag).Type);
			}
			this.oo0000.OO_. = true;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00082C08 File Offset: 0x00080E08
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0__0._O_00.().SelectedNode != null)
			{
				TreeNodeCollection nodes;
				if (this.O0__0._O_00.().SelectedNode.Level == 0)
				{
					nodes = this.O0__0._O_00.().SelectedNode.Nodes;
				}
				else
				{
					nodes = this.O0__0._O_00.().SelectedNode.Parent.Nodes;
				}
				int num = 1;
				string text;
				for (;;)
				{
					text = "项目" + num.ToString();
					if (!nodes.ContainsKey(text))
					{
						break;
					}
					num++;
				}
				TreeNode treeNode = new TreeNode();
				FormMenuItemProperty formMenuItemProperty = new FormMenuItemProperty();
				treeNode.Name = text;
				treeNode.Text = text;
				formMenuItemProperty.Text = text;
				formMenuItemProperty.Name = text;
				StripTypeEnum2 stripTypeEnum = StripTypeEnum2.主菜单;
				if (this.O0__0._O_00.().SelectedNode.Level == 0)
				{
					stripTypeEnum = ((FormMenuProperty)this.O0__0._O_00.().SelectedNode.Tag).Type;
				}
				else if (this.O0__0._O_00.().SelectedNode.Level == 1)
				{
					stripTypeEnum = ((FormMenuProperty)this.O0__0._O_00.().SelectedNode.Parent.Tag).Type;
				}
				switch (stripTypeEnum)
				{
				case StripTypeEnum2.主菜单:
				case StripTypeEnum2.快捷菜单:
					formMenuItemProperty.Type = StripItemTypeEnum.MenuItem;
					break;
				case StripTypeEnum2.工具栏:
					if (this.O0__0._O_00.().SelectedNode.Level <= 1)
					{
						formMenuItemProperty.Type = StripItemTypeEnum.Button;
					}
					else
					{
						formMenuItemProperty.Type = StripItemTypeEnum.MenuItem;
					}
					break;
				case StripTypeEnum2.状态栏:
					if (this.O0__0._O_00.().SelectedNode.Level <= 1)
					{
						formMenuItemProperty.Type = StripItemTypeEnum.Label;
					}
					else
					{
						formMenuItemProperty.Type = StripItemTypeEnum.MenuItem;
					}
					break;
				}
				if (this.O0__0._O_00.() == StripTypeEnum2.工具栏)
				{
					if (this.O0__0._O_00.().SelectedNode.Level <= 1)
					{
						formMenuItemProperty.DisplayText = false;
					}
					else
					{
						formMenuItemProperty.DisplayText = true;
					}
				}
				else
				{
					formMenuItemProperty.DisplayText = true;
				}
				treeNode.Tag = formMenuItemProperty;
				nodes.Add(treeNode);
				treeNode.EnsureVisible();
				this.O0__0._O_00.().SelectedNode = treeNode;
				this.oO0.O.(treeNode, formMenuItemProperty.Type);
				this.oo0000.OO_. = true;
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00082DFC File Offset: 0x00080FFC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0__0._O_00.().SelectedNode != null)
			{
				if (this.O0__0._O_00.().SelectedNode.Tag is FormMenuItemProperty)
				{
					FormMenuItemProperty formMenuItemProperty = (FormMenuItemProperty)this.O0__0._O_00.().SelectedNode.Tag;
					if (formMenuItemProperty.Type != StripItemTypeEnum.MenuItem && formMenuItemProperty.Type != StripItemTypeEnum.SplitButton)
					{
						return;
					}
				}
				TreeNodeCollection nodes = this.O0__0._O_00.().SelectedNode.Nodes;
				int num = 1;
				string text;
				for (;;)
				{
					text = "项目" + num.ToString();
					if (!nodes.ContainsKey(text))
					{
						break;
					}
					num++;
				}
				TreeNode treeNode = new TreeNode();
				FormMenuItemProperty formMenuItemProperty2 = new FormMenuItemProperty();
				treeNode.Name = text;
				treeNode.Text = text;
				formMenuItemProperty2.Text = text;
				formMenuItemProperty2.Name = text;
				formMenuItemProperty2.Type = StripItemTypeEnum.MenuItem;
				if (this.O0__0._O_00.() == StripTypeEnum2.工具栏)
				{
					if (this.O0__0._O_00.().SelectedNode.Level == 0)
					{
						formMenuItemProperty2.Type = StripItemTypeEnum.Button;
						formMenuItemProperty2.DisplayText = false;
					}
					else
					{
						formMenuItemProperty2.DisplayText = true;
					}
				}
				else
				{
					formMenuItemProperty2.DisplayText = true;
				}
				treeNode.Tag = formMenuItemProperty2;
				nodes.Add(treeNode);
				treeNode.EnsureVisible();
				this.O0__0._O_00.().SelectedNode = treeNode;
				this.oO0.O.(treeNode, formMenuItemProperty2.Type);
				this.oo0000.OO_. = true;
			}
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00082F40 File Offset: 0x00081140
		private StripTypeEnum2 <<EMPTY_NAME>>()
		{
			TreeNode treeNode = this.O0__0._O_00.().SelectedNode;
			while (treeNode.Level != 0)
			{
				treeNode = treeNode.Parent;
			}
			return ((FormMenuProperty)treeNode.Tag).Type;
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00082F7C File Offset: 0x0008117C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0__0._O_00.().SelectedNode != null)
			{
				TreeView treeView = this.O0__0._O_00.();
				if (treeView.SelectedNode.Level == 0)
				{
					treeView.Nodes.Remove(treeView.SelectedNode);
				}
				else
				{
					treeView.SelectedNode.Parent.Nodes.Remove(treeView.SelectedNode);
				}
				this.oo0000.OO_. = true;
			}
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00082FE4 File Offset: 0x000811E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.O0__0._O_00.();
			if (treeView.SelectedNode != null)
			{
				TreeNode selectedNode = treeView.SelectedNode;
				int index = selectedNode.Index;
				if (index != 0)
				{
					TreeNodeCollection nodes;
					if (selectedNode.Parent == null)
					{
						nodes = treeView.Nodes;
					}
					else
					{
						nodes = selectedNode.Parent.Nodes;
					}
					nodes.Remove(selectedNode);
					nodes.Insert(index - 1, selectedNode);
					treeView.SelectedNode = selectedNode;
					selectedNode.EnsureVisible();
					this.oo0000.OO_. = true;
				}
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00083058 File Offset: 0x00081258
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.O0__0._O_00.();
			if (treeView.SelectedNode != null)
			{
				TreeNode selectedNode = treeView.SelectedNode;
				int index = selectedNode.Index;
				TreeNodeCollection nodes;
				if (selectedNode.Parent == null)
				{
					nodes = treeView.Nodes;
				}
				else
				{
					nodes = selectedNode.Parent.Nodes;
				}
				if (index != nodes.Count - 1)
				{
					nodes.Remove(selectedNode);
					nodes.Insert(index + 1, selectedNode);
					treeView.SelectedNode = selectedNode;
					selectedNode.EnsureVisible();
					this.oo0000.OO_. = true;
				}
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000830D4 File Offset: 0x000812D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0__0._O_00.().SelectedNode != null)
			{
				TreeNode selectedNode = this.O0__0._O_00.().SelectedNode;
				if (selectedNode.Level != 0 && selectedNode.Level != 1)
				{
					int index = selectedNode.Parent.Index + 1;
					TreeNodeCollection nodes = selectedNode.Parent.Parent.Nodes;
					selectedNode.Parent.Nodes.Remove(selectedNode);
					nodes.Insert(index, selectedNode);
					selectedNode.TreeView.SelectedNode = selectedNode;
					selectedNode.EnsureVisible();
					this.oo0000.OO_. = true;
				}
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0008315C File Offset: 0x0008135C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeNode selectedNode = this.O0__0._O_00.().SelectedNode;
			if (selectedNode != null && selectedNode.Level != 0 && selectedNode.Index != 0)
			{
				if (selectedNode.PrevNode.Tag is FormMenuItemProperty)
				{
					FormMenuItemProperty formMenuItemProperty = (FormMenuItemProperty)selectedNode.PrevNode.Tag;
					if (formMenuItemProperty.Type != StripItemTypeEnum.MenuItem && formMenuItemProperty.Type != StripItemTypeEnum.SplitButton)
					{
						return;
					}
				}
				TreeNodeCollection nodes = selectedNode.PrevNode.Nodes;
				if (selectedNode.Parent != null)
				{
					selectedNode.Parent.Nodes.Remove(selectedNode);
				}
				else
				{
					selectedNode.TreeView.Nodes.Remove(selectedNode);
				}
				nodes.Add(selectedNode);
				selectedNode.TreeView.SelectedNode = selectedNode;
				selectedNode.EnsureVisible();
				this.oo0000.OO_. = true;
			}
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00083220 File Offset: 0x00081420
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (this.O0__0._O_00.().SelectedNode == null)
			{
				this.O0__0._O_00.().SelectedObject = null;
				return;
			}
			this.O0__0._O_00.().SelectedObject = new Oo0000O_oO0(RuntimeHelpers.GetObjectValue(this.O0__0._O_00.().SelectedNode.Tag), new string[0], false, false);
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00083274 File Offset: 0x00081474
		private void <<EMPTY_NAME>>(TreeNodeCollection A_0, ref string A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					TreeNode treeNode = (TreeNode)obj;
					object objectValue = RuntimeHelpers.GetObjectValue(treeNode.Tag);
					if (Operators.CompareString(A_1, "", true) != 0)
					{
						A_1 += "\f";
					}
					if (treeNode.Level == 0)
					{
						A_1 += "\t";
					}
					A_1 += O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(objectValue), false, '\t', false).Replace("\f", "");
					if (treeNode.Nodes.Count > 0)
					{
						A_1 += "\fInner";
						this.O0__0._O_00.(treeNode.Nodes, ref A_1);
						A_1 += "\fOuter";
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

		// Token: 0x060012B3 RID: 4787 RVA: 0x00083368 File Offset: 0x00081568
		internal string <<EMPTY_NAME>>()
		{
			string result = "";
			this.O0__0._O_00.(this.O0__0._O_00.().Nodes, ref result);
			return result;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00083390 File Offset: 0x00081590
		internal void <<EMPTY_NAME>>(string A_0)
		{
			string[] array = A_0.Split(new char[]
			{
				'\f'
			});
			TreeNodeCollection nodes = this.O0__0._O_00.().Nodes;
			TreeNode treeNode = null;
			this.O0__0._O_00.().BeginUpdate();
			foreach (string text in array)
			{
				if (Operators.CompareString(text, "Inner", true) == 0)
				{
					nodes = treeNode.Nodes;
				}
				else if (Operators.CompareString(text, "Outer", true) == 0)
				{
					if (nodes[0].Parent.Parent == null)
					{
						nodes = this.O0__0._O_00.().Nodes;
					}
					else
					{
						nodes = nodes[0].Parent.Parent.Nodes;
					}
				}
				else
				{
					text = text.Trim(new char[]
					{
						'\t'
					});
					treeNode = new TreeNode();
					nodes.Add(treeNode);
					if (treeNode.Level == 0)
					{
						FormMenuProperty formMenuProperty = new FormMenuProperty();
						O__OO0__O.oO_OO0.OOoOO.(formMenuProperty, text, '\t');
						treeNode.Text = formMenuProperty.Name;
						treeNode.Name = formMenuProperty.Name;
						treeNode.Tag = formMenuProperty;
						this.oO0.O.(treeNode, formMenuProperty.Type);
					}
					else
					{
						FormMenuItemProperty formMenuItemProperty = new FormMenuItemProperty();
						O__OO0__O.oO_OO0.OOoOO.(formMenuItemProperty, text, '\t');
						treeNode.Text = formMenuItemProperty.Name;
						treeNode.Name = formMenuItemProperty.Name;
						treeNode.Tag = formMenuItemProperty;
						this.oO0.O.(treeNode, formMenuItemProperty.Type);
					}
				}
			}
			this.O0__0._O_00.().EndUpdate();
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00083504 File Offset: 0x00081704
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo0000.OO_.)
			{
				if (MessageBox.Show("确定要放弃修改吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					this.oo0000.OO_. = false;
					base.DialogResult = DialogResult.Cancel;
					return;
				}
			}
			else
			{
				base.DialogResult = DialogResult.Cancel;
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00083539 File Offset: 0x00081739
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.O0__0._O_00.().Show(this.O_o__O_.OoO.(), 0, this.O_o__O_.OoO.().Height);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00083558 File Offset: 0x00081758
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0._0_.(StripTypeEnum2.快捷菜单);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00083564 File Offset: 0x00081764
		private void <<EMPTY_NAME>>(StripTypeEnum2 A_0)
		{
			string name = Enum.GetName(typeof(StripTypeEnum2), A_0);
			string text = "";
			if (A_0 == StripTypeEnum2.主菜单 || A_0 == StripTypeEnum2.状态栏)
			{
				text = name;
				try
				{
					IEnumerator enumerator = this.O0__0._O_00.().Nodes.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (((FormMenuProperty)((TreeNode)enumerator.Current).Tag).Type == A_0)
						{
							MessageBox.Show("一个窗口只能有一个" + name + "!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
						}
					}
					goto IL_C7;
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
			int num = 1;
			for (;;)
			{
				text = name + num.ToString();
				if (!this.O0__0._O_00.().Nodes.ContainsKey(text))
				{
					break;
				}
				num++;
			}
			IL_C7:
			TreeNode treeNode = new TreeNode();
			FormMenuProperty formMenuProperty = new FormMenuProperty();
			formMenuProperty.Name = text;
			formMenuProperty.Type = A_0;
			treeNode.Name = text;
			treeNode.Text = text;
			treeNode.Tag = formMenuProperty;
			this.O0__0._O_00.().Nodes.Add(treeNode);
			treeNode.EnsureVisible();
			this.O0__0._O_00.().SelectedNode = treeNode;
			this.oO0.O.(treeNode, A_0);
			this.oo0000.OO_. = true;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000836AC File Offset: 0x000818AC
		private void <<EMPTY_NAME>>(TreeNode A_0, StripTypeEnum2 A_1)
		{
			switch (A_1)
			{
			case StripTypeEnum2.主菜单:
				A_0.ImageKey = "MainMenu";
				break;
			case StripTypeEnum2.工具栏:
				A_0.ImageKey = "ToolBar";
				break;
			case StripTypeEnum2.状态栏:
				A_0.ImageKey = "StatusBar";
				break;
			case StripTypeEnum2.快捷菜单:
				A_0.ImageKey = "ContentMenu";
				break;
			}
			A_0.SelectedImageKey = A_0.ImageKey;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00083711 File Offset: 0x00081911
		private void <<EMPTY_NAME>>(TreeNode A_0, StripItemTypeEnum A_1)
		{
			A_0.ImageKey = Enum.GetName(typeof(StripItemTypeEnum), A_1);
			A_0.SelectedImageKey = A_0.ImageKey;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0008373A File Offset: 0x0008193A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0._0_.(StripTypeEnum2.主菜单);
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00083743 File Offset: 0x00081943
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0._0_.(StripTypeEnum2.工具栏);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0008374C File Offset: 0x0008194C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0._0_.(StripTypeEnum2.状态栏);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00083755 File Offset: 0x00081955
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo0000.OO_. = false;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00083768 File Offset: 0x00081968
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.oo0000.OO_.)
			{
				DialogResult dialogResult = MessageBox.Show("是否保存修改?", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					base.DialogResult = DialogResult.OK;
					return;
				}
				if (dialogResult == DialogResult.No)
				{
					base.DialogResult = DialogResult.Cancel;
					return;
				}
				A_1.Cancel = true;
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000837B4 File Offset: 0x000819B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0__0._O_00.().Nodes.Count > 0)
			{
				string text = this.O.O00_o.();
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "窗口菜单文件(*.Strip)|*.Strip";
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					OO_00oOO.FileSys.WriteAllText(saveFileDialog.FileName, text, false, Encoding.Default);
				}
			}
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0008380C File Offset: 0x00081A0C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "窗口菜单文件(*.Strip)|*.Strip";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.oo0000.OO_. = true;
				this.O0__0._O_00.().Nodes.Clear();
				string a_ = OO_00oOO.FileSys.ReadAllText(openFileDialog.FileName, Encoding.Default);
				this.O0__0._O_00.(a_);
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00083868 File Offset: 0x00081A68
		public o\u3000\u3000\u3000\u3000\u3002\u3000\u3000()
		{
			base.FormClosing += this.O.o_oo0oo.;
			base.FormClosed += this.O.o_oo0oo.;
			this.O0_ooO0.o. = "(default)";
			this.O0__0._O_00.();
			this.O0__0._O_00.().ImageList = O00O0_oo_.O_._0o_Oo0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x000838D5 File Offset: 0x00081AD5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3000O\u3002 o_u3000O_u = new O\u3000O\u3002();
			o_u3000O_u.O.o_0_o__. = this.O0_ooO0.o.;
			o_u3000O_u.o.OOO0__O__o.(this.O.O00_o.());
			o_u3000O_u.ShowDialog();
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000838FA File Offset: 0x00081AFA
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000728 RID: 1832
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000729 RID: 1833
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400072A RID: 1834
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400072B RID: 1835
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400072C RID: 1836
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400072D RID: 1837
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400072E RID: 1838
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400072F RID: 1839
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000730 RID: 1840
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000731 RID: 1841
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000732 RID: 1842
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04000733 RID: 1843
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000734 RID: 1844
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000735 RID: 1845
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04000736 RID: 1846
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000737 RID: 1847
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000738 RID: 1848
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000739 RID: 1849
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400073A RID: 1850
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400073B RID: 1851
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400073C RID: 1852
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400073D RID: 1853
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400073E RID: 1854
		internal string <<EMPTY_NAME>>;
	}
}
