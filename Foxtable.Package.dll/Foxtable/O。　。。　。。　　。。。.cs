using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x0200035C RID: 860
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x06003548 RID: 13640 RVA: 0x00167F94 File Offset: 0x00166194
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o0OOoOo_.o0_0_. != null)
			{
				this.o0OOoOo_.o0_0_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x00167FB4 File Offset: 0x001661B4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooo__.O_0.(new Label());
			this.OoO_.Oo.(new C1TextBox());
			this.OoO_.Oo.(new Label());
			this.oOo.o.(new C1TextBox());
			this.O._o_o0.(new C1Button());
			this.O_.__0OOo.(new Label());
			this.OO.oO0_OooO.(new C1Button());
			this.oO._0o0_o.(new C1Button());
			this.o__Oo.Oo_0o_0.(new FolderBrowserDialog());
			this.o__Oo.Oo_0o_0.(new C1CheckBox());
			this.ooo__.O_0.(new C1DockingTab());
			this.O__.0o0o.(new C1DockingTabPage());
			this.ooo__.O_0.(new C1DockingTabPage());
			this.o._o_0__O_.(new C1Button());
			this.Oo._Oo.(new C1Button());
			this.oO_o_._0O.(new C1Button());
			this.oOoO_oo._o000.(new C1Button());
			this.O___o0o.o.(new C1Button());
			this.Oo_O0O.0o.(new C1Button());
			this.OoO_.Oo.(new C1DockingTab());
			this.o__Oo.Oo_0o_0.(new C1DockingTabPage());
			this.O_.__0OOo.(new O_Oo());
			this.o__.oOO0.(new C1DockingTabPage());
			this.OoO_.Oo.(new O_Oo());
			this.oo0O0O_O0.o.(new C1DockingTabPage());
			this.oOo.o.(new O_Oo());
			((ISupportInitialize)this.oo_o0o00o0o.oo.()).BeginInit();
			this.oo_o0o00o0o.oo.().SuspendLayout();
			this.o_.O0o___.().SuspendLayout();
			this.oo_o0o00o0o.oo.().SuspendLayout();
			((ISupportInitialize)this.o_._O_O_0o0.()).BeginInit();
			this.o_._O_O_0o0.().SuspendLayout();
			this.OooO._Oo00oo__.().SuspendLayout();
			this.OOOOo._O0.().SuspendLayout();
			this.o0OO0o0o.o0.().SuspendLayout();
			base.SuspendLayout();
			this.oo_O.00oo0__.().AutoSize = true;
			this.oo_O.00oo0__.().Location = new Point(23, 22);
			this.oo_O.00oo0__.().Name = "Label1";
			this.oo_O.00oo0__.().Size = new Size(59, 12);
			this.oo_O.00oo0__.().TabIndex = 0;
			this.oo_O.00oo0__.().Text = "项目名称:";
			this.o_._O_O_0o0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.o_._O_O_0o0.().Location = new Point(23, 37);
			this.o_._O_O_0o0.().Name = "txtName";
			this.o_._O_O_0o0.().Size = new Size(487, 21);
			this.o_._O_O_0o0.().TabIndex = 1;
			this.o_._O_O_0o0.().AutoSize = true;
			this.o_._O_O_0o0.().Location = new Point(23, 71);
			this.o_._O_O_0o0.().Name = "Label2";
			this.o_._O_O_0o0.().Size = new Size(59, 12);
			this.o_._O_O_0o0.().TabIndex = 2;
			this.o_._O_O_0o0.().Text = "项目位置:";
			this.oo_O.00oo0__.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.oo_O.00oo0__.().Location = new Point(23, 86);
			this.oo_O.00oo0__.().Name = "txtFolder";
			this.oo_O.00oo0__.().ReadOnly = true;
			this.oo_O.00oo0__.().Size = new Size(487, 21);
			this.oo_O.00oo0__.().TabIndex = 3;
			this.OoOo_0.0.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.OoOo_0.0.().Location = new Point(516, 84);
			this.OoOo_0.0.().Name = "btnFolderBrowser";
			this.OoOo_0.0.().Size = new Size(65, 23);
			this.OoOo_0.0.().TabIndex = 4;
			this.OoOo_0.0.().Text = "浏览(B)";
			this.OoOo_0.0.().UseVisualStyleBackColor = true;
			this.O_oo0o_._0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O_oo0o_._0.().Location = new Point(23, 168);
			this.O_oo0o_._0.().Name = "lblDescription";
			this.O_oo0o_._0.().Size = new Size(558, 193);
			this.O_oo0o_._0.().TabIndex = 5;
			this.O_oo0o_._0.().Text = "提示:";
			this.O.o_OoO_o.().Anchor = AnchorStyles.Bottom;
			this.O.o_OoO_o.().Location = new Point(238, 442);
			this.O.o_OoO_o.().Name = "btnOK";
			this.O.o_OoO_o.().Size = new Size(75, 23);
			this.O.o_OoO_o.().TabIndex = 1;
			this.O.o_OoO_o.().Text = "确定(&O)";
			this.O.o_OoO_o.().UseVisualStyleBackColor = true;
			this.O._0_0oOO0.().Anchor = AnchorStyles.Bottom;
			this.O._0_0oOO0.().DialogResult = DialogResult.Cancel;
			this.O._0_0oOO0.().Location = new Point(319, 442);
			this.O._0_0oOO0.().Name = "btnCancel";
			this.O._0_0oOO0.().Size = new Size(75, 23);
			this.O._0_0oOO0.().TabIndex = 2;
			this.O._0_0oOO0.().Text = "取消(&X)";
			this.O._0_0oOO0.().UseVisualStyleBackColor = true;
			this.oo_o0o00o0o.oo.().Description = "系统位置";
			this.oo_o0o00o0o.oo.().AutoCheck = false;
			this.oo_o0o00o0o.oo.().AutoSize = true;
			this.oo_o0o00o0o.oo.().Checked = true;
			this.oo_o0o00o0o.oo.().CheckState = CheckState.Checked;
			this.oo_o0o00o0o.oo.().Location = new Point(23, 124);
			this.oo_o0o00o0o.oo.().Name = "chkCreateFolder";
			this.oo_o0o00o0o.oo.().Size = new Size(108, 16);
			this.oo_o0o00o0o.oo.().TabIndex = 8;
			this.oo_o0o00o0o.oo.().Text = "创建专用文件夹";
			this.oo_o0o00o0o.oo.().UseVisualStyleBackColor = true;
			this.oo_o0o00o0o.oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_.O0o___.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oo_o0o00o0o.oo.());
			this.oo_o0o00o0o.oo.().Location = new Point(12, 12);
			this.oo_o0o00o0o.oo.().Name = "C1DockingTab1";
			this.oo_o0o00o0o.oo.().Size = new Size(609, 413);
			this.oo_o0o00o0o.oo.().TabIndex = 0;
			this.oo_o0o00o0o.oo.().TabsCanFocus = false;
			this.oo_o0o00o0o.oo.().TabsSpacing = 0;
			this.oo_o0o00o0o.oo.().TabStyle = TabStyleEnum.WindowsXP;
			this.oo_o0o00o0o.oo.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oo_o0o00o0o.oo.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o_.O0o___.().Controls.Add(this.oo_O.00oo0__.());
			this.o_.O0o___.().Controls.Add(this.o_._O_O_0o0.());
			this.o_.O0o___.().Controls.Add(this.oo_o0o00o0o.oo.());
			this.o_.O0o___.().Controls.Add(this.oo_O.00oo0__.());
			this.o_.O0o___.().Controls.Add(this.OoOo_0.0.());
			this.o_.O0o___.().Controls.Add(this.o_._O_O_0o0.());
			this.o_.O0o___.().Controls.Add(this.O_oo0o_._0.());
			this.o_.O0o___.().Location = new Point(2, 26);
			this.o_.O0o___.().Name = "C1DockingTabPage1";
			this.o_.O0o___.().Size = new Size(603, 383);
			this.o_.O0o___.().TabIndex = 0;
			this.o_.O0o___.().Text = "创建项目";
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_0O0o_o00.0Oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.O_O.o_o_Oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.O.0_00o_OOoOO.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.OooO._Oo00oo__.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oOo.oO_oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oOoOO0.O__00_.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_._O_O_0o0.());
			this.oo_o0o00o0o.oo.().Location = new Point(2, 26);
			this.oo_o0o00o0o.oo.().Name = "C1DockingTabPage2";
			this.oo_o0o00o0o.oo.().Size = new Size(603, 383);
			this.oo_o0o00o0o.oo.().TabIndex = 1;
			this.oo_o0o00o0o.oo.().Text = "创建表";
			this.o_0O0o_o00.0Oo.().Location = new Point(515, 267);
			this.o_0O0o_o00.0Oo.().Name = "btnDelete";
			this.o_0O0o_o00.0Oo.().Size = new Size(75, 23);
			this.o_0O0o_o00.0Oo.().TabIndex = 6;
			this.o_0O0o_o00.0Oo.().Text = "删除行";
			this.o_0O0o_o00.0Oo.().UseVisualStyleBackColor = true;
			this.O_O.o_o_Oo.().Location = new Point(515, 237);
			this.O_O.o_o_Oo.().Name = "btnMoveDown";
			this.O_O.o_o_Oo.().Size = new Size(75, 23);
			this.O_O.o_o_Oo.().TabIndex = 5;
			this.O_O.o_o_Oo.().Text = "下移行";
			this.O_O.o_o_Oo.().UseVisualStyleBackColor = true;
			this.O.0_00o_OOoOO.().Location = new Point(515, 207);
			this.O.0_00o_OOoOO.().Name = "btnMoveUp";
			this.O.0_00o_OOoOO.().Size = new Size(75, 23);
			this.O.0_00o_OOoOO.().TabIndex = 4;
			this.O.0_00o_OOoOO.().Text = "上移行";
			this.O.0_00o_OOoOO.().UseVisualStyleBackColor = true;
			this.OooO._Oo00oo__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.OooO._Oo00oo__.().Location = new Point(515, 97);
			this.OooO._Oo00oo__.().Name = "btnRename";
			this.OooO._Oo00oo__.().Size = new Size(75, 23);
			this.OooO._Oo00oo__.().TabIndex = 3;
			this.OooO._Oo00oo__.().Tag = "";
			this.OooO._Oo00oo__.().Text = "重命名";
			this.OooO._Oo00oo__.().UseVisualStyleBackColor = true;
			this.oOo.oO_oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oOo.oO_oo.().Location = new Point(515, 67);
			this.oOo.oO_oo.().Name = "btnDel";
			this.oOo.oO_oo.().Size = new Size(75, 23);
			this.oOo.oO_oo.().TabIndex = 2;
			this.oOo.oO_oo.().Text = "删除表";
			this.oOo.oO_oo.().UseVisualStyleBackColor = true;
			this.oOoOO0.O__00_.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oOoOO0.O__00_.().Location = new Point(515, 37);
			this.oOoOO0.O__00_.().Name = "btnAdd";
			this.oOoOO0.O__00_.().Size = new Size(75, 23);
			this.oOoOO0.O__00_.().TabIndex = 1;
			this.oOoOO0.O__00_.().Text = "增加表";
			this.oOoOO0.O__00_.().UseVisualStyleBackColor = true;
			this.o_._O_O_0o0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.o_._O_O_0o0.().BorderStyle = BorderStyle.None;
			this.o_._O_O_0o0.().Controls.Add(this.OooO._Oo00oo__.());
			this.o_._O_O_0o0.().Controls.Add(this.OOOOo._O0.());
			this.o_._O_O_0o0.().Controls.Add(this.o0OO0o0o.o0.());
			this.o_._O_O_0o0.().Location = new Point(13, 12);
			this.o_._O_O_0o0.().Name = "TablePages";
			this.o_._O_O_0o0.().Size = new Size(487, 356);
			this.o_._O_O_0o0.().TabIndex = 0;
			this.o_._O_O_0o0.().TabsCanFocus = false;
			this.o_._O_O_0o0.().TabsSpacing = 0;
			this.o_._O_O_0o0.().TabStyle = TabStyleEnum.WindowsXP;
			this.o_._O_O_0o0.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o_._O_O_0o0.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.OooO._Oo00oo__.().Controls.Add(this.oo_O.00oo0__.());
			this.OooO._Oo00oo__.().Location = new Point(0, 25);
			this.OooO._Oo00oo__.().Name = "C1DockingTabPage3";
			this.OooO._Oo00oo__.().Size = new Size(487, 331);
			this.OooO._Oo00oo__.().TabIndex = 0;
			this.OooO._Oo00oo__.().Text = "表A";
			this.oo_O.00oo0__.().Dock = DockStyle.Fill;
			this.oo_O.00oo0__.().Location = new Point(0, 0);
			this.oo_O.00oo0__.().Name = "StructureEditor1";
			this.oo_O.00oo0__.().Size = new Size(487, 331);
			this.oo_O.00oo0__.().TabIndex = 0;
			this.OOOOo._O0.().Controls.Add(this.o_._O_O_0o0.());
			this.OOOOo._O0.().Location = new Point(0, 25);
			this.OOOOo._O0.().Name = "C1DockingTabPage4";
			this.OOOOo._O0.().Size = new Size(487, 331);
			this.OOOOo._O0.().TabIndex = 1;
			this.OOOOo._O0.().Text = "表B";
			this.o_._O_O_0o0.().Dock = DockStyle.Fill;
			this.o_._O_O_0o0.().Location = new Point(0, 0);
			this.o_._O_O_0o0.().Name = "StructureEditor2";
			this.o_._O_O_0o0.().Size = new Size(487, 331);
			this.o_._O_O_0o0.().TabIndex = 1;
			this.o0OO0o0o.o0.().Controls.Add(this.O_oo0o_._0.());
			this.o0OO0o0o.o0.().Location = new Point(0, 25);
			this.o0OO0o0o.o0.().Name = "C1DockingTabPage5";
			this.o0OO0o0o.o0.().Size = new Size(487, 331);
			this.o0OO0o0o.o0.().TabIndex = 2;
			this.o0OO0o0o.o0.().Text = "表C";
			this.O_oo0o_._0.().Dock = DockStyle.Fill;
			this.O_oo0o_._0.().Location = new Point(0, 0);
			this.O_oo0o_._0.().Name = "StructureEditor3";
			this.O_oo0o_._0.().Size = new Size(487, 331);
			this.O_oo0o_._0.().TabIndex = 1;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(633, 477);
			base.Controls.Add(this.oo_o0o00o0o.oo.());
			base.Controls.Add(this.O._0_0oOO0.());
			base.Controls.Add(this.O.o_OoO_o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "OO....o.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "创建项目";
			((ISupportInitialize)this.oo_o0o00o0o.oo.()).EndInit();
			this.oo_o0o00o0o.oo.().ResumeLayout(false);
			this.o_.O0o___.().ResumeLayout(false);
			this.o_.O0o___.().PerformLayout();
			this.oo_o0o00o0o.oo.().ResumeLayout(false);
			((ISupportInitialize)this.o_._O_O_0o0.()).EndInit();
			this.o_._O_O_0o0.().ResumeLayout(false);
			this.OooO._Oo00oo__.().ResumeLayout(false);
			this.OOOOo._O0.().ResumeLayout(false);
			this.o0OO0o0o.o0.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00168EAB File Offset: 0x001670AB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x00168EB3 File Offset: 0x001670B3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x00168EBC File Offset: 0x001670BC
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0_o0O__.00OOO.;
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x00168EC4 File Offset: 0x001670C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0_o0O__.00OOO. = A_0;
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x00168ECD File Offset: 0x001670CD
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._0O_o00_oo.;
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x00168ED8 File Offset: 0x001670D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0_0.);
			C1Button o._0O_o00_oo. = this.O._0O_o00_oo.;
			if (o._0O_o00_oo. != null)
			{
				o._0O_o00_oo..Click -= value;
			}
			this.O._0O_o00_oo. = A_0;
			o._0O_o00_oo. = this.O._0O_o00_oo.;
			if (o._0O_o00_oo. != null)
			{
				o._0O_o00_oo..Click += value;
			}
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x00168F1B File Offset: 0x0016711B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o0_0Ooo_.;
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x00168F23 File Offset: 0x00167123
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o0_0Ooo_. = A_0;
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x00168F2C File Offset: 0x0016712C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.0_0O0_O.;
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x00168F34 File Offset: 0x00167134
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oooo.0o__.);
			C1Button oo.0_0O0_O. = this.Oo.0_0O0_O.;
			if (oo.0_0O0_O. != null)
			{
				oo.0_0O0_O..Click -= value;
			}
			this.Oo.0_0O0_O. = A_0;
			oo.0_0O0_O. = this.Oo.0_0O0_O.;
			if (oo.0_0O0_O. != null)
			{
				oo.0_0O0_O..Click += value;
			}
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x00168F77 File Offset: 0x00167177
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0O_0O_0.oo.;
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x00168F7F File Offset: 0x0016717F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_0O_0O_0.oo. = A_0;
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x00168F88 File Offset: 0x00167188
		[CompilerGenerated]
		internal virtual FolderBrowserDialog <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x00168F90 File Offset: 0x00167190
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(FolderBrowserDialog A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x00168F99 File Offset: 0x00167199
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x00168FA4 File Offset: 0x001671A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			KeyPressEventHandler value = new KeyPressEventHandler(this.OoO_.Oo.);
			EventHandler value2 = new EventHandler(this.O0o.0OO.);
			C1TextBox c1TextBox = this.o0OOoOo_.o0_0_.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyPress -= value;
				c1TextBox.TextChanged -= value2;
			}
			this.o0OOoOo_.o0_0_. = A_0;
			c1TextBox = this.o0OOoOo_.o0_0_.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyPress += value;
				c1TextBox.TextChanged += value2;
			}
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x00169002 File Offset: 0x00167202
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x0016900A File Offset: 0x0016720A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x00169013 File Offset: 0x00167213
		[CompilerGenerated]
		public virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x0016901B File Offset: 0x0016721B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x00169024 File Offset: 0x00167224
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O._0O_o00_oo.;
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x0016902C File Offset: 0x0016722C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O._0O_o00_oo. = A_0;
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x00169035 File Offset: 0x00167235
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x0016903D File Offset: 0x0016723D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x00169046 File Offset: 0x00167246
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o0_o0O__.00OOO.;
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x0016904E File Offset: 0x0016724E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o0_o0O__.00OOO. = A_0;
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x00169057 File Offset: 0x00167257
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.oo__0.;
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x00169060 File Offset: 0x00167260
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o___o._O0o_.);
			C1Button c1Button = this.oO0.oo__0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.oo__0. = A_0;
			c1Button = this.oO0.oo__0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x001690A3 File Offset: 0x001672A3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.00_oo.;
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x001690AC File Offset: 0x001672AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__o.0o_.);
			C1Button o_.00_oo. = this.O_.00_oo.;
			if (o_.00_oo. != null)
			{
				o_.00_oo..Click -= value;
			}
			this.O_.00_oo. = A_0;
			o_.00_oo. = this.O_.00_oo.;
			if (o_.00_oo. != null)
			{
				o_.00_oo..Click += value;
			}
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x001690EF File Offset: 0x001672EF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__O0._o.;
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x001690F8 File Offset: 0x001672F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__o0._.);
			C1Button c1Button = this.o__O0._o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__O0._o. = A_0;
			c1Button = this.o__O0._o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x0016913B File Offset: 0x0016733B
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x00169143 File Offset: 0x00167343
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x0016914C File Offset: 0x0016734C
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o.o0_0Ooo_.;
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x00169154 File Offset: 0x00167354
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o.o0_0Ooo_. = A_0;
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x0016915D File Offset: 0x0016735D
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x00169165 File Offset: 0x00167365
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.o0OOoOo_.o0_0_. = A_0;
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x0016916E File Offset: 0x0016736E
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o0.O0.;
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x00169176 File Offset: 0x00167376
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o0.O0. = A_0;
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x0016917F File Offset: 0x0016737F
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_.0O0o0o_o.;
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x00169187 File Offset: 0x00167387
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_.0O0o0o_o. = A_0;
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x00169190 File Offset: 0x00167390
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x00169198 File Offset: 0x00167398
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x001691A1 File Offset: 0x001673A1
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.OO.O0OooO0O.;
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x001691A9 File Offset: 0x001673A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.OO.O0OooO0O. = A_0;
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x001691B2 File Offset: 0x001673B2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_Oo.o0.;
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x001691BC File Offset: 0x001673BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.O0_OO_O__0.);
			C1Button c1Button = this.o_Oo.o0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_Oo.o0. = A_0;
			c1Button = this.o_Oo.o0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x001691FF File Offset: 0x001673FF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.OO00o_0.;
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x00169208 File Offset: 0x00167408
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.Oo_00OoO00O.);
			C1Button o_.OO00o_0. = this.O_.OO00o_0.;
			if (o_.OO00o_0. != null)
			{
				o_.OO00o_0..Click -= value;
			}
			this.O_.OO00o_0. = A_0;
			o_.OO00o_0. = this.O_.OO00o_0.;
			if (o_.OO00o_0. != null)
			{
				o_.OO00o_0..Click += value;
			}
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x0016924B File Offset: 0x0016744B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_O0._Oo00.;
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x00169254 File Offset: 0x00167454
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.0o__.);
			C1Button oo_O0._Oo00. = this.Oo_O0._Oo00.;
			if (oo_O0._Oo00. != null)
			{
				oo_O0._Oo00..Click -= value;
			}
			this.Oo_O0._Oo00. = A_0;
			oo_O0._Oo00. = this.Oo_O0._Oo00.;
			if (oo_O0._Oo00. != null)
			{
				oo_O0._Oo00..Click += value;
			}
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x00169298 File Offset: 0x00167498
		public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002()
		{
			base.Load += this.o_0O0o_o00.0Oo.;
			base.FormClosed += this.O._0_0oOO0.;
			this.oO._0o0_o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oo_o0o00o0o.oo.()
			});
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.o_._O_O_0o0.()
			});
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x00169326 File Offset: 0x00167526
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_o0o00o0o.oo.().ShowDialog() == DialogResult.OK)
			{
				this.oo_O.00oo0__.().Value = this.oo_o0o00o0o.oo.().SelectedPath;
				this.Oo_O0O.0o.();
				this.O_oo0o_._0.();
			}
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x00169358 File Offset: 0x00167558
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo_o0o00o0o.oo.().RootFolder = Environment.SpecialFolder.MyComputer;
			this.oo_O.00oo0__.().Value = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Foxtable项目";
			this.Oo_O0O.0o.();
			this.O_oo0o_._0.();
			this.oo_O.00oo0__.().Ooo.0_0oOo_. = true;
			this.oo_O.00oo0__.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.oo_O.00oo0__.().Ooo.0_0oOo_.);
			this.o_._O_O_0o0.().Ooo.0_0oOo_. = true;
			this.o_._O_O_0o0.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.o_._O_O_0o0.().Ooo.0_0oOo_.);
			this.O_oo0o_._0.().Ooo.0_0oOo_. = true;
			this.O_oo0o_._0.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.O_oo0o_._0.().Ooo.0_0oOo_.);
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x00169410 File Offset: 0x00167610
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oo_O.00oo0__.().Text, "", true) == 0 | Operators.CompareString(this.o_._O_O_0o0.().Text, "", true) == 0)
			{
				MessageBox.Show("请输入新的项目名称和位置！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (c.oo0o__o00O._.().FileSystem.DirectoryExists(this.oo_O.00oo0__.().Text + this.o_._O_O_0o0.().Text))
			{
				if (MessageBox.Show("文件夹 " + this.oo_O.00oo0__.().Text + this.o_._O_O_0o0.().Text + " 已经存在，是否覆盖？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					base.DialogResult = DialogResult.OK;
					return;
				}
			}
			else
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x001694D8 File Offset: 0x001676D8
		private void <<EMPTY_NAME>>()
		{
			int num = 0;
			try
			{
				foreach (string text in c.oo0o__o00O._.().FileSystem.GetDirectories(this.oo_O.00oo0__.().Text, SearchOption.SearchTopLevelOnly, new string[]
				{
					"管理项目*"
				}))
				{
					if (Versioned.IsNumeric(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1)))
					{
						num = Convert.ToInt32(Math.Max((double)num, Conversion.Val(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1))));
					}
				}
			}
			finally
			{
				IEnumerator<string> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.o0OOoOo_.o0_0_. = "管理项目" + Conversions.ToString(num + 1);
			this.o_._O_O_0o0.().Text = this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x001695C4 File Offset: 0x001677C4
		public void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.oo_O.00oo0__.().Text, "", true) == 0 | Operators.CompareString(this.o_._O_O_0o0.().Text, "", true) == 0)
			{
				this.O_oo0o_._0.().Text = "";
				return;
			}
			if (!this.oo_O.00oo0__.().Text.EndsWith("\\"))
			{
				this.oo_O.00oo0__.().Value = this.oo_O.00oo0__.().Text + "\\";
			}
			this.O_oo0o_._0.().Text = string.Concat(new string[]
			{
				"将创建: ",
				this.oo_O.00oo0__.().Text,
				this.o_._O_O_0o0.().Text,
				"\\",
				this.o_._O_O_0o0.().Text,
				o0oO0O0_0__.O_oOoOoo._O.()
			});
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x001696A6 File Offset: 0x001678A6
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (A_1.KeyChar == '.')
			{
				A_1.Handled = true;
			}
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x001696B9 File Offset: 0x001678B9
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_oo0o_._0.();
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x001696C4 File Offset: 0x001678C4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002("", "");
			o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.O_0oo.0o. = this.oo_o0o00o0o.oo.();
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				string text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				C1DockingTabPage c1DockingTabPage = new C1DockingTabPage();
				O_Oo o_Oo = new O_Oo();
				o_Oo.Ooo.0_0oOo_. = true;
				o_Oo.Ooo.0_0oOo_. = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
				c1DockingTabPage.Controls.Add(o_Oo);
				c1DockingTabPage.Controls[0].Dock = DockStyle.Fill;
				c1DockingTabPage.Text = text;
				Main.O0.oOO00..O_00_ooO_o_.O.(o_Oo.Controls, "(default)");
				this.o_._O_O_0o0.().TabPages.Add(c1DockingTabPage);
				o_Oo.O__o_.OoOo.();
				OooOOoOOo.OOO._OO_.(o_Oo.Ooo.0_0oOo_.);
				this.o_._O_O_0o0.().SelectedIndex = this.o_._O_O_0o0.().TabPages.Count - 1;
			}
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x001697A0 File Offset: 0x001679A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_._O_O_0o0.().TabPages.Count == 1)
			{
				MessageBox.Show("至少要保留一个表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.o_._O_O_0o0.().TabPages.Remove(this.o_._O_O_0o0.().SelectedTab);
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x001697F0 File Offset: 0x001679F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(this.o_._O_O_0o0.().SelectedTab.Text, ((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).Ooo.0_0oOo_.);
			o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.O_0oo.0o. = this.oo_o0o00o0o.oo.();
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				this.o_._O_O_0o0.().SelectedTab.Text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).Ooo.0_0oOo_. = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
			}
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x00169884 File Offset: 0x00167A84
		internal List<string> <<EMPTY_NAME>>()
		{
			List<string> list = new List<string>();
			int num = this.o_._O_O_0o0.().TabCount - 1;
			for (int i = 0; i <= num; i++)
			{
				list.Add(this.o_._O_O_0o0.().TabPages[i].Text);
			}
			return list;
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x001698CE File Offset: 0x00167ACE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).ooOO_.oO0.();
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x001698F0 File Offset: 0x00167AF0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).ooOO0o0o.o_.();
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x00169912 File Offset: 0x00167B12
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).o_O00oo___.0O.();
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00169934 File Offset: 0x00167B34
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040015DC RID: 5596
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040015DD RID: 5597
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040015DE RID: 5598
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040015DF RID: 5599
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E0 RID: 5600
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040015E1 RID: 5601
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E2 RID: 5602
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E3 RID: 5603
		[CompilerGenerated]
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x040015E4 RID: 5604
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040015E5 RID: 5605
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040015E6 RID: 5606
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040015E7 RID: 5607
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040015E8 RID: 5608
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015E9 RID: 5609
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015EA RID: 5610
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015EB RID: 5611
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015EC RID: 5612
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015ED RID: 5613
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040015EE RID: 5614
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015EF RID: 5615
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040015F0 RID: 5616
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015F1 RID: 5617
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040015F2 RID: 5618
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040015F3 RID: 5619
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040015F4 RID: 5620
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015F5 RID: 5621
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015F6 RID: 5622
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015F7 RID: 5623
		private string <<EMPTY_NAME>>;

		// Token: 0x040015F8 RID: 5624
		private const string <<EMPTY_NAME>> = "管理项目";
	}
}
